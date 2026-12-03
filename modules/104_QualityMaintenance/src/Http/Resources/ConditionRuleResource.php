<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\ConditionRule;

/**
 * @mixin ConditionRule
 */
final class ConditionRuleResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'asset_id' => $this->asset_id,
            'asset_code' => $this->relationLoaded('asset') ? $this->asset?->asset_number : null,
            'asset_name' => $this->relationLoaded('asset') ? $this->asset?->name : null,
            'name' => $this->name,
            'parameter_code' => $this->parameter_code,
            'unit' => $this->unit,
            'direction' => $this->direction,
            'warning_threshold' => $this->dec($this->warning_threshold),
            'critical_threshold' => $this->dec($this->critical_threshold),
            'plan_id' => $this->plan_id,
            'auto_work_order' => $this->auto_work_order,
            'cooldown_hours' => $this->cooldown_hours,
            'is_active' => $this->is_active,
            'last_triggered_at' => $this->stamp($this->last_triggered_at),
        ];
    }
}
