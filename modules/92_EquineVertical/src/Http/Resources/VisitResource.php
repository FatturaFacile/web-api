<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\ClinicalVisit;

/**
 * @mixin ClinicalVisit
 */
final class VisitResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'visit_type' => $this->visit_type->value,
            'visited_at' => $this->visited_at->toIso8601String(),
            'veterinarian_name' => $this->veterinarian_name,
            'clinical_notes' => $this->clinical_notes,
            'lameness' => $this->lameness,
            'hospitalization_status' => $this->hospitalization_status->value,
            'admitted_at' => $this->admitted_at?->toIso8601String(),
            'discharged_at' => $this->discharged_at?->toIso8601String(),
            'discharge_summary' => $this->discharge_summary,
            'fee_net' => (string) $this->fee_net,
            'vat_rate' => (string) $this->vat_rate,
            'ppe_exam_id' => $this->relationLoaded('ppe') ? $this->ppe?->id : null,
        ];
    }
}
