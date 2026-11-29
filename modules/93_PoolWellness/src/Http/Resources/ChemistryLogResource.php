<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\WaterChemistryLog;

/**
 * @mixin WaterChemistryLog
 */
final class ChemistryLogResource extends JsonResource
{
    public function __construct(WaterChemistryLog $resource, private readonly bool $withEvaluation = false, private readonly ?string $operatorName = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'installation_id' => $this->installation_id,
            'installation_name' => $this->relationLoaded('installation') ? $this->installation->name : null,
            'visit_id' => $this->visit_id,
            'logged_at' => $this->logged_at->toIso8601String(),
            'source' => $this->source->value,
            'device_id' => $this->device_id,
            'notes' => $this->notes,
            'readings' => $this->readings(),
            'lsi' => $this->lsi_value === null ? null : [
                'value' => (float) $this->lsi_value,
                'ph_saturation' => (float) $this->ph_saturation,
                'state' => $this->lsi_state?->value,
                'factors' => $this->evaluation['lsi']['factors'] ?? null,
            ],
            'compliance_status' => $this->compliance_status?->value,
            'evaluation' => $this->withEvaluation ? $this->evaluation : null,
            'operator_name' => $this->operatorName,
        ];
    }
}
