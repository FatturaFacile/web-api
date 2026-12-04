<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Resources\PublicApi;

use Illuminate\Http\Request;
use Modules\Invoicing\Models\InvoiceInstallment;
use Modules\Invoicing\Models\SalesInvoiceItem;

/**
 * One sales document with its lines, payment schedule and SDI transmission (the "sdi" relation, set by the controller).
 */
final class PublicInvoiceDetailResource extends PublicInvoiceResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $sdi = $this->resource->getRelation('sdi');

        return [
            ...parent::toArray($request),
            'document_type' => $this->document_type,
            'split_payment' => (bool) $this->split_payment,
            'reverse_charge' => (bool) $this->reverse_charge,
            'notes' => $this->notes,
            'lines' => $this->items->map(fn (SalesInvoiceItem $item): array => [
                'description' => $item->description,
                'quantity' => (string) $item->quantity,
                'unit_price' => (string) $item->unit_price,
                'tax_rate' => (string) $item->tax_rate,
                'discount_percentage' => (string) $item->discount_percentage,
                'line_total' => (string) $item->line_total,
            ])->all(),
            'installments' => $this->installments->map(fn (InvoiceInstallment $installment): array => [
                'sequence' => $installment->sequence,
                'due_date' => $installment->due_date?->toDateString(),
                'amount' => (string) $installment->amount,
            ])->all(),
            'sdi' => $sdi === null ? null : [
                'status' => $sdi->status,
                'identifier' => $sdi->sdi_identifier,
                'file_name' => $sdi->file_name,
                'transmitted_at' => $sdi->transmitted_at?->toIso8601String(),
            ],
        ];
    }
}
