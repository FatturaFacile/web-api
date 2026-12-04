<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * The Non-Conformity Report raised from a receipt line: severity, optional title, description and affected quantity.
 */
final class RaiseNonConformanceRequest extends FormRequest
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
            'severity' => ['required', Rule::in(['minor', 'major', 'critical'])],
            'title' => ['nullable', 'string', 'max:190'],
            'description' => ['nullable', 'string', 'max:4000'],
            'quantity' => ['nullable', 'numeric', 'gt:0', 'max:999999999'],
        ];
    }
}
