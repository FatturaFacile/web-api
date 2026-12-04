<?php

declare(strict_types=1);

namespace Modules\HumanResources\Contracts;

/**
 * Read-through to the Swiss residence permit that the payroll profile holds (B, C, L, G, ...), so the HR employee view
 * shows it without a duplicate column. Implemented by the Payroll module.
 */
interface EmployeeSwissPermitReaderInterface
{
    /**
     * @return array{type: string|null, number: string|null, valid_until: string|null}|null null when the employee has no payroll profile or no permit data
     */
    public function forEmployee(string $employeeId): ?array;
}
