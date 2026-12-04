<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Net currency exposure and hedge ratio per currency and monthly maturity bucket.
 *
 * Net exposure = bank balances + open receivables + confirmed sales orders - open payables - confirmed purchase orders. A hedging position is
 * signed (positive: long the currency, as a forward that buys it; negative: short). The hedge ratio is the part of the net exposure offset by a
 * position of the opposite sign; a position in the same direction as the exposure increases the uncovered amount. Items dated before the
 * as-of month fall in the first bucket, those beyond the horizon in the last.
 */
final class ExposureMatrixBuilder
{
    public const array KINDS = ['bank', 'receivable', 'sales_order', 'payable', 'purchase_order'];

    public const string NO_EXPOSURE = 'no_exposure';

    public const string UNDER_HEDGED = 'under_hedged';

    public const string WITHIN_POLICY = 'within_policy';

    public const string OVER_HEDGED = 'over_hedged';

    public const string REPORTING = 'reporting_currency';

    /**
     * @param  list<array{currency: string, date: string, kind: string, amount: string}>  $items  positive amounts, the kind gives the sign
     * @param  list<array{currency: string, date: string, amount: string}>  $hedges  signed positions
     * @param  list<string>  $currencies  currencies shown even without a movement
     * @return array{months: list<string>, currencies: array<string, array{is_reporting: bool, rows: list<array<string, mixed>>, totals: array<string, mixed>}>}
     */
    public function build(array $items, array $hedges, CarbonImmutable $asOf, int $horizonMonths, string $reportingCurrency, array $currencies = [], ?string $minRatio = null, ?string $maxRatio = null): array
    {
        $minRatio ??= (string) config('fx_hedging.hedge_policy.min_ratio', '60');
        $maxRatio ??= (string) config('fx_hedging.hedge_policy.max_ratio', '100');
        $base = $asOf->startOfMonth();
        $months = [];

        for ($i = 0; $i <= $horizonMonths; $i++) {
            $months[] = $base->addMonths($i)->format('Y-m');
        }

        $cells = [];

        foreach ($currencies as $currency) {
            $cells[strtoupper($currency)] ??= [];
        }

        foreach ($items as $item) {
            $ccy = strtoupper($item['currency']);
            $month = $this->bucket($item['date'], $base, $horizonMonths);
            $cells[$ccy][$month]['items'][$item['kind']] = Dec::add($cells[$ccy][$month]['items'][$item['kind']] ?? '0', $item['amount']);
        }

        foreach ($hedges as $hedge) {
            $ccy = strtoupper($hedge['currency']);
            $month = $this->bucket($hedge['date'], $base, $horizonMonths);
            $cells[$ccy][$month]['hedge'] = Dec::add($cells[$ccy][$month]['hedge'] ?? '0', $hedge['amount']);
        }

        ksort($cells);
        $result = [];

        foreach ($cells as $ccy => $byMonth) {
            $isReporting = $ccy === strtoupper($reportingCurrency);
            $rows = [];
            $totals = $this->emptyRow('total');

            foreach ($months as $index => $month) {
                $cell = $byMonth[$index] ?? [];
                $row = $this->row($month, $cell['items'] ?? [], $cell['hedge'] ?? '0', $isReporting, $minRatio, $maxRatio);
                $rows[] = $row;

                foreach (['bank_balance', 'receivables', 'sales_orders', 'payables', 'purchase_orders', 'net_exposure', 'forward_coverage', 'uncovered_exposure'] as $field) {
                    $totals[$field] = Dec::add($totals[$field], $row[$field]);
                }
            }

            $totals = $this->finish($totals, $isReporting, $minRatio, $maxRatio);
            $result[$ccy] = ['is_reporting' => $isReporting, 'rows' => $rows, 'totals' => $totals];
        }

        return ['months' => $months, 'currencies' => $result];
    }

    private function bucket(string $date, CarbonImmutable $base, int $horizon): int
    {
        $d = CarbonImmutable::parse($date)->startOfMonth();
        $diff = ($d->year - $base->year) * 12 + ($d->month - $base->month);

        return max(0, min($horizon, $diff));
    }

    /**
     * @param  array<string, string>  $items
     * @return array<string, mixed>
     */
    private function row(string $month, array $items, string $hedge, bool $isReporting, string $min, string $max): array
    {
        $row = $this->emptyRow($month);
        $row['bank_balance'] = Dec::money($items['bank'] ?? '0');
        $row['receivables'] = Dec::money($items['receivable'] ?? '0');
        $row['sales_orders'] = Dec::money($items['sales_order'] ?? '0');
        $row['payables'] = Dec::money($items['payable'] ?? '0');
        $row['purchase_orders'] = Dec::money($items['purchase_order'] ?? '0');
        $row['net_exposure'] = Dec::money(Dec::sub(Dec::add(Dec::add($row['bank_balance'], $row['receivables']), $row['sales_orders']), Dec::add($row['payables'], $row['purchase_orders'])));
        $row['forward_coverage'] = Dec::money($hedge);
        $row['uncovered_exposure'] = Dec::money(Dec::add($row['net_exposure'], $row['forward_coverage']));

        return $this->finish($row, $isReporting, $min, $max);
    }

    /**
     * @param  array<string, mixed>  $row
     * @return array<string, mixed>
     */
    private function finish(array $row, bool $isReporting, string $min, string $max): array
    {
        $net = (string) $row['net_exposure'];
        $hedge = (string) $row['forward_coverage'];
        $opposite = (Dec::isNegative($net) && Dec::isPositive($hedge)) || (Dec::isPositive($net) && Dec::isNegative($hedge));

        if ($isReporting) {
            $row['hedge_ratio'] = null;
            $row['status'] = self::REPORTING;

            return $row;
        }

        if (Dec::isZero($net)) {
            $row['hedge_ratio'] = null;
            $row['status'] = Dec::isZero($hedge) ? self::NO_EXPOSURE : self::OVER_HEDGED;

            return $row;
        }

        $ratio = $opposite ? Dec::round(Dec::mul(Dec::div(Dec::abs($hedge), Dec::abs($net)), '100'), 2) : '0.00';
        $row['hedge_ratio'] = $ratio;
        $row['status'] = Dec::cmp($ratio, $min) < 0 ? self::UNDER_HEDGED : (Dec::cmp($ratio, $max) > 0 ? self::OVER_HEDGED : self::WITHIN_POLICY);

        return $row;
    }

    /**
     * @return array<string, mixed>
     */
    private function emptyRow(string $month): array
    {
        return [
            'month' => $month, 'bank_balance' => '0.00', 'receivables' => '0.00', 'sales_orders' => '0.00', 'payables' => '0.00', 'purchase_orders' => '0.00',
            'net_exposure' => '0.00', 'forward_coverage' => '0.00', 'uncovered_exposure' => '0.00', 'hedge_ratio' => null, 'status' => self::NO_EXPOSURE,
        ];
    }
}
