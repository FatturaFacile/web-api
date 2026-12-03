<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class ApproveRmaRequest extends FormRequest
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
            'lines' => ['sometimes', 'array', 'max:200'],
            'lines.*.line_id' => ['required', 'uuid'],
            'lines.*.approved_qty' => ['required', 'numeric', 'min:0'],
            'carrier_code' => ['nullable', Rule::in(['swiss_post', 'dhl', 'brt', 'gls'])],
            'generate_label' => ['sometimes', 'boolean'],
            'warehouse_id' => ['nullable', 'uuid'],
            'rejection_reason' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
