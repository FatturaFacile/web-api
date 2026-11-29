<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Anti money laundering assessment of a dossier: risk factors, beneficial owners (titolare effettivo) and the SOS flag.
 */
final class AmlRequest extends FormRequest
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
            'pep' => ['nullable', 'boolean'],
            'high_risk_country' => ['nullable', 'boolean'],
            'complex_structure' => ['nullable', 'boolean'],
            'identity_verified' => ['nullable', 'boolean'],
            'cash_amount' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'beneficial_owners' => ['nullable', 'array', 'max:20'],
            'beneficial_owners.*.name' => ['required', 'string', 'max:200'],
            'beneficial_owners.*.fiscal_code' => ['nullable', 'string', 'max:40'],
            'beneficial_owners.*.ownership_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'sos_flagged' => ['nullable', 'boolean'],
            'sos_note' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
