<?php

declare(strict_types=1);

namespace Modules\Payroll\Services;

use Modules\HumanResources\Contracts\EmployeeSwissPermitReaderInterface;
use Modules\Payroll\Models\PayrollEmployeeProfile;

/**
 * Gives the HR employee view the Swiss permit of the payroll profile, without copying the columns.
 */
final class EmployeeSwissPermitReader implements EmployeeSwissPermitReaderInterface
{
    public function forEmployee(string $employeeId): ?array
    {
        $profile = PayrollEmployeeProfile::query()->where('employee_id', $employeeId)->first();

        if ($profile === null || ($profile->swiss_permit_type === null && $profile->swiss_permit_number === null && $profile->swiss_permit_valid_until === null)) {
            return null;
        }

        return [
            'type' => $profile->swiss_permit_type,
            'number' => $profile->swiss_permit_number,
            'valid_until' => $profile->swiss_permit_valid_until?->toDateString(),
        ];
    }
}
