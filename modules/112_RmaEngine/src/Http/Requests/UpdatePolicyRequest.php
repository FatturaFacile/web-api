<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class UpdatePolicyRequest extends FormRequest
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
            'legal_entity_id' => ['nullable', 'uuid'],
            'fiscal_country' => ['required', Rule::in(['IT', 'CH'])],
            'return_window_days' => ['required', 'integer', 'between:0,730'],
            'warranty_months' => ['required', 'integer', 'between:0,120'],
            'restocking_fee_percent' => ['required', 'numeric', 'between:0,100'],
            'default_carrier_code' => ['nullable', Rule::in(['swiss_post', 'dhl', 'brt', 'gls'])],
            'require_lot_match' => ['sometimes', 'boolean'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
