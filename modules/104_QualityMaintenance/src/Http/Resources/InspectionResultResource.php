<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Models\InspectionResult;

/**
 * @mixin InspectionResult
 */
final class InspectionResultResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'plan_item_id' => $this->plan_item_id,
            'characteristic_code' => $this->characteristic_code,
            'name' => $this->name,
            'inspection_type' => $this->inspection_type,
            'unit' => $this->unit,
            'nominal' => $this->dec($this->nominal),
            'lsl' => $this->dec($this->lsl),
            'usl' => $this->dec($this->usl),
            'warning_margin_pct' => $this->dec($this->warning_margin_pct),
            'severity' => $this->severity,
            'is_mandatory' => $this->is_mandatory,
            'max_defects' => $this->max_defects,
            'sort_order' => $this->sort_order,
            'measured_value' => $this->dec($this->measured_value),
            'defect_count' => $this->defect_count,
            'qualitative_result' => $this->qualitative_result,
            'outcome' => $this->outcome,
            'instrument_id' => $this->instrument_id,
            'measured_at' => $this->stamp($this->measured_at),
            'notes' => $this->notes,
        ];
    }
}
