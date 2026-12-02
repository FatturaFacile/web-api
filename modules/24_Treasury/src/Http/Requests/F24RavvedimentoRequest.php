<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\F24DelegationLine;

/**
 * A late tax line for which the reduced penalty and the legal interest of the ravvedimento operoso are computed.
 */
final class F24RavvedimentoRequest extends FormRequest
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
            'section' => ['required', 'string', Rule::in(F24DelegationLine::SECTIONS)],
            'tax_code' => ['required', 'string', 'max:12'],
            'installment' => ['nullable', 'string', 'max:8'],
            'reference_year' => ['nullable', 'string', 'max:4'],
            'amount' => ['required', 'numeric', 'gt:0'],
            'due_date' => ['required', 'date'],
            'payment_date' => ['required', 'date', 'after_or_equal:due_date'],
            'legal_interest_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
