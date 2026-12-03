<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Modules\Projects\Contracts\EmployeeCostRateProviderInterface;

/**
 * Default binding when no HR cost profile is available: the rate cards of the project decide the cost.
 */
final class NullEmployeeCostRateProvider implements EmployeeCostRateProviderInterface
{
    public function hourlyCost(string $userId, string $workDate): ?string
    {
        return null;
    }
}
