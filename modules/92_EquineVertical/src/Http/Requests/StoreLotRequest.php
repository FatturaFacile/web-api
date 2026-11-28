<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\LotLocation;

/**
 * Register a medication lot of the clinic or of the ambulatory van.
 */
final class StoreLotRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'location_type' => ['required', Rule::enum(LotLocation::class)],
            'location_label' => ['nullable', 'string', 'max:120'],
            'product_name' => ['required', 'string', 'max:160'],
            'substance_code' => ['required', 'string', 'max:60'],
            'lot_code' => ['required', 'string', 'max:60'],
            'expires_on' => ['nullable', 'date'],
            'ml_total' => ['required', 'numeric', 'gt:0', 'max:1000000', 'decimal:0,3'],
            'unit_cost_per_ml' => ['nullable', 'numeric', 'min:0', 'max:100000'],
        ];
    }
}
