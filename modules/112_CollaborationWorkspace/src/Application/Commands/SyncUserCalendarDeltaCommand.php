<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

/**
 * Runs the delta synchronisation of one calendar binding (the scheduled run, a queued job or the "sync now" button).
 */
final readonly class SyncUserCalendarDeltaCommand
{
    public function __construct(
        public string $tenantId,
        public string $bindingId,
    ) {}
}
