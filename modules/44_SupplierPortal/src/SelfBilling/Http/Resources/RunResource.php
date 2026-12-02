<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRunLine;

/**
 * A billing run with its totals by VAT rate, its artefacts and, when loaded, its lines.
 *
 * @mixin SelfBillingRun
 */
final class RunResource extends JsonResource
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
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn () => $this->supplier?->company_name),
            'status' => $this->status,
            'trigger' => $this->trigger,
            'fiscal_regime' => $this->fiscal_regime,
            'document_type' => $this->document_type,
            'source_type' => $this->source_type,
            'period_from' => $this->period_from->toDateString(),
            'period_to' => $this->period_to->toDateString(),
            'currency' => $this->currency,
            'document_language' => $this->document_language,
            'document_number' => $this->document_number,
            'document_date' => $this->document_date?->toDateString(),
            'line_count' => $this->line_count,
            'total_net' => $this->total_net,
            'total_tax' => $this->total_tax,
            'total_gross' => $this->total_gross,
            'vat_breakdown' => $this->vat_breakdown ?? [],
            'payment_reference' => $this->payment_reference,
            'payment_due_date' => $this->payment_due_date?->toDateString(),
            'artifacts' => [
                'has_xml' => $this->xml_path !== null,
                'has_pdf' => $this->pdf_path !== null,
                'xml_sha256' => $this->xml_sha256,
                'pdf_sha256' => $this->pdf_sha256,
                'generation_count' => $this->generation_count,
            ],
            'sdi' => $this->fiscal_regime === 'IT' ? [
                'file_name' => $this->sdi_file_name,
                'identifier' => $this->sdi_identifier,
                'status' => $this->sdi_status,
                'sent_at' => $this->sdi_sent_at?->toIso8601String(),
                'outcome_at' => $this->sdi_outcome_at?->toIso8601String(),
                'error' => $this->sdi_error,
            ] : null,
            'created_by' => $this->created_by,
            'generated_at' => $this->generated_at?->toIso8601String(),
            'generated_by' => $this->generated_by,
            'issued_at' => $this->issued_at?->toIso8601String(),
            'issued_by' => $this->issued_by,
            'cancelled_at' => $this->cancelled_at?->toIso8601String(),
            'cancelled_by' => $this->cancelled_by,
            'cancel_reason' => $this->cancel_reason,
            'created_at' => $this->created_at?->toIso8601String(),
            'lines' => $this->whenLoaded('lines', fn () => $this->lines->map(static fn (SelfBillingRunLine $line): array => [
                'line_number' => $line->line_number,
                'source_kind' => $line->source_kind,
                'source_id' => $line->source_id,
                'source_reference' => $line->source_reference,
                'description' => $line->description,
                'quantity' => $line->quantity,
                'uom' => $line->uom,
                'unit_price' => $line->unit_price,
                'net_amount' => $line->net_amount,
                'vat_rate' => $line->vat_rate,
                'vat_nature' => $line->vat_nature,
                'performance_date' => $line->performance_date?->toDateString(),
            ])->values()->all()),
        ];
    }
}
