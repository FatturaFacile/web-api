<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\FxHedgingTreasury\Models\ComplianceFinding;
use Modules\FxHedgingTreasury\Models\EstvSafeHarbourRate;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;
use Modules\FxHedgingTreasury\Models\Valuation;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * OIC 32 (Nota Integrativa) or Swiss GAAP FER 27 disclosure of the derivatives at the end of a year, with the safe harbour findings and rates of the year.
 * Every derivative is shown with its last valuation of the year; the movement of the hedge reserve is the difference of the effective portion between the
 * last valuation of the year and the last one of the previous year.
 */
final readonly class ComplianceReportService
{
    public function __construct(
        private TenantProfile $profile,
        private ComplianceStrategyResolver $strategies,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function report(int $year, ?string $jurisdiction = null): array
    {
        $jurisdiction = strtoupper($jurisdiction ?? $this->profile->jurisdiction());
        $strategy = $this->strategies->forJurisdiction($jurisdiction);
        $yearEnd = CarbonImmutable::create($year, 12, 31)->toDateString();
        $previousEnd = CarbonImmutable::create($year - 1, 12, 31)->toDateString();

        $contracts = FxHedgingDerivativeContract::query()
            ->where('jurisdiction', $jurisdiction)
            ->whereNotIn('status', [ContractStatus::Draft->value, ContractStatus::Cancelled->value])
            ->whereDate('trade_date', '<=', $yearEnd)
            ->orderBy('maturity_date')->orderBy('contract_code')->get();

        $rows = [];

        foreach ($contracts as $contract) {
            $last = Valuation::query()->where('contract_id', $contract->getKey())->whereDate('valuation_date', '<=', $yearEnd)->orderByDesc('valuation_date')->first();

            if ($last === null) {
                continue;
            }

            $previous = Valuation::query()->where('contract_id', $contract->getKey())->whereDate('valuation_date', '<=', $previousEnd)->orderByDesc('valuation_date')->first();
            $opening = $previous === null ? '0' : (string) $previous->effective_portion;
            $closing = (string) $last->effective_portion;

            $rows[] = [
                'contract_id' => (string) $contract->getKey(),
                'contract_code' => $contract->contract_code,
                'instrument_type' => $contract->instrument_type->value,
                'hedge_purpose' => $contract->hedge_purpose->value,
                'buy_currency' => $contract->buy_currency,
                'sell_currency' => $contract->sell_currency,
                'notional_amount' => (string) $contract->notional_amount,
                'maturity_date' => $contract->maturity_date->toDateString(),
                'underlying' => $contract->hedged_item_description,
                'valuation_date' => $last->valuation_date->toDateString(),
                'fair_value' => (string) $last->fair_value,
                'carrying_amount' => (string) $last->carrying_amount,
                'effective_portion' => $closing,
                'ineffective_portion' => (string) $last->ineffective_portion,
                'hierarchy_level' => $last->hierarchy_level,
                'reserve_opening' => Dec::money($opening),
                'reserve_movement' => Dec::money(Dec::sub($closing, $opening)),
                'reserve_closing' => Dec::money($closing),
            ];
        }

        $findings = ComplianceFinding::query()->whereYear('created_at', $year)->where('rule', 'estv_safe_harbour')->get();
        $risk = '0';

        foreach ($findings as $finding) {
            $risk = Dec::add($risk, (string) $finding->withholding_tax_amount);
        }

        return [
            'year' => $year,
            'jurisdiction' => $jurisdiction,
            'standard' => $strategy->standard(),
            'reporting_currency' => $this->profile->reportingCurrency(),
            'disclosure' => $strategy->disclosure($rows, $year),
            'safe_harbour' => [
                'breaches' => $findings->where('status', SafeHarbourStatus::Breach->value)->count(),
                'missing_rates' => $findings->where('status', SafeHarbourStatus::MissingRate->value)->count(),
                'blocked' => $findings->where('blocked', true)->count(),
                'withholding_tax_at_risk' => Dec::money($risk),
                'rates' => EstvSafeHarbourRate::query()->where('fiscal_year', $year)->orderBy('currency')->orderBy('direction')->get()->map(static fn (EstvSafeHarbourRate $rate): array => [
                    'currency' => $rate->currency, 'direction' => $rate->direction->value, 'category' => $rate->category->value,
                    'min_lending_rate' => $rate->min_lending_rate === null ? null : (string) $rate->min_lending_rate,
                    'max_borrowing_rate' => $rate->max_borrowing_rate === null ? null : (string) $rate->max_borrowing_rate,
                    'circular_reference' => $rate->circular_reference,
                ])->all(),
            ],
        ];
    }
}
