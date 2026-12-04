<?php

declare(strict_types=1);

namespace Modules\ResourcePlanning\Application\Handlers;

use BackedEnum;
use Carbon\CarbonImmutable;
use Modules\ResourcePlanning\Domain\Contracts\TimesheetActualsPort;
use Modules\ResourcePlanning\Domain\Exceptions\ResourceNotFoundException;
use Modules\ResourcePlanning\Infrastructure\Models\ResourceAllocation;

/**
 * Planned against actual of an allocation: the hours booked on it, the hours the timesheets of the employee recorded on the same project (and WBS
 * node) inside its dates, the variance, and the hours that should have been worked by today at the planned pace.
 */
final class GetAllocationActualsHandler
{
    public function __construct(private readonly TimesheetActualsPort $timesheets) {}

    /**
     * @return array<string, mixed>
     *
     * @throws ResourceNotFoundException allocation_not_found
     */
    public function handle(string $allocationId, ?CarbonImmutable $asOf = null): array
    {
        $allocation = ResourceAllocation::query()->find($allocationId)
            ?? throw new ResourceNotFoundException('allocation_not_found', 'The allocation does not exist.');

        $planned = (float) $allocation->total_allocated_hours;
        $start = CarbonImmutable::parse($allocation->start_date)->startOfDay();
        $end = CarbonImmutable::parse($allocation->end_date)->startOfDay();
        $today = ($asOf ?? CarbonImmutable::today())->startOfDay();

        $actual = $allocation->project_id === null
            ? ['total' => 0.0, 'billable' => 0.0, 'approved' => 0.0]
            : $this->timesheets->workedHours((string) $allocation->employee_id, (string) $allocation->project_id, $allocation->wbs_node_id, $start->toDateString(), $end->toDateString());

        $elapsed = $today->lt($start) ? 0 : $start->diffInDays(min($today, $end)) + 1;
        $span = $start->diffInDays($end) + 1;
        $expected = $span > 0 ? round($planned * $elapsed / $span, 2) : 0.0;

        return [
            'allocation_id' => (string) $allocation->id,
            'employee_id' => (string) $allocation->employee_id,
            'project_id' => $allocation->project_id,
            'wbs_node_id' => $allocation->wbs_node_id,
            'booking_type' => $allocation->booking_type instanceof BackedEnum ? $allocation->booking_type->value : (string) $allocation->booking_type,
            'start_date' => $start->toDateString(),
            'end_date' => $end->toDateString(),
            'planned_hours' => round($planned, 2),
            'actual_hours' => $actual['total'],
            'actual_billable_hours' => $actual['billable'],
            'actual_approved_hours' => $actual['approved'],
            'variance_hours' => round($actual['total'] - $planned, 2),
            'remaining_hours' => round(max($planned - $actual['total'], 0.0), 2),
            'consumed_percent' => $planned > 0 ? round($actual['total'] / $planned * 100, 2) : 0.0,
            'expected_hours_to_date' => $expected,
            'behind_schedule' => $expected > $actual['total'] + 0.005,
            'over_budget' => $actual['total'] > $planned + 0.005,
            'as_of' => $today->toDateString(),
        ];
    }
}
