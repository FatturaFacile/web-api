<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\FrameMaterial;
use Modules\EyewearManufacturing\Domain\Enums\RegulatoryClass;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Create or change a collection model.
 */
final class SaveModelRequest extends FormRequest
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
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/'],
            'name' => ['required', 'string', 'max:120'],
            'brand' => ['required', 'string', 'max:80'],
            'collection' => ['nullable', 'string', 'max:120'],
            'regulatory_class' => ['required', Rule::in(RegulatoryClass::values())],
            'material' => ['required', Rule::in(FrameMaterial::values())],
            'basic_udi_di' => ['nullable', 'string', 'max:40'],
            'eudamed_reference' => ['nullable', 'string', 'max:60'],
            'iso_standard' => ['nullable', 'string', 'max:30'],
            'country_of_origin' => ['nullable', Rule::in((array) config('eyewear.origins'))],
            'laser_template_left' => ['nullable', 'string', 'max:200'],
            'laser_template_right' => ['nullable', 'string', 'max:200'],
            'product_id' => ['nullable', 'uuid', $this->inTenant('products')],
            'is_active' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
