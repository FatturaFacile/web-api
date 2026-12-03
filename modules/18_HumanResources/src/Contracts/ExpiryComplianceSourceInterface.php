<?php

declare(strict_types=1);

namespace Modules\HumanResources\Contracts;

use Carbon\CarbonImmutable;

/**
 * What expires outside the Human Resources tables: work permits (Payroll profiles) and the safety certificates, PPE
 * replacements and medical visits (Health and Safety). Items already overdue are included with a negative `days_left`.
 */
interface ExpiryComplianceSourceInterface
{
    /**
     * @return array{
     *     work_permits: list<array{employee_id: string, employee_name: string|null, permit_type: string|null, valid_until: string|null, days_left: int|null, status: string}>,
     *     safety_certificates: list<array<string, mixed>>,
     *     ppe_replacements: list<array<string, mixed>>,
     *     medical_visits: list<array<string, mixed>>
     * }
     */
    public function expiring(CarbonImmutable $today, int $withinDays): array;
}
