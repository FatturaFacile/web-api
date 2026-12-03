<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Console;

use Illuminate\Console\Command;
use Illuminate\Support\Facades\Storage;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Support\TaskStatus;

/**
 * php artisan scalability:prune-tasks: removes the finished tasks past their retention and their artifacts, and fails the tasks left "processing"
 * with no sign of life (a worker killed mid-run).
 */
final class PruneTasksCommand extends Command
{
    protected $signature = 'scalability:prune-tasks {--stale-hours=12 : Hours without update after which a processing task is failed}';

    protected $description = 'Deletes expired background tasks with their files and fails abandoned ones';

    public function handle(): int
    {
        $deleted = 0;

        BackgroundTask::query()->withoutGlobalScopes()->whereNotNull('expires_at')->where('expires_at', '<', now())->chunkById(200, function ($tasks) use (&$deleted): void {
            foreach ($tasks as $task) {
                $this->remove($task);
                $deleted++;
            }
        });

        $stale = BackgroundTask::query()->withoutGlobalScopes()
            ->where('status', TaskStatus::Processing->value)
            ->where('updated_at', '<', now()->subHours(max(1, (int) $this->option('stale-hours'))))
            ->toBase()
            ->update(['status' => TaskStatus::Failed->value, 'error_code' => 'abandoned', 'error_message' => 'The worker stopped before the task finished.', 'finished_at' => now(), 'expires_at' => now()->addDays((int) config('scalability.tasks.retention_days', 30)), 'updated_at' => now()]);

        $this->info("Deleted {$deleted} expired tasks, failed {$stale} abandoned tasks.");

        return self::SUCCESS;
    }

    private function remove(BackgroundTask $task): void
    {
        $disk = Storage::disk((string) ($task->artifact_disk ?: config('scalability.tasks.disk')));

        foreach (array_filter([$task->artifact_path, $task->error_report_path, $task->input_path]) as $path) {
            $disk->delete($path);
        }

        $task->forceDelete();
    }
}
