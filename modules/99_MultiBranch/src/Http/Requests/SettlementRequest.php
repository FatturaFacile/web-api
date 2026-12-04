<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Periodic VAT settlement of the separate activities (consolidation). */
final class SettlementRequest extends FormRequest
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
            'year' => ['required', 'integer', 'between:2000,2100'],
            'period_type' => ['required', Rule::in(['monthly', 'quarterly'])],
            'period' => ['required', 'integer', 'between:1,12'],
            'opening_credit' => ['sometimes', 'numeric', 'min:0'],
        ];
    }
}
