<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class SaveFrontierMunicipalityRequest extends FormRequest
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
            'istat_code' => ['required', 'string', 'regex:/^\d{6}$/'],
            'name' => ['required', 'string', 'max:120'],
            'province' => ['sometimes', 'nullable', 'string', 'size:2', 'alpha'],
            'distance_km' => ['sometimes', 'nullable', 'numeric', 'between:0,999'],
            'in_border_zone' => ['sometimes', 'boolean'],
        ];
    }
}
