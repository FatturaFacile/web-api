<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\ProjectIntegration;

use Modules\HumanResources\Models\Employee;
use Modules\Projects\Contracts\LineManagerResolverInterface;

/**
 * Adapter of the organisation chart (Mod 018) for the weekly project timesheets (Mod 080): the user of the manager of
 * the employee record.
 */
final class HrLineManagerResolver implements LineManagerResolverInterface
{
    public function lineManagerUserId(string $employeeUserId): ?string
    {
        $employee = Employee::query()->where('user_id', $employeeUserId)->first();
        $managerId = $employee?->manager_id;

        if ($managerId === null) {
            return null;
        }

        $userId = Employee::query()->whereKey($managerId)->value('user_id');

        return is_string($userId) && $userId !== '' ? $userId : null;
    }
}
