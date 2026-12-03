<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\SurgicalDrugAdministration;

/**
 * @mixin SurgicalDrugAdministration
 */
final class DrugAdministrationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'surgical_procedure_id' => $this->surgical_procedure_id,
            'drug_name' => $this->drug_name,
            'atc_code' => $this->atc_code,
            'lot_number' => $this->lot_number,
            'quantity' => (float) $this->quantity,
            'wasted_quantity' => (float) $this->wasted_quantity,
            'unit' => $this->unit,
            'route' => $this->route->value,
            'is_narcotic' => (bool) $this->is_narcotic,
            'register_number' => $this->register_number === null ? null : (int) $this->register_number,
            'administered_by_id' => $this->administered_by_id,
            'witness_id' => $this->witness_id,
            'administered_at' => $this->administered_at->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'administered_by' => $this->whenLoaded('administeredBy', fn () => $this->administeredBy->name),
            'witness' => $this->whenLoaded('witness', fn () => $this->witness?->name),
        ];
    }
}
