<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Optional data of a step of the adjustment: the settlement reference of the insurer invoice or the posting date of the accrual.
 */
final class AdjustmentStepRequest extends FormRequest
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
            'settlement_reference' => ['nullable', 'string', 'max:80'],
            'posting_date' => ['nullable', 'date'],
        ];
    }
}
