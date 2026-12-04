<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\QualityInspection\Models\QiCheckParameter;
use Modules\QualityInspection\Models\QiControlPlan;

/**
 * A control plan with its ordered parameters.
 *
 * @mixin QiControlPlan
 */
final class ControlPlanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'version' => $this->version,
            'product_id' => $this->product_id,
            'product_category_id' => $this->product_category_id,
            'trigger_stage' => $this->trigger_stage,
            'sampling_method' => $this->sampling_method,
            'sampling_every_n' => $this->sampling_every_n,
            'aql' => $this->aql === null ? null : (float) $this->aql,
            'inspection_level' => $this->inspection_level,
            'is_active' => $this->is_active,
            'is_mandatory' => $this->is_mandatory,
            'instructions' => $this->instructions,
            'parameters' => $this->whenLoaded('parameters', fn (): array => $this->parameters->map(static fn (QiCheckParameter $parameter): array => [
                'id' => $parameter->id,
                'sequence' => $parameter->sequence,
                'name' => $parameter->name,
                'check_type' => $parameter->check_type,
                'nominal_value' => $parameter->nominal_value === null ? null : (float) $parameter->nominal_value,
                'lower_limit' => $parameter->lowerLimit(),
                'upper_limit' => $parameter->upperLimit(),
                'unit' => $parameter->unit,
                'is_critical' => $parameter->is_critical,
                'instrument_type' => $parameter->instrument_type,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
