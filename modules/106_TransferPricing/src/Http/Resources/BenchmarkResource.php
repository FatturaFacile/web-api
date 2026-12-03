<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Models\BenchmarkCorridor;

/**
 * @mixin BenchmarkCorridor
 */
final class BenchmarkResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'is_global' => $this->isGlobal(),
            'service_category' => $this->service_category->value,
            'tp_method' => $this->tp_method->value,
            'profit_level_indicator' => $this->profit_level_indicator->value,
            'fiscal_year' => $this->fiscal_year,
            'jurisdiction_axis' => $this->jurisdiction_axis->value,
            'study_reference' => $this->study_reference,
            'sample_size' => $this->sample_size,
            'min_value' => (float) $this->min_value,
            'q1_value' => (float) $this->q1_value,
            'median_value' => (float) $this->median_value,
            'q3_value' => (float) $this->q3_value,
            'max_value' => (float) $this->max_value,
            'notes' => $this->notes,
            'is_active' => $this->is_active,
        ];
    }
}
