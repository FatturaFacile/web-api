<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;

/**
 * @mixin ClinicInsuranceClaim
 */
final class ClaimResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'surgical_procedure_id' => $this->surgical_procedure_id,
            'clinic_payer_convention_id' => $this->clinic_payer_convention_id,
            'sequence' => (int) $this->sequence,
            'payer_type' => $this->payer_type->value,
            'payer_name' => $this->payer_name,
            'gross_amount' => (float) $this->gross_amount,
            'covered_amount' => (float) $this->covered_amount,
            'deductible_amount' => (float) $this->deductible_amount,
            'copay_amount' => (float) $this->copay_amount,
            'excess_amount' => (float) $this->excess_amount,
            'patient_amount' => (float) $this->patient_amount,
            'coverage_rules' => $this->coverage_rules,
            'currency' => $this->currency,
            'status' => $this->status->value,
            'flow_type' => $this->flow_type?->value,
            'xml_checksum' => $this->xml_checksum,
            'protocol' => $this->protocol,
            'invoice_id' => $this->invoice_id,
            'has_payload' => $this->xml_payload !== null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
