<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Queries\ComputeNetCurrencyExposureAndHedgeRatioQuery;
use Modules\FxHedgingTreasury\Application\Queries\SimulateFxSensitivityQuery;
use Modules\FxHedgingTreasury\Application\Services\MarketRateService;
use Modules\FxHedgingTreasury\Application\Services\TenantProfile;
use Modules\FxHedgingTreasury\Domain\Services\SensitivityCalculator;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * EUR/CHF, USD/CHF (any pair against the reporting currency) margin sensitivity: impact on the gross margin of the last twelve months, the P&L of the
 * unhedged exposure and the variance between the hedged and the unhedged position, from the live exposure matrix.
 */
final readonly class SimulateFxSensitivityHandler
{
    public function __construct(
        private TenantProfile $profile,
        private MarketRateService $rates,
        private ComputeNetCurrencyExposureAndHedgeRatioHandler $exposure,
        private SensitivityCalculator $calculator,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(SimulateFxSensitivityQuery $query): array
    {
        $matrix = $this->exposure->handle(new ComputeNetCurrencyExposureAndHedgeRatioQuery($query->asOf, $query->horizonMonths, array_keys($query->shocks)));
        $reporting = (string) $matrix['reporting_currency'];
        $margins = $this->operatingMargins($query);
        $positions = [];
        $base = '0';

        foreach ($margins as $currency => $margin) {
            $rate = $this->rates->spot($currency, $reporting, $query->asOf);

            if ($rate !== null) {
                $base = Dec::add($base, Dec::mul($margin, $rate));
            }
        }

        foreach ($matrix['currencies'] as $currency => $block) {
            if ($block['is_reporting'] || $block['to_reporting_rate'] === null) {
                continue;
            }

            $positions[$currency] = [
                'net_exposure' => (string) $block['totals']['net_exposure'],
                'forward_position' => (string) $block['totals']['forward_coverage'],
                'to_reporting_rate' => (string) $block['to_reporting_rate'],
                'operating_margin' => $margins[$currency] ?? '0',
                'hedge_ratio' => $block['totals']['hedge_ratio'] === null ? null : (string) $block['totals']['hedge_ratio'],
            ];
        }

        $result = $this->calculator->simulate($positions, $query->shocks, $base);

        return [
            'as_of' => $query->asOf->toDateString(),
            'reporting_currency' => $reporting,
            'shocks' => $query->shocks,
            'presets' => config('fx_hedging.sensitivity_presets'),
            'currencies' => $result['currencies'],
            'totals' => $result['totals'],
        ];
    }

    /**
     * Gross margin of the last twelve months per currency: net revenue of the customer invoices less the net cost of the supplier invoices.
     *
     * @return array<string, string>
     */
    private function operatingMargins(SimulateFxSensitivityQuery $query): array
    {
        $tenantId = $this->profile->tenantId();
        $reporting = $this->profile->reportingCurrency();
        $from = $query->asOf->subYear()->toDateString();
        $to = $query->asOf->toDateString();
        $margins = [];

        $sales = DB::table('invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereBetween('date', [$from, $to])
            ->whereRaw("COALESCE(invoice_type, 'standard') <> 'proforma'")
            ->where(static fn ($q) => $q->whereNull('status')->orWhere('status', '<>', 'draft'))
            ->get(['currency', 'total_net', 'invoice_type']);

        foreach ($sales as $row) {
            $currency = strtoupper((string) ($row->currency ?: $reporting));
            $net = Dec::abs((string) $row->total_net);
            $margins[$currency] = Dec::add($margins[$currency] ?? '0', $row->invoice_type === 'credit_note' ? Dec::neg($net) : (string) $row->total_net);
        }

        $costs = DB::table('passive_invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereBetween('date', [$from, $to])->get(['currency', 'total_net', 'document_type']);

        foreach ($costs as $row) {
            $currency = strtoupper((string) ($row->currency ?: $reporting));
            $net = (string) ($row->total_net ?? 0);
            $margins[$currency] = Dec::sub($margins[$currency] ?? '0', $row->document_type === 'TD04' ? Dec::neg(Dec::abs($net)) : $net);
        }

        return array_map(static fn (string $value): string => Dec::money($value), $margins);
    }
}
