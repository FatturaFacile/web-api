<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;

/**
 * @mixin ProductPackagingSpec
 */
final class ProductSpecResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'level' => $this->level,
            'material' => $this->material,
            'units_per_package' => $this->units_per_package,
            'packaging_unit_weight_kg' => (float) $this->packaging_unit_weight_kg,
            'returnable_container_type_id' => $this->returnable_container_type_id,
            'swico_sens_tariff_code_ch' => $this->swico_sens_tariff_code_ch,
            'inobat_battery_category_ch' => $this->inobat_battery_category_ch,
            'vetroswiss_prs_code_ch' => $this->vetroswiss_prs_code_ch,
            'battery_weight_kg' => $this->battery_weight_kg === null ? null : (float) $this->battery_weight_kg,
            'units_subject_to_vrg' => $this->units_subject_to_vrg,
            'conai_paid_upstream' => $this->conai_paid_upstream,
        ];
    }
}
