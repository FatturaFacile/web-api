<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetFringeBenefitResult;

/**
 * The taxable fringe benefit of the company vehicles by employee for the monthly attendance validation of the Italian payroll
 * (Mod 077). A month that was not calculated yet is calculated on the spot; once the payroll has taken the amounts they are marked
 * as synced.
 */
final readonly class FleetFringeFeed
{
    public function __construct(private FringeBenefitService $fringe) {}

    /**
     * @return array<string, string> employee id => fringe benefit of the month (net of the employee contribution)
     */
    public function forPeriod(string $tenantId, int $year, int $month, ?string $legalEntityId): array
    {
        $period = sprintf('%04d-%02d', $year, $month);
        $query = fn () => FleetFringeBenefitResult::query()
            ->where('tenant_id', $tenantId)
            ->where('period', $period)
            ->where('jurisdiction', 'IT')
            ->whereNotNull('employee_id')
            ->when($legalEntityId !== null, static fn ($builder) => $builder->where('legal_entity_id', $legalEntityId));

        if (! $query()->exists()) {
            $this->fringe->calculate($tenantId, $period, $legalEntityId, false);
        }

        $amounts = [];

        foreach ($query()->get() as $result) {
            if (FleetDecimal::isPositive((string) $result->net_benefit)) {
                $amounts[(string) $result->employee_id] = FleetDecimal::round(FleetDecimal::add($amounts[(string) $result->employee_id] ?? '0', (string) $result->net_benefit));
            }
        }

        return $amounts;
    }

    /**
     * Marks the amounts of the month as taken by the payroll.
     */
    public function markSynced(string $tenantId, int $year, int $month, ?string $legalEntityId): void
    {
        FleetFringeBenefitResult::query()
            ->where('tenant_id', $tenantId)
            ->where('period', sprintf('%04d-%02d', $year, $month))
            ->where('jurisdiction', 'IT')
            ->when($legalEntityId !== null, static fn ($builder) => $builder->where('legal_entity_id', $legalEntityId))
            ->where('net_benefit', '>', 0)
            ->update(['payroll_status' => FleetFringeBenefitResult::PayrollSynced, 'payroll_synced_at' => now(), 'payroll_message' => null]);
    }
}
