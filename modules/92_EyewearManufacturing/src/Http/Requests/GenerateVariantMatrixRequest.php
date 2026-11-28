<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\LensType;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Generate the variant matrix of a model.
 */
final class GenerateVariantMatrixRequest extends FormRequest
{
    use EyewearRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'colorway_ids' => ['nullable', 'array', 'max:100'],
            'colorway_ids.*' => ['uuid', $this->inTenant('eyewear_colorways')],
            'caliber_ids' => ['nullable', 'array', 'max:100'],
            'caliber_ids.*' => ['uuid', $this->inTenant('eyewear_caliber_sizes')],
            'lens_types' => ['nullable', 'array', 'max:12'],
            'lens_types.*' => ['string', Rule::in(LensType::values())],
            'unit_price' => ['nullable', 'numeric', 'min:0', 'max:100000'],
        ];
    }
}
