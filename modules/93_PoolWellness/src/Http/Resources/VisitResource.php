<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * @mixin ServiceVisit
 */
final class VisitResource extends JsonResource
{
    /**
     * @param  array<string, string>  $technicians  user id => name
     */
    public function __construct(ServiceVisit $resource, private readonly array $technicians = [])
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $installation = $this->relationLoaded('installation') ? $this->installation : null;
        $log = $this->relationLoaded('chemistryLog') ? $this->chemistryLog : null;

        return [
            'id' => $this->id,
            'number' => $this->number,
            'installation_id' => $this->installation_id,
            'installation_name' => $installation?->name,
            'zone' => $installation?->zone,
            'municipality' => $installation?->municipality,
            'postal_code' => $installation?->postal_code,
            'contract_id' => $this->contract_id,
            'visit_type' => $this->visit_type->value,
            'status' => $this->status->value,
            'scheduled_date' => $this->scheduled_date->toDateString(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'technician_id' => $this->technician_id,
            'technician_name' => $this->technician_id === null ? null : ($this->technicians[$this->technician_id] ?? null),
            'crew_label' => $this->crew_label,
            'checklist' => $this->checklist ?? [],
            'technician_notes' => $this->technician_notes,
            'backwash_performed' => $this->backwash_performed,
            'water_makeup_m3' => $this->water_makeup_m3 === null ? null : (float) $this->water_makeup_m3,
            'photos' => $this->photos ?? [],
            'consumables' => $this->relationLoaded('consumables') ? ConsumableResource::collection($this->consumables)->resolve() : [],
            'chemistry_log' => $log === null ? null : (new ChemistryLogResource($log, true))->resolve(),
        ];
    }
}
