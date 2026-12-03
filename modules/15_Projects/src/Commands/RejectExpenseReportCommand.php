<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Sends a submitted expense report back to its author with the reason.
 */
final readonly class RejectExpenseReportCommand
{
    public function __construct(public string $reportId, public string $reason, public string $actorId) {}
}
