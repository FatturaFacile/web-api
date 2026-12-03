<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\Middleware\WithoutOverlapping;
use Illuminate\Queue\SerializesModels;
use Modules\CollaborationWorkspace\Application\Commands\SyncUserCalendarDeltaCommand;
use Modules\CollaborationWorkspace\Application\Handlers\SyncUserCalendarDeltaHandler;

/**
 * The queued delta synchronisation of one calendar binding. Two runs for the same binding never overlap.
 */
final class SyncUserCalendarJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 2;

    public int $timeout = 300;

    public function __construct(
        public readonly string $tenantId,
        public readonly string $bindingId,
    ) {}

    /**
     * @return list<object>
     */
    public function middleware(): array
    {
        return [(new WithoutOverlapping('collaboration-calendar-'.$this->bindingId))->releaseAfter(60)->expireAfter(600)];
    }

    public function handle(SyncUserCalendarDeltaHandler $handler): void
    {
        $handler->handle(new SyncUserCalendarDeltaCommand($this->tenantId, $this->bindingId));
    }
}
