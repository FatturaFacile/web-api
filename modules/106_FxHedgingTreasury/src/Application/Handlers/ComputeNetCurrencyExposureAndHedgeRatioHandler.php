<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Queries\ComputeNetCurrencyExposureAndHedgeRatioQuery;
use Modules\FxHedgingTreasury\Application\Services\MarketRateService;
use Modules\FxHedgingTreasury\Application\Services\TenantProfile;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Services\ExposureMatrixBuilder;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\CommercialItemResolver;
use Modules\FxHedgingTreasury\Models\FxHedgingDerivativeContract;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Collects, in real time, the foreign currency positions of the company (bank balances, open customer invoices and confirmed sales orders, open
 * supplier invoices and confirmed purchase orders) and the active hedging contracts, and builds the monthly exposure and hedge ratio matrix.
 *
 * Sales orders and purchase orders count only for the part not yet invoiced, so a document is never counted twice. A hedging position is long the
 * buy currency of a contract (its remaining notional) and short the sell currency (the remaining notional at the contract rate), in the month of maturity.
 */
final readonly class ComputeNetCurrencyExposureAndHedgeRatioHandler
{
    private const array DEFAULT_CURRENCIES = ['EUR', 'CHF', 'USD', 'GBP'];

    public function __construct(
        private TenantProfile $profile,
        private MarketRateService $rates,
        private ExposureMatrixBuilder $builder,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(ComputeNetCurrencyExposureAndHedgeRatioQuery $query): array
    {
        $reporting = $this->profile->reportingCurrency();
        $asOf = $query->asOf->startOfDay();
        $items = $this->items($asOf, $reporting);
        $hedges = $this->hedges();
        $currencies = array_values(array_unique(array_map('strtoupper', [...self::DEFAULT_CURRENCIES, $reporting, ...$query->currencies])));

        $matrix = $this->builder->build($items, $hedges, $asOf, max(1, min(36, $query->horizonMonths)), $reporting, $currencies);

        $summary = ['net_exposure' => '0', 'forward_coverage' => '0', 'uncovered_exposure' => '0'];
        $absNet = '0';
        $covered = '0';
        $alerts = [];
        $missingRates = [];

        foreach ($matrix['currencies'] as $currency => &$block) {
            $rate = $this->rates->spot($currency, $reporting, $asOf);
            $block['to_reporting_rate'] = $rate;

            if ($rate === null) {
                $missingRates[] = $currency;
            }

            foreach ($block['rows'] as $row) {
                if (in_array($row['status'], [ExposureMatrixBuilder::UNDER_HEDGED, ExposureMatrixBuilder::OVER_HEDGED], true)) {
                    $alerts[] = [
                        'currency' => $currency, 'month' => $row['month'], 'status' => $row['status'], 'hedge_ratio' => $row['hedge_ratio'],
                        'net_exposure' => $row['net_exposure'], 'uncovered_exposure' => $row['uncovered_exposure'],
                    ];
                }
            }

            if ($block['is_reporting'] || $rate === null) {
                continue;
            }

            foreach (['net_exposure', 'forward_coverage', 'uncovered_exposure'] as $field) {
                $summary[$field] = Dec::add($summary[$field], Dec::mul((string) $block['totals'][$field], $rate));
            }

            foreach ($block['rows'] as $row) {
                $absNet = Dec::add($absNet, Dec::mul(Dec::abs((string) $row['net_exposure']), $rate));
                $opposite = (Dec::isNegative((string) $row['net_exposure']) && Dec::isPositive((string) $row['forward_coverage']))
                    || (Dec::isPositive((string) $row['net_exposure']) && Dec::isNegative((string) $row['forward_coverage']));

                if ($opposite) {
                    $smaller = Dec::cmp(Dec::abs((string) $row['forward_coverage']), Dec::abs((string) $row['net_exposure'])) < 0 ? (string) $row['forward_coverage'] : (string) $row['net_exposure'];
                    $covered = Dec::add($covered, Dec::mul(Dec::abs($smaller), $rate));
                }
            }
        }

        unset($block);

        return [
            'as_of' => $asOf->toDateString(),
            'reporting_currency' => $reporting,
            'months' => $matrix['months'],
            'currencies' => $matrix['currencies'],
            'summary' => [
                'net_exposure_reporting' => Dec::money($summary['net_exposure']),
                'forward_coverage_reporting' => Dec::money($summary['forward_coverage']),
                'uncovered_exposure_reporting' => Dec::money($summary['uncovered_exposure']),
                'hedge_ratio_overall' => Dec::isZero($absNet) ? null : Dec::round(Dec::mul(Dec::div($covered, $absNet), '100'), 2),
                'currencies_without_rate' => $missingRates,
            ],
            'policy' => ['min_ratio' => (string) config('fx_hedging.hedge_policy.min_ratio'), 'max_ratio' => (string) config('fx_hedging.hedge_policy.max_ratio')],
            'alerts' => $alerts,
        ];
    }

    /**
     * @return list<array{currency: string, date: string, kind: string, amount: string}>
     */
    private function items(CarbonImmutable $asOf, string $reporting): array
    {
        $tenantId = $this->profile->tenantId();
        $today = $asOf->toDateString();
        $items = [];

        foreach (DB::table('bank_accounts')->where('tenant_id', $tenantId)->whereNull('deleted_at')->where('is_active', true)->get(['currency', 'current_balance']) as $row) {
            $items[] = ['currency' => (string) $row->currency, 'date' => $today, 'kind' => 'bank', 'amount' => (string) $row->current_balance];
        }

        $invoices = DB::table('invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')
            ->whereRaw("COALESCE(invoice_type, 'standard') <> 'proforma'")
            ->where(static fn ($q) => $q->whereNull('status')->orWhere('status', '<>', 'draft'))
            ->where(static fn ($q) => $q->whereNull('payment_status')->orWhere('payment_status', '<>', 'paid'))
            ->get(['currency', 'due_date', 'date', 'total_gross', 'total_paid', 'invoice_type']);

        foreach ($invoices as $row) {
            $open = Dec::sub((string) $row->total_gross, (string) ($row->total_paid ?? 0));
            $items[] = [
                'currency' => (string) ($row->currency ?: $reporting), 'date' => $this->date($row->due_date ?? $row->date, $today), 'kind' => 'receivable',
                'amount' => $row->invoice_type === 'credit_note' ? Dec::neg(Dec::abs($open)) : $open,
            ];
        }

        $salesOrders = DB::table('sales_orders')->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereIn('status', CommercialItemResolver::OPEN_SALES_ORDER_STATUSES)
            ->get(['currency', 'total_gross', 'invoiced_percentage', 'confirmed_delivery_date', 'requested_delivery_date', 'due_date', 'date']);

        foreach ($salesOrders as $row) {
            $open = Dec::mul((string) $row->total_gross, Dec::sub('1', Dec::div((string) ($row->invoiced_percentage ?? 0), '100')));

            if (Dec::isPositive($open)) {
                $items[] = [
                    'currency' => (string) ($row->currency ?: $reporting), 'kind' => 'sales_order', 'amount' => $open,
                    'date' => $this->date($row->confirmed_delivery_date ?? $row->requested_delivery_date ?? $row->due_date ?? $row->date, $today),
                ];
            }
        }

        $payables = DB::table('passive_invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')
            ->where(static fn ($q) => $q->whereNull('payment_status')->orWhere('payment_status', '<>', 'paid'))
            ->get(['currency', 'due_date', 'date', 'total_amount', 'total_paid', 'document_type']);

        foreach ($payables as $row) {
            $open = Dec::sub((string) $row->total_amount, (string) ($row->total_paid ?? 0));
            $items[] = [
                'currency' => (string) ($row->currency ?: $reporting), 'date' => $this->date($row->due_date ?? $row->date, $today), 'kind' => 'payable',
                'amount' => $row->document_type === 'TD04' ? Dec::neg(Dec::abs($open)) : $open,
            ];
        }

        $invoicedByOrder = DB::table('passive_invoices')->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereNotNull('purchase_order_id')
            ->selectRaw('purchase_order_id, SUM(total_amount) AS invoiced')->groupBy('purchase_order_id')->pluck('invoiced', 'purchase_order_id');

        $purchaseOrders = DB::table('purchase_orders')->where('tenant_id', $tenantId)->whereNull('deleted_at')->whereIn('status', CommercialItemResolver::OPEN_PURCHASE_ORDER_STATUSES)
            ->get(['id', 'currency', 'total_gross', 'promised_delivery_date', 'expected_delivery_date', 'delivery_due_date', 'date']);

        foreach ($purchaseOrders as $row) {
            $open = Dec::sub((string) $row->total_gross, (string) ($invoicedByOrder[$row->id] ?? 0));

            if (Dec::isPositive($open)) {
                $items[] = [
                    'currency' => (string) ($row->currency ?: $reporting), 'kind' => 'purchase_order', 'amount' => $open,
                    'date' => $this->date($row->promised_delivery_date ?? $row->expected_delivery_date ?? $row->delivery_due_date ?? $row->date, $today),
                ];
            }
        }

        return $items;
    }

    /**
     * @return list<array{currency: string, date: string, amount: string}>
     */
    private function hedges(): array
    {
        $contracts = FxHedgingDerivativeContract::query()
            ->whereIn('status', [ContractStatus::Active->value, ContractStatus::PartiallyAllocated->value])
            ->where('hedge_purpose', '<>', HedgePurpose::SpeculativeNonHedge->value)
            ->get();
        $positions = [];

        foreach ($contracts as $contract) {
            $remaining = Dec::sub((string) $contract->notional_amount, (string) $contract->settled_notional);

            if (! Dec::isPositive($remaining)) {
                continue;
            }

            $date = $contract->maturity_date->toDateString();
            $positions[] = ['currency' => $contract->buy_currency, 'date' => $date, 'amount' => $remaining];
            $positions[] = ['currency' => $contract->sell_currency, 'date' => $date, 'amount' => Dec::neg(Dec::mul($remaining, (string) $contract->forward_strike_rate))];
        }

        return $positions;
    }

    private function date(mixed $value, string $fallback): string
    {
        return $value === null ? $fallback : substr((string) $value, 0, 10);
    }
}
