<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Illuminate\Support\Facades\DB;
use Modules\Projects\Contracts\AttendanceHoursProviderInterface;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\TimesheetPeriod;
use Modules\Projects\Queries\GetWeeklyTimesheetMatrixQuery;
use Modules\Projects\Support\IsoWeek;
use Modules\Projects\Support\Money;

/**
 * Read side of the weekly grid (Mod 080): rows of project, WBS node, ticket, activity and billable flag with one cell per
 * day, the totals, and the comparison with the clocked attendance (Mod 072) of each day.
 */
final readonly class WeeklyTimesheetMatrixService
{
    public function __construct(
        private AttendanceReconciliationService $reconciliation,
        private AttendanceHoursProviderInterface $attendance,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetWeeklyTimesheetMatrixQuery $query): array
    {
        $week = IsoWeek::parse($query->weekIso);
        $dates = $week->dates();
        $period = TimesheetPeriod::query()->where('employee_id', $query->employeeId)->where('week_iso', $week->toString())->first();
        $periodEditable = $period?->isEditable() ?? true;

        $entries = ProjectTimesheet::query()
            ->with(['project', 'wbsNode'])
            ->where('user_id', $query->employeeId)
            ->whereDate('work_date', '>=', $dates[0])
            ->whereDate('work_date', '<=', $dates[6])
            ->orderBy('work_date')
            ->get();
        $tickets = $this->tickets($entries->pluck('ticket_id')->filter()->unique()->values()->all());

        $rows = [];
        $daily = array_fill_keys($dates, '0');
        $billable = '0';

        foreach ($entries as $entry) {
            $activity = $entry->activity_type_code ?? WeeklyTimesheetService::DefaultActivity;
            $key = implode('|', [$entry->project_id, $entry->wbs_node_id ?? '', $entry->ticket_id ?? '', $activity, $entry->is_billable ? '1' : '0']);
            $date = $entry->work_date->toDateString();

            $rows[$key] ??= [
                'key' => $key,
                'project_id' => (string) $entry->project_id,
                'project_name' => $entry->project?->name,
                'project_number' => $entry->project?->project_number,
                'wbs_node_id' => $entry->wbs_node_id,
                'wbs_name' => $entry->wbsNode?->title,
                'ticket_id' => $entry->ticket_id,
                'ticket_label' => $tickets[$entry->ticket_id] ?? null,
                'activity_type_code' => $activity,
                'is_billable' => (bool) $entry->is_billable,
                'total_hours' => '0.00',
                'cells' => [],
            ];

            $rows[$key]['cells'][$date] = [
                'entry_id' => (string) $entry->id,
                'hours' => (string) $entry->hours_worked,
                'description' => $entry->work_summary,
                'approval_status' => $entry->approval_status,
                'billing_status' => $entry->billing_status,
                'internal_cost_rate' => (string) $entry->cost_rate,
                'external_billing_rate' => (string) $entry->charge_rate,
                'is_editable' => $entry->isEditable() && $periodEditable,
            ];
            $rows[$key]['total_hours'] = Money::amount(Money::add($rows[$key]['total_hours'], $entry->hours_worked));
            $daily[$date] = Money::add($daily[$date], $entry->hours_worked);

            if ($entry->is_billable) {
                $billable = Money::add($billable, $entry->hours_worked);
            }
        }

        $total = Money::add(...array_values($daily));
        $comparison = $this->reconciliation->forWeek($query->employeeId, $week);

        return [
            'period' => $this->period($period, $week, $total, $billable),
            'days' => array_map(fn (string $date, int $index): array => [
                'date' => $date,
                'weekday' => $index + 1,
                'is_holiday' => $this->attendance->isPublicHoliday($query->employeeId, $date),
            ], $dates, array_keys($dates)),
            'rows' => array_values($rows),
            'totals' => [
                'daily' => array_map(fn (string $hours): string => Money::amount($hours), $daily),
                'total' => Money::amount($total),
                'billable' => Money::amount($billable),
                'non_billable' => Money::amount(Money::sub($total, $billable)),
                'utilization_pct' => Money::isPositive($total) ? Money::amount(Money::mul(Money::div($billable, $total) ?? '0', '100')) : '0.00',
            ],
            'attendance' => $comparison,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function period(?TimesheetPeriod $period, IsoWeek $week, string $total, string $billable): array
    {
        return [
            'id' => $period?->id,
            'week_iso' => $week->toString(),
            'start_date' => $week->start()->toDateString(),
            'end_date' => $week->end()->toDateString(),
            'status' => $period->status ?? TimesheetPeriod::Draft,
            'total_logged_hours' => Money::amount($total),
            'billable_hours' => Money::amount($billable),
            'non_billable_hours' => Money::amount(Money::sub($total, $billable)),
            'rejection_reason' => $period?->rejection_reason,
            'line_manager_approved_by' => $period?->line_manager_approved_by,
            'line_manager_approved_at' => $period?->line_manager_approved_at?->toIso8601String(),
            'is_editable' => $period?->isEditable() ?? true,
        ];
    }

    /**
     * @param  list<string>  $ids
     * @return array<string, string>
     */
    private function tickets(array $ids): array
    {
        if ($ids === []) {
            return [];
        }

        return DB::table('esm_tickets')->whereIn('id', $ids)->get(['id', 'ticket_number', 'subject'])
            ->mapWithKeys(fn (object $ticket): array => [(string) $ticket->id => $ticket->ticket_number.' · '.$ticket->subject])
            ->all();
    }
}
