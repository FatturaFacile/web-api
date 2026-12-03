<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Services;

use Modules\JobCostAllocation\Domain\ValueObjects\EmployeeHours;
use Modules\JobCostAllocation\Domain\ValueObjects\HoursReconciliationLine;

/**
 * Reconciles the hours paid at payroll with the hours booked on job orders. Whatever was paid but not booked is indirect (general workshop work, internal
 * meetings, waiting time) and is valued at the employee's blended hourly cost; it is then spread over the active jobs by the allocation engine.
 */
final class IndirectHourReconciler
{
    /**
     * @param  list<EmployeeHours>  $employees
     * @return list<HoursReconciliationLine>
     */
    public function reconcile(array $employees): array
    {
        $lines = [];

        foreach ($employees as $employee) {
            $difference = bcsub($employee->payrollHours, $employee->directHours, 2);
            $isOverbooked = bccomp($difference, '0', 2) < 0;
            $indirect = $isOverbooked ? '0.00' : $difference;
            $rate = bccomp($employee->payrollHours, '0', 2) > 0
                ? bcdiv($employee->payrollCost, $employee->payrollHours, 4)
                : '0.0000';

            $lines[] = new HoursReconciliationLine(
                $employee->employeeId,
                $employee->departmentId,
                bcadd($employee->payrollHours, '0', 2),
                bcadd($employee->directHours, '0', 2),
                $indirect,
                $isOverbooked ? bcmul($difference, '-1', 2) : '0.00',
                $rate,
                $this->roundHalfEven(bcmul($indirect, $rate, 8), 2),
            );
        }

        return $lines;
    }

    /**
     * @param  list<HoursReconciliationLine>  $lines
     * @return numeric-string
     */
    public function totalIndirectCost(array $lines): string
    {
        $total = '0.00';

        foreach ($lines as $line) {
            $total = bcadd($total, $line->indirectCost, 2);
        }

        return $total;
    }

    /**
     * Banker's rounding (half to even) of a non-negative bcmath number to $scale decimals.
     *
     * @return numeric-string
     */
    public function roundHalfEven(string $value, int $scale): string
    {
        $shifted = bcmul($value, bcpow('10', (string) $scale), 8);
        $floor = bcadd($shifted, '0', 0);
        $cmp = bccomp(bcsub($shifted, $floor, 8), '0.5', 8);

        if ($cmp > 0 || ($cmp === 0 && bcmod($floor, '2') !== '0')) {
            $floor = bcadd($floor, '1', 0);
        }

        return bcdiv($floor, bcpow('10', (string) $scale), $scale);
    }
}
