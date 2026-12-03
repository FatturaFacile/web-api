<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\Services;

use Modules\ScrapMetalTrading\Models\WeighbridgeTicket;

final class ReverseChargeInvoiceMapper
{
    /**
     * Map a completed WeighbridgeTicket to an Invoice/Self-Invoice payload
     * compliant with Art. 74 c. 7-8 DPR 633/72 (Natura IVA N6.1).
     *
     * @return array<string, mixed>
     */
    public function mapToInvoicePayload(WeighbridgeTicket $ticket): array
    {
        $ticket->loadMissing('items');

        $isSelfInvoice = $ticket->direction === 'INBOUND';
        $documentType = $isSelfInvoice ? 'TD16_SELF_INVOICE' : 'TD01_INVOICE';

        $items = $ticket->items->map(static function ($item): array {
            return [
                'description' => sprintf(
                    '%s (%s) - CER %s - Net %.3f kg (Sterro %.1f%%, Yield %.1f%%)',
                    $item->metal_code,
                    $item->grade_code,
                    $item->cer_code ?? 'N/A',
                    $item->payable_kg,
                    $item->impurity_deduction_pct,
                    $item->yield_pct,
                ),
                'quantity' => $item->payable_kg,
                'unit' => 'KG',
                'unit_price' => $item->unit_price_per_kg,
                'vat_rate' => 0.0,
                'vat_nature' => 'N6.1',
                'reverse_charge' => true,
                'line_total' => $item->line_total,
            ];
        })->values()->all();

        return [
            'tenant_id' => $ticket->tenant_id,
            'source_ticket_id' => $ticket->id,
            'ticket_number' => $ticket->ticket_number,
            'document_type' => $documentType,
            'vat_regime' => 'REVERSE_CHARGE_ART_74_C7_8',
            'vat_nature' => 'N6.1',
            'statutory_note' => 'Inversione contabile ai sensi dell\'art. 74, commi 7 e 8, DPR 633/1972 (Natura N6.1)',
            'currency' => $ticket->currency,
            'supplier_id' => $ticket->supplier_id,
            'supplier_name' => $ticket->supplier_name,
            'total_net' => $ticket->total_amount,
            'total_vat' => 0.0,
            'total_gross' => $ticket->total_amount,
            'items' => $items,
        ];
    }
}
