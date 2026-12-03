<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services;

use App\Models\Tenant;
use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\Notification;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeResidencePermit;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\HumanResources\Models\HrDeadlineAlert;
use Modules\HumanResources\Notifications\HrDeadlineNotification;

/**
 * The daily scan of the HR deadlines of a tenant: the end of a fixed-term contract, the end of the probation and the
 * expiry of a residence permit. A deadline alerts HR and the line manager at exactly 60, 30 and 7 days before; each alert
 * is logged, so running the scan twice on the same day sends nothing twice.
 */
final class HrDeadlineScanner
{
    /** Days before the deadline at which an alert goes out. */
    public const array Thresholds = [60, 30, 7];

    /** Roles of the tenant membership that hear about every deadline. */
    public const array Roles = ['hr'];

    /**
     * @return int the number of alerts sent
     */
    public function scan(string $tenantId, CarbonImmutable $today): int
    {
        $sent = 0;

        foreach ($this->deadlines($tenantId, $today) as $deadline) {
            $daysLeft = (int) $today->startOfDay()->diffInDays(CarbonImmutable::parse($deadline['due'])->startOfDay(), false);

            if (! in_array($daysLeft, self::Thresholds, true)) {
                continue;
            }

            try {
                $alert = HrDeadlineAlert::create([
                    'tenant_id' => $tenantId, 'subject_type' => $deadline['type'], 'subject_id' => $deadline['id'],
                    'threshold_days' => $daysLeft, 'alert_date' => $deadline['due'],
                ]);
            } catch (UniqueConstraintViolationException) {
                continue;
            }

            $users = User::query()->whereIn('id', $this->recipients($tenantId, $deadline['employee']))->get();

            if ($users->isNotEmpty()) {
                Notification::send($users, new HrDeadlineNotification($deadline['activity'], $deadline['id'], (string) $deadline['employee']->id, (string) $deadline['employee']->full_name, $deadline['due'], $daysLeft));
            }

            $alert->update(['recipients_count' => $users->count()]);
            $sent++;
        }

        return $sent;
    }

    /**
     * @return list<array{type: string, activity: string, id: string, due: string, employee: Employee}>
     */
    private function deadlines(string $tenantId, CarbonImmutable $today): array
    {
        $horizon = $today->addDays(max(self::Thresholds))->toDateString();
        $items = [];

        $contracts = EmploymentContract::query()->where('tenant_id', $tenantId)->where('is_active', true)->with('employee')->get();

        foreach ($contracts as $contract) {
            $employee = $contract->employee;

            if ($employee === null || in_array($employee->employment_status, ['terminated', 'offboarding', 'retired'], true)) {
                continue;
            }

            if ($contract->contract_type === 'fixed_term' && $contract->end_date !== null && $contract->end_date->toDateString() <= $horizon) {
                $items[] = ['type' => 'contract_end', 'activity' => 'hr_contract_expiring', 'id' => (string) $contract->id, 'due' => $contract->end_date->toDateString(), 'employee' => $employee];
            }

            if ($employee->employment_status === 'probation' && $contract->probation_end_date !== null && $contract->probation_end_date->toDateString() <= $horizon) {
                $items[] = ['type' => 'probation_end', 'activity' => 'hr_probation_ending', 'id' => (string) $contract->id, 'due' => $contract->probation_end_date->toDateString(), 'employee' => $employee];
            }
        }

        // A permit followed by a permit that expires later (the renewal) no longer counts.
        $permits = EmployeeResidencePermit::query()->where('tenant_id', $tenantId)->whereNotNull('expires_on')->with('employee')->get();
        $latest = $permits->groupBy('employee_id')->map(fn ($group): string => (string) $group->max(fn (EmployeeResidencePermit $p): string => $p->expires_on->toDateString()));

        foreach ($permits as $permit) {
            $due = $permit->expires_on->toDateString();

            if ($permit->employee !== null && $due <= $horizon && $latest[$permit->employee_id] <= $due) {
                $items[] = ['type' => 'residence_permit', 'activity' => 'hr_residence_permit_expiring', 'id' => (string) $permit->id, 'due' => $due, 'employee' => $permit->employee];
            }
        }

        return $items;
    }

    /**
     * The HR managers and the user of the line manager of the employee.
     *
     * @return list<string>
     */
    private function recipients(string $tenantId, Employee $employee): array
    {
        $ids = Tenant::query()->find($tenantId)?->users()->wherePivotIn('role', self::Roles)->pluck('users.id')->map(fn (mixed $id): string => (string) $id)->all() ?? [];

        if ($employee->manager_id !== null) {
            $managerUser = Employee::query()->where('tenant_id', $tenantId)->whereKey($employee->manager_id)->value('user_id');

            if (is_string($managerUser) && $managerUser !== '') {
                $ids[] = $managerUser;
            }
        }

        return array_values(array_unique($ids));
    }
}
