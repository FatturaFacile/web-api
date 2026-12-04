<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Payers of the episode in order and their coverage rules.
 */
final class SplitBillingRequest extends FormRequest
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
            'payers' => ['present', 'array', 'max:6'],
            'payers.*.convention_code' => ['required_without:payers.*.clinic_payer_convention_id', 'nullable', 'string', 'max:30'],
            'payers.*.clinic_payer_convention_id' => ['nullable', 'uuid'],
            'payers.*.coverage_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'payers.*.deductible_remaining' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'payers.*.copay_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'payers.*.ceiling_remaining' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
        ];
    }
}
