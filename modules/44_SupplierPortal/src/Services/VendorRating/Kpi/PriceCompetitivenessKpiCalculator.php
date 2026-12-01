<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating\Kpi;

use Illuminate\Support\Facades\DB;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;

/**
 * Price competitiveness, the average of the sub-scores that have data:
 * - quoted price against the benchmark: the value of the purchase order lines at the supplier price list (the benchmark of
 *   the tenant) over the value at the ordered price, capped at 100 (the procurement price metric);
 * - invoiced price against the purchase order: 100 less the overspend in percent, where the overspend is the value of the
 *   invoiced quantities above the ordered unit price over the value at the ordered price, from the current invoice
 *   matching runs of the window (floor 0).
 * The benchmark itself is never part of the sample: it stays internal to the buyer.
 */
final class PriceCompetitivenessKpiCalculator implements KpiCalculator
{
    public function kpi(): VendorRatingKpi
    {
        return VendorRatingKpi::Price;
    }

    public function calculate(KpiContext $context): KpiResult
    {
        $quoted = $context->performance['price_competitiveness_score'];
        $invoiced = $this->invoicedAgainstOrder($context);

        $scores = array_values(array_filter([$quoted, $invoiced['score']], static fn (?string $score): bool => $score !== null));
        $value = $scores === [] ? null : Decimal::div(array_reduce($scores, static fn (string $sum, string $score): string => Decimal::add($sum, $score, 2), '0'), (string) count($scores), 2);

        return new KpiResult(VendorRatingKpi::Price, $value, [
            'priced_order_lines' => $context->performance['order_lines'],
            'quoted_price_score' => $quoted,
            'invoice_lines' => $invoiced['lines'],
            'invoiced_price_score' => $invoiced['score'],
        ]);
    }

    /**
     * @return array{score: ?string, lines: int}
     */
    private function invoicedAgainstOrder(KpiContext $context): array
    {
        $row = DB::table('invoice_match_lines as l')
            ->join('invoice_matching_runs as r', 'r.id', '=', 'l.run_id')
            ->where('r.tenant_id', $context->tenantId)
            ->where('l.tenant_id', $context->tenantId)
            ->where('r.supplier_id', $context->supplierId())
            ->where('r.is_current', true)
            ->whereNull('r.deleted_at')
            ->whereNull('l.deleted_at')
            ->whereDate('r.created_at', '>=', $context->from)
            ->whereDate('r.created_at', '<=', $context->to)
            ->where('l.ordered_unit_price', '>', 0)
            ->where('l.invoiced_unit_price', '>', 0)
            ->where('l.invoiced_quantity', '>', 0)
            ->selectRaw('COUNT(*) as lines_count, SUM(l.ordered_unit_price * l.invoiced_quantity) as ordered_value, SUM(CASE WHEN l.invoiced_unit_price > l.ordered_unit_price THEN (l.invoiced_unit_price - l.ordered_unit_price) * l.invoiced_quantity ELSE 0 END) as overspend')
            ->first();

        $lines = (int) ($row->lines_count ?? 0);
        $ordered = Decimal::of($row->ordered_value ?? null);

        if ($lines === 0 || ! Decimal::isPositive($ordered)) {
            return ['score' => null, 'lines' => $lines];
        }

        $overspendPercent = Decimal::percentOf(Decimal::of($row->overspend ?? null), $ordered, 2);

        return ['score' => Decimal::max('0', Decimal::sub('100', $overspendPercent, 2), 2), 'lines' => $lines];
    }
}
