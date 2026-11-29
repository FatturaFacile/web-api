<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;
use Modules\CuttingOptimizer\Http\Requests\Concerns\CuttingRules;

/**
 * Create or change an optimization job (material group, technological parameters and optionally the first demand items).
 */
final class SaveJobRequest extends FormRequest
{
    use CuttingRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');
        $required = $create ? 'required' : 'sometimes';

        return [
            'job_code' => [$create ? 'nullable' : 'prohibited', 'string', 'max:40'],
            'name' => [$required, 'string', 'max:160'],
            'optimization_type' => [$create ? 'required' : 'prohibited', Rule::enum(OptimizationType::class)],
            'source_type' => ['sometimes', Rule::enum(SourceType::class)],
            'source_references' => ['nullable', 'array'],
            'source_references.*' => ['string', 'max:80'],
            'simulation' => ['sometimes', 'boolean'],
            'material' => [$required, 'string', 'max:60'],
            'alloy' => ['nullable', 'string', 'max:60'],
            'thickness_mm' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'finish' => ['nullable', 'string', 'max:60'],
            'color' => ['nullable', 'string', 'max:60'],
            'blade_kerf_mm' => ['sometimes', 'numeric', 'min:0', 'max:100'],
            'head_trim_mm' => ['sometimes', 'numeric', 'min:0', 'max:1000'],
            'tail_trim_mm' => ['sometimes', 'numeric', 'min:0', 'max:1000'],
            'clamp_grip_mm' => ['sometimes', 'numeric', 'min:0', 'max:1000'],
            'part_spacing_mm' => ['sometimes', 'numeric', 'min:0', 'max:500'],
            'min_reusable_remnant_length_mm' => ['sometimes', 'numeric', 'min:0', 'max:100000'],
            'min_reusable_remnant_width_mm' => ['sometimes', 'numeric', 'min:0', 'max:100000'],
            'min_reusable_remnant_height_mm' => ['sometimes', 'numeric', 'min:0', 'max:1000'],
            'remnant_priority_enabled' => ['sometimes', 'boolean'],
            'allow_90_deg_rotation' => ['sometimes', 'boolean'],
            'enforce_grain_direction' => ['sometimes', 'boolean'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'demand_items' => [$create ? 'sometimes' : 'prohibited', 'array', 'max:500'],
            ...$this->itemRules('demand_items.*.'),
        ];
    }
}
