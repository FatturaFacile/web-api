<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Support\Carbon;
use Modules\Procurement\Models\InvoiceMatchLine;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierNcrPenaltyService;
use Modules\SupplierMaster\Models\RatingSettings;

/**
 * Objective vendor rating on a 0-100 scale from four weighted components:
 *
 * - OTIF (on-time, in-full): share of the order lines received in the period that arrived within the promised date plus
 *   the tolerance days and, summed over the receipts, for at least the ordered quantity minus the tolerance percent;
 * - quality: good quantity (accepted / released, net of returns) over the received quantity, so inspection rejections,
 *   non-conformities and vendor returns all lower it;
 * - price: 100 minus five points for every percent the invoiced unit price exceeds the ordered (contracted) price,
 *   from the invoice matching lines of the period;
 * - compliance: valid required certificates blended with the score of the latest approved ESG onboarding.
 *
 * A component without data is left out and the remaining weights are renormalised, so a new supplier is not penalised;
 * with no component at all the supplier has no rating yet.
 */
final readonly class VendorRatingCalculator
{
    /** Points lost per percent of invoiced price above the order price. */
    private const int PricePenaltyPerPercent = 5;

    public function __construct(
        private CertificationService $certifications,
        private OnboardingService $onboardings,
        private SupplierNcrPenaltyService $ncr,
    ) {}

    /**
     * @return array{components: array{otif: ?float, quality: ?float, price: ?float, compliance: ?float}, weights: array<string, int>, score: ?float, sample: array<string, int>}
     */
    public function calculate(Supplier $supplier, RatingSettings $settings, ?Carbon $asOf = null): array
    {
        $to = ($asOf ?? now())->copy()->endOfDay();
        $from = $to->copy()->subMonths(max(1, $settings->evaluation_months))->startOfDay();

        [$otif, $quality, $receiptLines] = $this->deliveryComponents($supplier, $settings, $from, $to);
        // Supplier-defect NCRs (Mod 066 / 047) take weighted points off the quality component; the points per severity are configurable.
        $ncr = $this->ncr->penalty((string) $supplier->tenant_id, (string) $supplier->id, $from->toDateString(), $to->toDateString());

        if ($ncr['count'] > 0) {
            $quality = round(max(0.0, ($quality ?? 100.0) - $ncr['penalty']), 2);
        }

        [$price, $matchLines] = $this->priceComponent($supplier, $from, $to);
        $compliance = $this->complianceComponent($supplier, $asOf);

        $components = ['otif' => $otif, 'quality' => $quality, 'price' => $price, 'compliance' => $compliance];
        $weights = ['otif' => $settings->weight_otif, 'quality' => $settings->weight_quality, 'price' => $settings->weight_price, 'compliance' => $settings->weight_compliance];

        $weightSum = 0;
        $weighted = 0.0;

        foreach ($components as $key => $value) {
            if ($value !== null && $weights[$key] > 0) {
                $weightSum += $weights[$key];
                $weighted += $value * $weights[$key];
            }
        }

        return [
            'components' => $components,
            'weights' => $weights,
            'score' => $weightSum === 0 ? null : round($weighted / $weightSum, 2),
            'sample' => ['receipt_lines' => $receiptLines, 'invoice_match_lines' => $matchLines, 'ncr_count' => $ncr['count']],
        ];
    }

    /**
     * @return array{0: ?float, 1: ?float, 2: int} OTIF, quality and the number of receipt lines read
     */
    private function deliveryComponents(Supplier $supplier, RatingSettings $settings, Carbon $from, Carbon $to): array
    {
        $lines = PurchaseReceiptLine::query()
            ->with(['orderLine.purchaseOrder', 'receipt'])
            ->whereHas('receipt', static fn ($receipt) => $receipt
                ->whereDate('received_date', '>=', $from->toDateString())
                ->whereDate('received_date', '<=', $to->toDateString())
                ->whereHas('purchaseOrder', static fn ($order) => $order->where('supplier_id', $supplier->id)))
            ->get();

        if ($lines->isEmpty()) {
            return [null, null, 0];
        }

        $received = 0.0;
        $good = 0.0;

        /** @var array<string, array{ordered: float, received: float, last: string, deadline: ?string}> $perOrderLine */
        $perOrderLine = [];

        foreach ($lines as $line) {
            $orderLine = $line->orderLine;
            $date = $line->receipt->received_date->toDateString();
            $expected = $orderLine->promised_delivery_date ?? $orderLine->expected_delivery_date ?? $orderLine->purchaseOrder->expected_delivery_date;
            $key = (string) $line->purchase_order_line_id;

            $perOrderLine[$key] ??= ['ordered' => (float) $orderLine->quantity_ordered, 'received' => 0.0, 'last' => $date, 'deadline' => $expected?->copy()->addDays($settings->otif_tolerance_days)->toDateString()];
            $perOrderLine[$key]['received'] += (float) $line->quantity_received;
            $perOrderLine[$key]['last'] = max($perOrderLine[$key]['last'], $date);

            $kept = $line->inspection_status === 'not_required' ? (float) $line->quantity_accepted : (float) $line->quantity_released;
            $received += (float) $line->quantity_received;
            $good += max(0.0, $kept - (float) $line->quantity_returned);
        }

        $tolerance = (float) $settings->otif_tolerance_percent / 100;
        $otifCount = 0;

        foreach ($perOrderLine as $entry) {
            $onTime = $entry['deadline'] === null || $entry['last'] <= $entry['deadline'];
            $inFull = $entry['received'] + 0.00005 >= $entry['ordered'] * (1 - $tolerance);

            if ($onTime && $inFull) {
                $otifCount++;
            }
        }

        $otif = round($otifCount / count($perOrderLine) * 100, 2);
        $quality = $received > 0 ? round(min(100.0, $good / $received * 100), 2) : null;

        return [$otif, $quality, $lines->count()];
    }

    /**
     * @return array{0: ?float, 1: int}
     */
    private function priceComponent(Supplier $supplier, Carbon $from, Carbon $to): array
    {
        $variances = InvoiceMatchLine::query()
            ->whereHas('run', static fn ($run) => $run
                ->where('supplier_id', $supplier->id)
                ->where('is_current', true)
                ->whereBetween('evaluated_at', [$from, $to]))
            ->where('ordered_unit_price', '>', 0)
            ->pluck('price_variance_percent');

        if ($variances->isEmpty()) {
            return [null, 0];
        }

        $overrun = $variances->map(static fn ($value): float => max(0.0, (float) $value))->avg();

        return [round(max(0.0, 100 - (float) $overrun * self::PricePenaltyPerPercent), 2), $variances->count()];
    }

    private function complianceComponent(Supplier $supplier, ?Carbon $asOf): ?float
    {
        $certificates = $this->certifications->validityScore($supplier, $asOf?->toDateString());
        $esg = $this->onboardings->latestApprovedScore($supplier);
        $available = array_values(array_filter([$certificates, $esg], static fn (?float $value): bool => $value !== null));

        return $available === [] ? null : round(array_sum($available) / count($available), 2);
    }
}
