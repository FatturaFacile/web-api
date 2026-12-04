<?php

declare(strict_types=1);

namespace App\Application\Procurement\Rfq\Services;

use App\Domain\Procurement\Rfq\Models\SupplierBid;
use App\Domain\Procurement\Rfq\Models\SupplierBidLine;
use App\Domain\Procurement\Rfq\ValueObjects\BidHeaderInput;
use App\Domain\Procurement\Rfq\ValueObjects\BidLineInput;

/**
 * Maps a persisted SupplierBid (with its lines loaded) into the scoring input, applying the configured
 * cost of capital and reference payment term used to price payment terms in the total cost of ownership.
 */
final class BidScoringInputFactory
{
    public function fromBid(SupplierBid $bid, float $supplierRatingScore): BidHeaderInput
    {
        $lineInputs = [];
        foreach ($bid->lines as $line) {
            /** @var SupplierBidLine $line */
            $lineInputs[] = new BidLineInput(
                bidLineId: (string) $line->id,
                rfqLineId: (string) $line->rfq_line_id,
                isNoBid: (bool) $line->is_no_bid,
                quotedQuantity: (string) $line->quantity,
                unitPrice: (string) $line->unit_price,
                discountPercent: (string) ($line->discount_percent ?? '0.00'),
                leadTimeDays: max(0, (int) ($line->lead_time_days ?? $bid->lead_time_days ?? 0)),
            );
        }

        return new BidHeaderInput(
            bidId: (string) $bid->id,
            supplierId: (string) $bid->supplier_id,
            currencyCode: (string) $bid->currency,
            exchangeRateToRfq: (string) ($bid->exchange_rate_to_rfq > 0 ? $bid->exchange_rate_to_rfq : '1.000000'),
            shippingCost: (string) ($bid->shipping_cost ?? '0.0000'),
            supplierRatingScore: $supplierRatingScore,
            lines: $lineInputs,
            customsDutyPercent: (string) ($bid->customs_duty_percent ?? '0'),
            insuranceCost: (string) ($bid->insurance_cost ?? '0'),
            otherLandedCharges: (string) ($bid->other_landed_charges ?? '0'),
            paymentTermsDays: max(0, (int) $bid->payment_terms_days),
            costOfCapitalAnnualPercent: (string) config('procurement_rfq.cost_of_capital_annual_percent', 0),
            referencePaymentTermsDays: (int) config('procurement_rfq.reference_payment_terms_days', 0),
        );
    }
}
