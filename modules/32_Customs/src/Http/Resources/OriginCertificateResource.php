<?php

declare(strict_types=1);

namespace Modules\Customs\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Customs\Models\CustomsOriginCertificate;
use Modules\Customs\Models\CustomsOriginCertificateLine;

/**
 * A preferential origin certificate with its goods lines.
 *
 * @mixin CustomsOriginCertificate
 */
final class OriginCertificateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'certificate_type' => $this->certificate_type,
            'certificate_number' => $this->certificate_number,
            'status' => $this->status,
            'is_expired' => $this->isExpired(),
            'invoice_id' => $this->invoice_id,
            'declaration_id' => $this->declaration_id,
            'free_trade_agreement_id' => $this->free_trade_agreement_id,
            'agreement_code' => $this->agreement_code,
            'exporter_name' => $this->exporter_name,
            'exporter_address' => $this->exporter_address,
            'exporter_country' => $this->exporter_country,
            'exporter_identifier' => $this->exporter_identifier,
            'consignee_name' => $this->consignee_name,
            'consignee_address' => $this->consignee_address,
            'consignee_country' => $this->consignee_country,
            'origin_country' => $this->origin_country,
            'destination_country' => $this->destination_country,
            'transport_details' => $this->transport_details,
            'remarks' => $this->remarks,
            'invoice_number' => $this->invoice_number,
            'invoice_date' => $this->invoice_date?->toDateString(),
            'currency' => $this->currency,
            'issuing_authority' => $this->issuing_authority,
            'issuing_place' => $this->issuing_place,
            'issued_on' => $this->issued_on->toDateString(),
            'valid_from' => $this->valid_from->toDateString(),
            'valid_until' => $this->valid_until->toDateString(),
            'evaluation' => $this->evaluation,
            'cancelled_at' => $this->cancelled_at?->toIso8601String(),
            'cancellation_reason' => $this->cancellation_reason,
            'replaces_id' => $this->replaces_id,
            'replaced_by_id' => $this->replaced_by_id,
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (CustomsOriginCertificateLine $line): array => [
                'id' => $line->id,
                'line_number' => $line->line_number,
                'invoice_item_id' => $line->invoice_item_id,
                'description' => $line->description,
                'hs_code' => $line->hs_code,
                'origin_criterion' => $line->origin_criterion,
                'origin_criterion_detail' => $line->origin_criterion_detail,
                'country_of_origin' => $line->country_of_origin,
                'quantity' => $line->quantity,
                'unit' => $line->unit,
                'gross_weight_kg' => $line->gross_weight_kg,
                'value' => $line->value,
            ])->all()),
            'lines_count' => $this->whenCounted('lines'),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
