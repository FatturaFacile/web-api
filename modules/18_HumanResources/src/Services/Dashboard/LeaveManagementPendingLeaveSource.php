<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Dashboard;

use Carbon\CarbonImmutable;
use Modules\HumanResources\Contracts\PendingLeaveSourceInterface;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\LeaveRequest as HrLeaveRequest;
use Modules\LeaveManagement\Models\LeaveRequest as ManagedLeaveRequest;

/**
 * The pending requests of the Leave Management module (Mod 074) plus those of the Human Resources leave desk that no Mod 074
 * request mirrors, so that a request never counts twice. Both models are limited to the active company.
 */
final class LeaveManagementPendingLeaveSource implements PendingLeaveSourceInterface
{
    private const string Pending = 'pending_approval';

    public function pending(CarbonImmutable $today): array
    {
        $managed = ManagedLeaveRequest::query()->where('status', self::Pending)->get();
        $mirrored = $managed->pluck('hr_leave_request_id')->filter()->all();
        $desk = HrLeaveRequest::query()->with('leaveType')->where('status', self::Pending)->whereNotIn('id', $mirrored)->get();
        $names = Employee::query()->whereIn('id', [...$managed->pluck('employee_id')->all(), ...$desk->pluck('employee_id')->all()])->pluck('full_name', 'id');
        $items = [];

        foreach ($managed as $request) {
            $items[] = [
                'request_id' => (string) $request->id,
                'source' => 'leave_management',
                'employee_id' => (string) $request->employee_id,
                'employee_name' => $names[$request->employee_id] ?? null,
                'leave_type' => (string) $request->leave_type,
                'start_date' => $request->start_date->format('Y-m-d'),
                'end_date' => $request->end_date->format('Y-m-d'),
                'requested_days' => (string) $request->requested_days,
                'submitted_at' => $request->created_at?->toIso8601String(),
                'days_waiting' => $this->waiting($request->created_at, $today),
            ];
        }

        foreach ($desk as $request) {
            $items[] = [
                'request_id' => (string) $request->id,
                'source' => 'human_resources',
                'employee_id' => (string) $request->employee_id,
                'employee_name' => $names[$request->employee_id] ?? null,
                'leave_type' => $request->leaveType?->code,
                'start_date' => $request->start_date->format('Y-m-d'),
                'end_date' => $request->end_date->format('Y-m-d'),
                'requested_days' => (string) $request->total_days,
                'submitted_at' => $request->created_at?->toIso8601String(),
                'days_waiting' => $this->waiting($request->created_at, $today),
            ];
        }

        usort($items, static fn (array $a, array $b): int => [$b['days_waiting'], $a['request_id']] <=> [$a['days_waiting'], $b['request_id']]);

        return $items;
    }

    private function waiting(mixed $submittedAt, CarbonImmutable $today): int
    {
        if ($submittedAt === null) {
            return 0;
        }

        return max(0, (int) CarbonImmutable::parse($submittedAt)->startOfDay()->diffInDays($today->startOfDay(), false));
    }
}
