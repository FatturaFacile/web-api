<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use Illuminate\Contracts\Filesystem\Filesystem;
use Illuminate\Support\Facades\Storage;
use Modules\PlatformScalability\Models\BackgroundTask;
use Modules\PlatformScalability\Services\TaskTracker;

/**
 * Runtime services a handler uses: parameters, the shared storage disk (no local container filesystem), progress reporting throttled to a flush
 * interval, and the cancellation check.
 */
final class TaskContext
{
    private int $sinceFlush = 0;

    public function __construct(
        public readonly BackgroundTask $task,
        private readonly TaskTracker $tracker,
    ) {}

    public function tenantId(): string
    {
        return (string) $this->task->tenant_id;
    }

    /**
     * @return array<string, mixed>
     */
    public function parameters(): array
    {
        return $this->task->parameters ?? [];
    }

    public function disk(): Filesystem
    {
        return Storage::disk((string) config('scalability.tasks.disk'));
    }

    public function diskName(): string
    {
        return (string) config('scalability.tasks.disk');
    }

    /**
     * Relative path of a file of this task: background-tasks/{tenant}/{task}/{name}.
     */
    public function path(string $name): string
    {
        return trim((string) config('scalability.tasks.directory'), '/').'/'.$this->tenantId().'/'.$this->task->getKey().'/'.$name;
    }

    /**
     * Records progress; the database is written once every progress_flush_every rows, or at once with $force.
     */
    public function progress(int $processed, ?int $total, int $failed = 0, bool $force = false): void
    {
        $this->sinceFlush++;

        if (! $force && $this->sinceFlush < (int) config('scalability.tasks.progress_flush_every', 100)) {
            return;
        }

        $this->sinceFlush = 0;
        $this->tracker->progress((string) $this->task->getKey(), $processed, $total, $failed);
    }

    public function shouldStop(): bool
    {
        return $this->tracker->cancelRequested((string) $this->task->getKey());
    }
}
