<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Queries;

use Modules\DebtAndLeasing\Application\Services\LeasingScheduleService;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Domain\Enums\LeasingStatus;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;

/**
 * Nota Integrativa ex art. 2427 n. 22 c.c.: for the leases booked with the patrimonial method (OIC 12), the effects the
 * financial method would have had (value of the asset, depreciation, implicit liability, financial charges, result and equity).
 */
final readonly class GenerateNotaIntegrativaLeasingReportQuery
{
    private const array SUMMED = [
        'implicit_asset_value', 'depreciation_of_year', 'cumulative_depreciation', 'net_book_value', 'implicit_liability', 'financial_charges',
        'installments_paid', 'maxicanone_competence', 'deferred_maxicanone', 'patrimonial_cost', 'financial_method_cost', 'pre_tax_result_delta',
        'cumulative_result_delta', 'equity_effect_gross', 'tax_effect', 'equity_effect_net',
    ];

    public function __construct(
        private LeasingScheduleService $leases,
        private DebtStrategyResolver $strategies,
        private FinancialActuarialEngine $engine,
    ) {}

    /**
     * @return array{tax_rate_percent: string, fiscal_year: int|null, contracts: list<array<string, mixed>>, totals: list<array<string, mixed>>}
     */
    public function __invoke(?int $fiscalYear = null, ?string $leasingId = null, string $taxRatePercent = '24'): array
    {
        $contracts = LeasingContractSchedule::query()
            ->where('accounting_method', LeasingAccountingMethod::FINANCIAL_COMMITMENT_OIC12->value)
            ->whereIn('status', [LeasingStatus::ACTIVE->value, LeasingStatus::REDEEMED->value])
            ->when($leasingId !== null, static fn ($query) => $query->whereKey($leasingId))
            ->orderBy('contract_number')
            ->get();

        if ($leasingId !== null && $contracts->isEmpty()) {
            throw DebtLeasingException::because('lease_not_oic12', [], 404);
        }

        $strategy = $this->strategies->italian();
        $report = [];
        $totals = [];
        foreach ($contracts as $lease) {
            $table = $strategy->notaIntegrativa($this->leases->terms($lease), $taxRatePercent);
            if ($fiscalYear !== null) {
                $table = array_values(array_filter($table, static fn (array $row): bool => $row['fiscal_year'] === $fiscalYear));
            }
            $report[] = [
                'leasing_id' => (string) $lease->id,
                'contract_number' => $lease->contract_number,
                'currency' => $lease->currency,
                'implicit_rate_percent' => (string) ($lease->implicit_interest_rate_tir ?? $this->leases->implicitRate($lease)['annual_rate_percent']),
                'rows' => $table,
            ];
            foreach ($table as $row) {
                $year = (int) $row['fiscal_year'];
                $totals[$year] ??= ['fiscal_year' => $year] + array_fill_keys(self::SUMMED, '0.00');
                foreach (self::SUMMED as $field) {
                    $totals[$year][$field] = bcadd($totals[$year][$field], (string) $row[$field], 2);
                }
            }
        }
        ksort($totals);

        return [
            'tax_rate_percent' => $this->engine->round($taxRatePercent, 2),
            'fiscal_year' => $fiscalYear,
            'contracts' => $report,
            'totals' => array_values($totals),
        ];
    }
}
