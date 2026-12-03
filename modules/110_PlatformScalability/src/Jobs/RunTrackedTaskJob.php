<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use DateTime;
use Illuminate\Bus\Batchable;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\Middleware\WithoutOverlapping;
use Illuminate\Queue\SerializesModels;
use Illuminate\Support\Facades\Cache;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Services\ScaleLimits;
use Modules\PlatformScalability\Services\TaskTracker;
use Modules\PlatformScalability\Support\TaskContext;
use Modules\PlatformScalability\Support\TaskRegistry;
use Modules\PlatformScalability\Support\TaskStatus;
use Throwable;

/**
 * Runs one tracked background task. Reliability: exponential backoff between attempts, a bounded number of failures (maxExceptions) inside a time
 * window (retryUntil) so a tenant over its concurrency quota releases the job without burning an attempt, no overlap of the same task, tenant context
 * restored inside the worker, and a terminal state (completed, failed, cancelled) always written to the task row. Fairness: at most
 * `concurrent_heavy_jobs` tasks of one tenant run at once, so a single enterprise tenant cannot take every worker.
 */
final class RunTrackedTaskJob implements ShouldQueue
{
    use Batchable;
    use Dispatchable;
    use InteractsWithQueue;
    use Queueable;
    use SerializesModels;

    public int $maxExceptions = 3;

    public int $timeout = 900;

    public function __construct(public readonly string $taskId, int $timeout = 900)
    {
        $this->timeout = $timeout;
    }

    /**
     * @return list<int>
     */
    public function backoff(): array
    {
        /** @var list<int> */
        return array_values(array_map('intval', (array) config('scalability.backoff_seconds', [10, 60, 300])));
    }

    public function retryUntil(): DateTime
    {
        return now()->addHours(6)->toDateTime();
    }

    /**
     * @return list<object>
     */
    public function middleware(): array
    {
        return [(new WithoutOverlapping($this->taskId))->releaseAfter(30)->expireAfter($this->timeout + 60)];
    }

    public function handle(TaskTracker $tracker, TaskRegistry $registry, ScaleLimits $limits, TenantContext $tenants): void
    {
        $task = BackgroundTask::query()->withoutGlobalScopes()->find($this->taskId);

        if (! $task instanceof BackgroundTask || $task->status->isFinal()) {
            return;
        }

        if ($tracker->cancelRequested($this->taskId)) {
            $tracker->cancel($this->taskId);

            return;
        }

        $tenant = Tenant::query()->withoutGlobalScopes()->find($task->tenant_id);

        if (! $tenant instanceof Tenant) {
            $tracker->fail($this->taskId, 'tenant_missing', 'The tenant of the task no longer exists.');

            return;
        }

        if (! $this->acquireSlot($tracker, $limits, (string) $tenant->getKey())) {
            $this->release(15);

            return;
        }

        $handler = $registry->resolve($task->type);
        $task->refresh();
        $context = new TaskContext($task, $tracker);

        try {
            $result = $tenants->runWithTenant($tenant, fn () => $handler->handle($context));
        } catch (Throwable $exception) {
            // The next attempt (or failed()) decides the final state; the cause stays visible meanwhile.
            BackgroundTask::query()->withoutGlobalScopes()->whereKey($this->taskId)->toBase()->update(['error_code' => class_basename($exception), 'error_message' => mb_substr($exception->getMessage(), 0, 2000)]);

            throw $exception;
        }

        if ($context->shouldStop()) {
            $tracker->cancel($this->taskId);

            return;
        }

        $tracker->complete(
            $this->taskId,
            $result->summary,
            $result->artifactPath !== null ? $context->diskName() : null,
            $result->artifactPath,
            $result->artifactName,
            $result->artifactMime,
            $result->errorReportPath,
        );
    }

    public function failed(Throwable $exception): void
    {
        app(TaskTracker::class)->fail($this->taskId, class_basename($exception), $exception->getMessage());
    }

    /**
     * Counts the running tasks of the tenant and starts this one atomically, so two workers never exceed the quota together.
     */
    private function acquireSlot(TaskTracker $tracker, ScaleLimits $limits, string $tenantId): bool
    {
        $limit = $limits->forTenant($tenantId)['concurrent_heavy_jobs'];

        return (bool) Cache::lock('scalability:slots:'.$tenantId, 10)->block(5, function () use ($tracker, $tenantId, $limit): bool {
            if ($tracker->countFor($tenantId, [TaskStatus::Processing->value], $this->taskId) >= $limit) {
                return false;
            }

            $tracker->markProcessing($this->taskId);

            return true;
        });
    }
}
