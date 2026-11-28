<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Generate the declaration of conformity, UDI labels and leaflet of a model.
 */
final class GenerateComplianceRequest extends FormRequest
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
            'model_id' => ['required', 'uuid', $this->inTenant('eyewear_collection_models')],
            'issued_on' => ['nullable', 'date'],
            'locales' => ['nullable', 'array', 'max:4'],
            'locales.*' => ['string', Rule::in((array) config('eyewear.leaflet_locales'))],
        ];
    }
}
