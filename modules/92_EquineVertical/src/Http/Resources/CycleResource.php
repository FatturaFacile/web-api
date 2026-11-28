<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\FollicularExam;
use Modules\EquineVertical\Models\ReproductionCycle;

/**
 * @mixin ReproductionCycle
 */
final class CycleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'mare_dossier_id' => $this->mare_dossier_id,
            'mare_name' => $this->relationLoaded('mare') ? $this->mare?->name : null,
            'stallion_dossier_id' => $this->stallion_dossier_id,
            'stallion_name' => $this->stallion_name,
            'stallion_ueln' => $this->stallion_ueln,
            'contract_type' => $this->contract_type->value,
            'season_year' => $this->season_year,
            'contract_fee_net' => (string) $this->contract_fee_net,
            'lfg_status' => $this->lfg_status->value,
            'lfg_deadline_at' => $this->lfg_deadline_at?->toIso8601String(),
            'insemination_at' => $this->insemination_at?->toIso8601String(),
            'ai_type' => $this->ai_type?->value,
            'pregnancy_checks' => $this->pregnancy_checks ?? [],
            'foaled_at' => $this->foaled_at?->toIso8601String(),
            'live_foal' => $this->live_foal,
            'alive_at_48h' => $this->alive_at_48h,
            'exams' => $this->whenLoaded('exams', fn (): array => $this->exams->sortBy('examined_on')->values()->map(static fn (FollicularExam $exam): array => [
                'id' => $exam->id,
                'examined_on' => $exam->examined_on->toDateString(),
                'left_ovary_follicle_mm' => $exam->left_ovary_follicle_mm === null ? null : (string) $exam->left_ovary_follicle_mm,
                'right_ovary_follicle_mm' => $exam->right_ovary_follicle_mm === null ? null : (string) $exam->right_ovary_follicle_mm,
                'uterine_edema_grade' => $exam->uterine_edema_grade,
                'ovulation_induction_drug' => $exam->ovulation_induction_drug,
                'ovulation_induction_at' => $exam->ovulation_induction_at?->toIso8601String(),
                'inseminated' => $exam->inseminated,
                'ai_type' => $exam->ai_type?->value,
                'straw_id' => $exam->straw_id,
                'notes' => $exam->notes,
            ])->all()),
        ];
    }
}
