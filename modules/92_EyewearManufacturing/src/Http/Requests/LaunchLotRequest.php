<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EyewearManufacturing\Domain\Enums\LensType;
use Modules\EyewearManufacturing\Domain\Enums\ProductionStage;
use Modules\EyewearManufacturing\Http\Requests\Concerns\EyewearRules;

/**
 * Explode the bill of materials for a quantity and launch (or preview) the production lot.
 */
final class LaunchLotRequest extends FormRequest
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
            'colorway_id' => ['required', 'uuid', $this->inTenant('eyewear_colorways')],
            'caliber_id' => ['required', 'uuid', $this->inTenant('eyewear_caliber_sizes')],
            'quantity' => ['required', 'integer', 'min:1', 'max:1000000'],
            'lens_type' => ['nullable', Rule::in(LensType::values())],
            'planned_start' => ['nullable', 'date'],
            'allow_shortfall' => ['nullable', 'boolean'],
            'stages' => ['nullable', 'array', 'max:7'],
            'stages.*.stage' => ['required', Rule::in(ProductionStage::values())],
            'stages.*.subcontractor_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
        ];
    }
}
