<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use Illuminate\Support\Carbon;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Support\TaskStatus;

/**
 * Writes the state of background tasks. Workers update progress many times per task, so these writes go straight to the query builder (no model events,
 * no audit row per progress tick) and are never affected by the tenant scope of a queue worker.
 */
final class TaskTracker
{
    public function markProcessing(string $taskId): void
    {
        $this->update($taskId, [
            'status' => TaskStatus::Processing->value,
            'started_at' => Carbon::now(),
            'error_code' => null,
            'error_message' => null,
        ], ['attempts' => 1]);
    }

    public function progress(string $taskId, int $processed, ?int $total, int $failed = 0): void
    {
        $percent = $total !== null && $total > 0 ? (int) min(99, floor($processed / $total * 100)) : 0;

        $this->update($taskId, ['processed_rows' => $processed, 'total_rows' => $total, 'failed_rows' => $failed, 'progress' => $percent]);
    }

    /**
     * @param  array<string, mixed>  $result
     */
    public function complete(string $taskId, array $result, ?string $artifactDisk = null, ?string $artifactPath = null, ?string $artifactName = null, ?string $artifactMime = null, ?string $errorReportPath = null): void
    {
        $retention = (int) config('scalability.tasks.retention_days', 30);

        $this->update($taskId, [
            'status' => TaskStatus::Completed->value,
            'progress' => 100,
            'result' => json_encode($result, JSON_THROW_ON_ERROR),
            'artifact_disk' => $artifactDisk,
            'artifact_path' => $artifactPath,
            'artifact_name' => $artifactName,
            'artifact_mime' => $artifactMime,
            'error_report_path' => $errorReportPath,
            'finished_at' => Carbon::now(),
            'expires_at' => Carbon::now()->addDays($retention),
        ]);
    }

    public function fail(string $taskId, string $code, string $message, ?string $errorReportPath = null): void
    {
        $this->update($taskId, [
            'status' => TaskStatus::Failed->value,
            'error_code' => mb_substr($code, 0, 60),
            'error_message' => mb_substr($message, 0, 2000),
            'error_report_path' => $errorReportPath,
            'finished_at' => Carbon::now(),
            'expires_at' => Carbon::now()->addDays((int) config('scalability.tasks.retention_days', 30)),
        ]);
    }

    public function cancel(string $taskId): void
    {
        $this->update($taskId, ['status' => TaskStatus::Cancelled->value, 'finished_at' => Carbon::now(), 'expires_at' => Carbon::now()->addDays((int) config('scalability.tasks.retention_days', 30))]);
    }

    public function requestCancel(string $taskId): void
    {
        $this->update($taskId, ['cancel_requested_at' => Carbon::now()]);
    }

    public function cancelRequested(string $taskId): bool
    {
        return BackgroundTask::query()->withoutGlobalScopes()->whereKey($taskId)->whereNotNull('cancel_requested_at')->exists();
    }

    /**
     * Number of tasks of the tenant in the given statuses.
     *
     * @param  list<string>  $statuses
     */
    public function countFor(string $tenantId, array $statuses, ?string $exceptTaskId = null): int
    {
        return BackgroundTask::query()->withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->whereIn('status', $statuses)
            ->when($exceptTaskId !== null, fn ($query) => $query->whereKeyNot($exceptTaskId))
            ->count();
    }

    /**
     * @param  array<string, mixed>  $values
     * @param  array<string, int>  $increments
     */
    private function update(string $taskId, array $values, array $increments = []): void
    {
        $query = BackgroundTask::query()->withoutGlobalScopes()->whereKey($taskId)->toBase();

        foreach ($increments as $column => $by) {
            $values[$column] = $query->raw($query->getGrammar()->wrap($column).' + '.(int) $by);
        }

        $query->update($values + ['updated_at' => Carbon::now()]);
    }
}
