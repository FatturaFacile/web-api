<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\InspectionPlanItem;

/**
 * @mixin InspectionPlanItem
 */
final class InspectionPlanItemResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'characteristic_code' => $this->characteristic_code,
            'name' => $this->name,
            'inspection_type' => $this->inspection_type,
            'unit' => $this->unit,
            'nominal' => $this->dec($this->nominal),
            'lsl' => $this->dec($this->lsl),
            'usl' => $this->dec($this->usl),
            'warning_margin_pct' => $this->dec($this->warning_margin_pct),
            'severity' => $this->severity,
            'instrument_type' => $this->instrument_type,
            'is_mandatory' => $this->is_mandatory,
            'sort_order' => $this->sort_order,
            'max_defects' => $this->max_defects,
            'notes' => $this->notes,
        ];
    }
}
