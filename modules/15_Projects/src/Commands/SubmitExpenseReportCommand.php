<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

/**
 * Sends the expense report for approval.
 */
final readonly class SubmitExpenseReportCommand
{
    public function __construct(public string $reportId, public string $actorId) {}
}
