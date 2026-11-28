<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Domain\Enums\PpeStage;
use Modules\EquineVertical\Domain\Services\PpeProtocol;
use Modules\EquineVertical\Models\PpeExam;

/**
 * @mixin PpeExam
 */
final class PpeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $stages = [];

        foreach (PpeStage::values() as $key) {
            $stages[$key] = $this->{$key};
        }

        return [
            'id' => $this->id,
            'visit_id' => $this->visit_id,
            'dossier_id' => $this->dossier_id,
            'status' => $this->status->value,
            'stages_completed' => array_values(array_diff(PpeStage::values(), app(PpeProtocol::class)->incompleteStages($stages))),
            'buyer_name' => $this->buyer_name,
            'buyer_contact_id' => $this->buyer_contact_id,
            'insurance_notes' => $this->insurance_notes,
            'suitability' => $this->suitability?->value,
            'final_assessment' => $this->final_assessment,
            'signed_by' => $this->signed_by,
            'signed_at' => $this->signed_at?->toIso8601String(),
            'report_hash' => $this->report_hash,
        ] + $stages;
    }
}
