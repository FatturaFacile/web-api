<?php

declare(strict_types=1);

namespace Modules\Projects\Queries;

/**
 * Approved billable hours and expense lines that wait for invoicing (billing status ReadyToBill), grouped by customer,
 * project and WBS node, for the billing queue of Mod 081.
 */
final readonly class GetUnbilledProjectHoursQuery
{
    public function __construct(public ?string $projectId = null, public ?string $upToDate = null) {}
}
