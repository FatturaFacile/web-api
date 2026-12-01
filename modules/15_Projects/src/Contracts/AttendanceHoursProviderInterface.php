<?php

declare(strict_types=1);

namespace Modules\Projects\Contracts;

/**
 * Port towards the working time recording (Mod 072): the hours an employee clocked on each day, and the labour
 * regime that applies to them. The default binding answers "no attendance data"; the Human Resources module binds
 * the real adapter.
 */
interface AttendanceHoursProviderInterface
{
    /**
     * Clocked hours per local day (Y-m-d => decimal hours with two decimals). Days without any record are absent.
     *
     * @return array<string, string>
     */
    public function clockedHours(string $userId, string $from, string $to): array;

    /**
     * Labour regime of the employee: CH (Swiss Labour Act) or IT (Legislative Decree 66/2003).
     *
     * @return 'CH'|'IT'
     */
    public function regime(string $userId): string;

    /**
     * Whether the date is a public holiday for the employee (their canton or the Italian calendar).
     */
    public function isPublicHoliday(string $userId, string $date): bool;
}
