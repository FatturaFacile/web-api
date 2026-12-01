<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\ProjectIntegration;

use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\Projects\Contracts\EmployeeCostRateProviderInterface;

/**
 * Adapter of the HR cost profile (Mod 018 and Mod 068) for the project timesheets (Mod 080): the loaded hourly cost of
 * the contract in force on the day, otherwise the hourly cost rate of the employee record.
 */
final class HrEmployeeCostRateProvider implements EmployeeCostRateProviderInterface
{
    public function hourlyCost(string $userId, string $workDate): ?string
    {
        $employee = Employee::query()->where('user_id', $userId)->first();

        if (! $employee instanceof Employee) {
            return null;
        }

        $contract = EmploymentContract::query()
            ->where('employee_id', $employee->id)
            ->whereDate('start_date', '<=', $workDate)
            ->where(fn ($query) => $query->whereNull('end_date')->orWhereDate('end_date', '>=', $workDate))
            ->orderByDesc('start_date')
            ->first();

        $loaded = $contract instanceof EmploymentContract ? (string) $contract->loaded_hourly_cost : '0';

        if (bccomp($loaded, '0', 2) > 0) {
            return $loaded;
        }

        $rate = (string) $employee->hourly_cost_rate;

        return bccomp($rate, '0', 2) > 0 ? $rate : null;
    }
}
