<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\UniqueConstraintViolationException;
use Modules\PlatformScalability\Jobs\RunTrackedTaskJob;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Support\ScalabilityException;
use Modules\PlatformScalability\Support\TaskRegistry;
use Modules\PlatformScalability\Support\TaskStatus;

/**
 * Creates the tracked task of a heavy operation and puts it on its queue, after the guardrails of the tenant plan: the row ceilings, the backlog
 * ceiling, and idempotency (the same Idempotency key returns the task already created instead of running the operation twice).
 */
final class TaskDispatcher
{
    public function __construct(
        private readonly TaskRegistry $registry,
        private readonly TaskTracker $tracker,
        private readonly ScaleLimits $limits,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * @param  array<string, mixed>  $parameters
     * @return array{task: BackgroundTask, created: bool}
     */
    public function dispatch(string $type, array $parameters, ?string $userId, ?string $title = null, ?string $idempotencyKey = null, ?string $inputPath = null): array
    {
        $tenantId = (string) $this->tenants->getTenantId();
        $handler = $this->registry->resolve($type);
        $limits = $this->limits->forTenant($tenantId);

        if ($idempotencyKey !== null) {
            $existing = BackgroundTask::query()->where('idempotency_key', $idempotencyKey)->first();

            if ($existing instanceof BackgroundTask) {
                return ['task' => $existing, 'created' => false];
            }
        }

        $backlogLimit = (int) config('scalability.tasks.max_queued', 50);

        if ($this->tracker->countFor($tenantId, TaskStatus::activeValues()) >= $backlogLimit) {
            throw ScalabilityException::queueFull($backlogLimit);
        }

        $rows = $handler->estimateRows($parameters + ['input_path' => $inputPath]);

        if ($rows !== null) {
            $ceiling = str_starts_with($type, 'import') ? $limits['max_batch_rows'] : $limits['max_export_rows'];

            if ($rows > $ceiling) {
                throw str_starts_with($type, 'import') ? ScalabilityException::batchTooLarge($ceiling) : ScalabilityException::exportTooLarge($ceiling);
            }
        }

        try {
            $task = BackgroundTask::query()->create([
                'tenant_id' => $tenantId,
                'user_id' => $userId,
                'type' => $type,
                'queue' => $handler->queue(),
                'status' => TaskStatus::Pending->value,
                'idempotency_key' => $idempotencyKey,
                'title' => $title,
                'total_rows' => $rows,
                'parameters' => $parameters,
                'input_path' => $inputPath,
            ]);
        } catch (UniqueConstraintViolationException) {
            // Two requests with the same key raced: the loser returns the winner's task.
            $existing = BackgroundTask::query()->where('idempotency_key', $idempotencyKey)->firstOrFail();

            return ['task' => $existing, 'created' => false];
        }

        $timeout = (int) config('scalability.queues.'.$handler->queue().'.timeout', 900);

        RunTrackedTaskJob::dispatch((string) $task->getKey(), $timeout)->onQueue($handler->queue())->afterCommit();

        return ['task' => $task, 'created' => true];
    }
}
