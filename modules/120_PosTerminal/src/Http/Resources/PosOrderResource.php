<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalRetail\Models\CommercialDocument;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;
use Modules\PosTerminal\Models\PosOrderLine;
use Modules\PosTerminal\Models\PosPaymentLine;

/**
 * @mixin PosOrder
 */
final class PosOrderResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $invoice = $this->linked_invoice_id === null ? null : $this->invoice;
        $document = $this->commercial_document_id === null ? null : CommercialDocument::query()->find($this->commercial_document_id);

        return [
            'id' => (string) $this->id,
            'order_number' => $this->order_number,
            'client_offline_uuid' => $this->client_offline_uuid,
            'pos_session_id' => (string) $this->pos_session_id,
            'customer_id' => $this->customer_id,
            'price_list_id' => $this->price_list_id,
            'subtotal_net' => PosMoney::norm((string) $this->getRawOriginal('subtotal_net')),
            'total_vat' => PosMoney::norm((string) $this->getRawOriginal('total_vat')),
            'total_gross' => PosMoney::norm((string) $this->getRawOriginal('total_gross')),
            'cash_rounding_adjustment' => PosMoney::norm((string) $this->getRawOriginal('cash_rounding_adjustment')),
            'payable_total' => $this->payableTotal(),
            'change_given' => PosMoney::norm((string) $this->getRawOriginal('change_given')),
            'status' => $this->status->value,
            'document_type' => $this->document_type->value,
            'linked_invoice_id' => $this->linked_invoice_id,
            'issued_at' => $this->issued_at?->toIso8601String(),
            'note' => $this->note,
            'table_label' => $this->table_label,
            'sync_conflict' => (bool) $this->sync_conflict,
            'conflict_details' => $this->conflict_details,
            'lines' => $this->whenLoaded('lines', fn () => $this->lines->map(static fn (PosOrderLine $line): array => [
                'id' => (string) $line->id,
                'product_id' => $line->product_id,
                'variant_id' => $line->variant_id,
                'lot_or_serial_id' => $line->lot_or_serial_id,
                'description' => $line->description,
                'barcode_scanned' => $line->barcode_scanned,
                'quantity' => PosMoney::norm((string) $line->getRawOriginal('quantity'), 4),
                'unit_price_net' => PosMoney::norm((string) $line->getRawOriginal('unit_price_net'), 4),
                'discount_percent' => PosMoney::norm((string) $line->getRawOriginal('discount_percent')),
                'vat_rate_id' => $line->vat_rate_id,
                'vat_rate' => PosMoney::norm((string) $line->getRawOriginal('vat_rate')),
                'vat_amount' => PosMoney::norm((string) $line->getRawOriginal('vat_amount')),
                'line_total_gross' => PosMoney::norm((string) $line->getRawOriginal('line_total_gross')),
            ])->values()->all()),
            'payments' => $this->whenLoaded('payments', fn () => $this->payments->map(static fn (PosPaymentLine $payment): array => [
                'id' => (string) $payment->id,
                'tender_type' => $payment->tender_type->value,
                'amount' => PosMoney::norm((string) $payment->getRawOriginal('amount')),
                'cash_tendered' => $payment->cash_tendered === null ? null : PosMoney::norm((string) $payment->getRawOriginal('cash_tendered')),
                'change_given' => $payment->change_given === null ? null : PosMoney::norm((string) $payment->getRawOriginal('change_given')),
                'terminal_transaction_ref' => $payment->terminal_transaction_ref,
                'gift_card_code' => $payment->gift_card_code,
                'loyalty_points_redeemed' => $payment->loyalty_points_redeemed === null ? null : PosMoney::norm((string) $payment->getRawOriginal('loyalty_points_redeemed')),
            ])->values()->all()),
            'invoice' => $invoice === null ? null : [
                'id' => (string) $invoice->id,
                'invoice_number' => $invoice->invoice_number,
                'qr_bill_url' => $this->document_type->value === 'swiss_qr_bill' ? '/api/v1/sales/invoices/'.$invoice->id.'/qr-bill' : null,
            ],
            'commercial_document' => $document === null ? null : ['id' => (string) $document->id, 'document_number' => $document->document_number],
        ];
    }
}
