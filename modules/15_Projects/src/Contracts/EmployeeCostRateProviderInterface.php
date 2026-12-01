<?php

declare(strict_types=1);

namespace Modules\Projects\Contracts;

/**
 * Port towards the HR cost profile (Mod 018 and Mod 068): the internal hourly cost of an employee on a day of work.
 * The default binding answers null (no profile); the Human Resources module binds the real adapter.
 */
interface EmployeeCostRateProviderInterface
{
    /**
     * The loaded hourly cost of the person on the date, or null when the HR profile has none.
     */
    public function hourlyCost(string $userId, string $workDate): ?string;
}
