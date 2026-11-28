<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\ComplianceRecord;

/**
 * @mixin ComplianceRecord
 */
final class ComplianceRecordResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'model_id' => $this->model_id,
            'model_name' => $this->relationLoaded('model') ? $this->model?->name : null,
            'framework' => $this->framework->value,
            'standard' => $this->standard,
            'filter_category' => $this->filter_category,
            'declaration_number' => $this->declaration_number,
            'issued_on' => $this->issued_on->toDateString(),
            'declaration' => $this->declaration,
            'udi_labels_count' => count($this->udi_labels ?? []),
            'leaflet_locales' => array_keys($this->leaflet ?? []),
            'udi_labels' => $this->when($request->route('id') !== null, $this->udi_labels),
            'leaflet' => $this->when($request->route('id') !== null, $this->leaflet),
        ];
    }
}
