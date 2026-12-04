<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Fleet\Fiscal\Enums\PowertrainType;

/**
 * A tariff of the ACI tables recorded by the company for a make, model, powertrain and year.
 */
final class AciTariffRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'make' => ['required', 'string', 'max:80'],
            'model' => ['nullable', 'string', 'max:80'],
            'powertrain_type' => ['required', Rule::in(PowertrainType::values())],
            'tariff_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'tariff_per_km' => ['required', 'numeric', 'gt:0', 'max:1000'],
            'source' => ['nullable', 'string', 'max:160'],
        ];
    }
}
