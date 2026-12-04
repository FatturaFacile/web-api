<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\ConditionReading;

/**
 * @mixin ConditionReading
 */
final class ConditionReadingResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'asset_id' => $this->asset_id,
            'rule_id' => $this->rule_id,
            'rule_name' => $this->relationLoaded('rule') ? $this->rule?->name : null,
            'parameter_code' => $this->relationLoaded('rule') ? $this->rule?->parameter_code : null,
            'unit' => $this->relationLoaded('rule') ? $this->rule?->unit : null,
            'value' => $this->dec($this->value),
            'read_at' => $this->stamp($this->read_at),
            'status' => $this->status,
            'work_order_id' => $this->work_order_id,
            'source' => $this->source,
        ];
    }
}
