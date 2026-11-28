<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\MedicationAdministration;

/**
 * @mixin MedicationAdministration
 */
final class MedicationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'visit_id' => $this->visit_id,
            'substance_code' => $this->substance_code,
            'route' => $this->route->value,
            'dose_ml' => (string) $this->dose_ml,
            'lot_id' => $this->lot_id,
            'lot_code' => $this->lot_code,
            'administered_at' => $this->administered_at->toIso8601String(),
            'detection_time_hours' => $this->detection_time_hours,
            'withdrawal_time_hours' => $this->withdrawal_time_hours,
            'fei_antidoping_clearance_at' => $this->fei_antidoping_clearance_at?->toIso8601String(),
            'food_chain_status' => $this->food_chain_status->value,
            'meat_withdrawal_until' => $this->meat_withdrawal_until?->toDateString(),
            'passport_endorsed' => $this->passport_endorsed,
            'rev_channel' => $this->rev_channel->value,
            'rev_status' => $this->rev_status->value,
            'rev_protocol_number' => $this->rev_protocol_number,
        ];
    }
}
