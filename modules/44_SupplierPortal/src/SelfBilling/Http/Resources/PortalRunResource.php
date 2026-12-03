<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRunLine;

/**
 * An issued document as its supplier sees it on the portal: number, date, period, totals by VAT rate and the files it
 * can download. Never the internal users, the SDI errors or the cancellation notes of the company.
 *
 * @mixin SelfBillingRun
 */
final class PortalRunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'agreement_id' => $this->agreement_id,
            'agreement_number' => $this->whenLoaded('agreement', fn () => $this->agreement?->agreement_number),
            'fiscal_regime' => $this->fiscal_regime,
            'document_type' => $this->document_type,
            'document_number' => $this->document_number,
            'document_date' => $this->document_date?->toDateString(),
            'period_from' => $this->period_from->toDateString(),
            'period_to' => $this->period_to->toDateString(),
            'currency' => $this->currency,
            'document_language' => $this->document_language,
            'total_net' => $this->total_net,
            'total_tax' => $this->total_tax,
            'total_gross' => $this->total_gross,
            'vat_breakdown' => $this->vat_breakdown ?? [],
            'payment_reference' => $this->payment_reference,
            'payment_due_date' => $this->payment_due_date?->toDateString(),
            'issued_at' => $this->issued_at?->toIso8601String(),
            'sdi_status' => $this->fiscal_regime === 'IT' ? $this->sdi_status : null,
            'downloads' => ['xml' => $this->xml_path !== null, 'pdf' => $this->pdf_path !== null],
            'lines' => $this->whenLoaded('lines', fn () => $this->lines->map(static fn (SelfBillingRunLine $line): array => [
                'line_number' => $line->line_number,
                'source_reference' => $line->source_reference,
                'description' => $line->description,
                'quantity' => $line->quantity,
                'uom' => $line->uom,
                'unit_price' => $line->unit_price,
                'net_amount' => $line->net_amount,
                'vat_rate' => $line->vat_rate,
                'performance_date' => $line->performance_date?->toDateString(),
            ])->values()->all()),
        ];
    }
}
