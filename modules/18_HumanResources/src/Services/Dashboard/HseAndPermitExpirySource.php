<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\Dashboard;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\Hse\Application\Handlers\GetExpiringSafetyCertificatesAndMedicalVisitsHandler;
use Modules\Hse\Application\Queries\GetExpiringSafetyCertificatesAndMedicalVisitsQuery;
use Modules\HumanResources\Contracts\ExpiryComplianceSourceInterface;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Services\SwissPermitComplianceService;

/**
 * Reads the expiries of Health and Safety (certificates, PPE replacements, medical visits) through its query handler and
 * those of the work permits through the Swiss permit audit of Payroll. Other kinds of deadline that Health and Safety may
 * add (appointments) are not part of the HCM dashboard and are left out.
 */
final class HseAndPermitExpirySource implements ExpiryComplianceSourceInterface
{
    private const array PermitStatuses = [
        'permit_expired' => 'expired',
        'permit_expiring' => 'expiring',
        'permit_validity_missing' => 'validity_missing',
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly GetExpiringSafetyCertificatesAndMedicalVisitsHandler $hse,
        private readonly SwissPermitComplianceService $permits,
    ) {}

    public function expiring(CarbonImmutable $today, int $withinDays): array
    {
        $items = $this->hse->handle(new GetExpiringSafetyCertificatesAndMedicalVisitsQuery((string) $this->tenantContext->getTenantId(), $today, $withinDays));
        $names = Employee::query()->whereIn('id', array_values(array_unique(array_column($items, 'employee_id'))))->pluck('full_name', 'id');
        $byType = static fn (string $type): array => array_values(array_map(
            static fn (array $item): array => $item + ['employee_name' => $names[$item['employee_id']] ?? null],
            array_filter($items, static fn (array $item): bool => $item['subject_type'] === $type),
        ));

        return [
            'work_permits' => $this->workPermits($today, $withinDays),
            'safety_certificates' => $byType('certificate'),
            'ppe_replacements' => $byType('ppe'),
            'medical_visits' => $byType('medical_visit'),
        ];
    }

    /**
     * @return list<array{employee_id: string, employee_name: string|null, permit_type: string|null, valid_until: string|null, days_left: int|null, status: string}>
     */
    private function workPermits(CarbonImmutable $today, int $withinDays): array
    {
        $permits = [];

        foreach ($this->permits->audit($today, $withinDays)['alerts'] as $alert) {
            if (! isset(self::PermitStatuses[$alert['type']])) {
                continue;
            }

            $permits[] = [
                'employee_id' => $alert['employee_id'],
                'employee_name' => $alert['employee_name'],
                'permit_type' => $alert['permit_type'],
                'valid_until' => $alert['valid_until'],
                'days_left' => $alert['days_remaining'],
                'status' => self::PermitStatuses[$alert['type']],
            ];
        }

        usort($permits, static fn (array $a, array $b): int => [$a['days_left'] ?? PHP_INT_MAX, $a['employee_id']] <=> [$b['days_left'] ?? PHP_INT_MAX, $b['employee_id']]);

        return $permits;
    }
}
