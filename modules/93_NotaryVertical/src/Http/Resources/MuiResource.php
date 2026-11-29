<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\MuiSubmission;

/**
 * @mixin MuiSubmission
 */
final class MuiResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'status' => $this->status->value,
            'jurisdiction' => $this->jurisdiction,
            'currency' => $this->currency,
            'taxes' => [
                'taxable_base' => $this->taxable_base,
                'registration_tax' => $this->registration_tax,
                'mortgage_tax' => $this->mortgage_tax,
                'cadastral_tax' => $this->cadastral_tax,
                'stamp_duty' => $this->stamp_duty,
                'mortgage_fee' => $this->mortgage_fee,
                'substitute_tax' => $this->substitute_tax,
                'first_home_credit' => $this->first_home_credit,
                'land_registry_fee' => $this->land_registry_fee,
                'transfer_duty' => $this->transfer_duty,
                'stamp_emolument' => $this->stamp_emolument,
                'real_estate_gain_tax' => $this->real_estate_gain_tax,
                'total' => $this->total_taxes,
            ],
            'has_xml' => $this->xml_payload !== null,
            'generated_at' => $this->generated_at?->toIso8601String(),
            'transmitted_at' => $this->transmitted_at?->toIso8601String(),
            'registration_number' => $this->registration_number,
            'registration_date' => $this->registration_date?->toDateString(),
            'transcription_note_number' => $this->transcription_note_number,
            'transcription_date' => $this->transcription_date?->toDateString(),
            'conservatoria' => $this->conservatoria,
            'transcription_clean' => $this->transcription_clean,
            'cadastral_transfer_reference' => $this->cadastral_transfer_reference,
            'rejection_reason' => $this->rejection_reason,
        ];
    }
}
