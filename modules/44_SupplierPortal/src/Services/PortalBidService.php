<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Application\Procurement\Rfq\Commands\SubmitExternalSupplierBidCommand;
use App\Application\Procurement\Rfq\Handlers\SubmitExternalSupplierBidHandler;
use App\Domain\Procurement\Rfq\Models\RequestForQuotation;
use App\Domain\Procurement\Rfq\Models\RfqAttachment;
use App\Domain\Procurement\Rfq\Models\RfqSupplierInvitation;
use App\Domain\Procurement\Rfq\Models\SupplierBid;
use App\Domain\Procurement\Rfq\Models\SupplierBidLine;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Collection;
use Modules\Procurement\Models\Supplier;

/**
 * Quotes of the supplier on a request for quotation from the portal, through the bidding handler of the RFQ module
 * (draft, submission and revision until the deadline, scoring, quote attachment) plus the minimum order quantity per
 * line, and the tender documents the buyer shares with the invited suppliers.
 */
final readonly class PortalBidService
{
    public function __construct(private SubmitExternalSupplierBidHandler $handler) {}

    /**
     * @param  array{action?: ?string, supplier_quote_reference?: ?string, currency_code?: ?string, exchange_rate_to_rfq?: numeric-string|float|int|null, payment_terms_days?: ?int, incoterms?: ?string, shipping_cost?: numeric-string|float|int|null, customs_duty_percent?: numeric-string|float|int|null, insurance_cost?: numeric-string|float|int|null, other_landed_charges?: numeric-string|float|int|null, valid_until?: ?string, general_notes?: ?string, lines: list<array<string, mixed>>}  $data
     */
    public function submit(Supplier $supplier, string $rfqId, array $data, ?UploadedFile $attachment, string $ip, string $userAgent): SupplierBid
    {
        $invitation = $this->invitation($supplier, $rfqId);
        $rfq = RequestForQuotation::query()->whereKey($rfqId)->firstOrFail();

        $lines = array_map(static fn (array $line): array => [
            'rfq_line_id' => (string) $line['rfq_line_id'],
            'is_no_bid' => (bool) ($line['is_no_bid'] ?? false),
            'quoted_quantity' => $line['quoted_quantity'] ?? null,
            'unit_price' => $line['unit_price'] ?? null,
            'discount_percent' => $line['discount_percent'] ?? 0,
            'lead_time_days' => (int) ($line['lead_time_days'] ?? 0),
            'promised_delivery_date' => $line['promised_delivery_date'] ?? null,
            'supplier_notes' => $line['supplier_notes'] ?? null,
            'tax_rate' => $line['tax_rate'] ?? '22.00',
        ], $data['lines']);

        $bid = $this->handler->handle(new SubmitExternalSupplierBidCommand(
            invitationId: (string) $invitation->id,
            action: (string) ($data['action'] ?? 'submit'),
            supplierQuoteReference: $data['supplier_quote_reference'] ?? null,
            currencyCode: (string) ($data['currency_code'] ?? $rfq->currency),
            exchangeRateToRfq: isset($data['exchange_rate_to_rfq']) ? (string) $data['exchange_rate_to_rfq'] : null,
            paymentTermsDays: (int) ($data['payment_terms_days'] ?? 30),
            incoterms: $data['incoterms'] ?? null,
            shippingCost: $data['shipping_cost'] ?? 0,
            customsDutyPercent: $data['customs_duty_percent'] ?? 0,
            insuranceCost: $data['insurance_cost'] ?? 0,
            otherLandedCharges: $data['other_landed_charges'] ?? 0,
            validUntil: $data['valid_until'] ?? null,
            generalNotes: $data['general_notes'] ?? null,
            lines: $lines,
            quoteAttachment: $attachment,
            ipAddress: $ip,
            userAgent: $userAgent,
        ));

        foreach ($data['lines'] as $line) {
            if (($line['minimum_order_quantity'] ?? null) !== null) {
                SupplierBidLine::query()->where('supplier_quote_id', $bid->id)->where('rfq_line_id', $line['rfq_line_id'])->update(['minimum_order_quantity' => $line['minimum_order_quantity']]);
            }
        }

        return $bid->load('lines');
    }

    /**
     * Documents of the request the buyer made visible to suppliers.
     *
     * @return Collection<int, RfqAttachment>
     */
    public function attachments(Supplier $supplier, string $rfqId): Collection
    {
        $this->invitation($supplier, $rfqId);

        return RfqAttachment::query()->where('rfq_id', $rfqId)->where('is_visible_to_suppliers', true)->orderBy('created_at')->get();
    }

    public function attachment(Supplier $supplier, string $rfqId, string $attachmentId): RfqAttachment
    {
        $this->invitation($supplier, $rfqId);

        return RfqAttachment::query()->where('rfq_id', $rfqId)->where('is_visible_to_suppliers', true)->findOrFail($attachmentId);
    }

    private function invitation(Supplier $supplier, string $rfqId): RfqSupplierInvitation
    {
        return RfqSupplierInvitation::query()->where('rfq_id', $rfqId)->where('supplier_id', $supplier->id)->firstOrFail();
    }
}
