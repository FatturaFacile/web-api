<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\LensType;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Preview the temple strings of one combination.
 */
final class LaserPreviewRequest extends FormRequest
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
            'colorway_id' => ['required', 'uuid', $this->inTenant('eyewear_colorways')],
            'caliber_id' => ['required', 'uuid', $this->inTenant('eyewear_caliber_sizes')],
            'lens_type' => ['nullable', Rule::in(LensType::values())],
        ];
    }
}
