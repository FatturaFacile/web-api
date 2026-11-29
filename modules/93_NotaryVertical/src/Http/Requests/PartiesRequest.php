<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\NotaryVertical\Domain\Enums\MaritalRegime;
use Modules\NotaryVertical\Domain\Enums\PartyRole;

/**
 * Replace the appearing parties (comparenti) of a dossier.
 */
final class PartiesRequest extends FormRequest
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
            'parties' => ['present', 'array', 'max:50'],
            'parties.*.role' => ['required', Rule::enum(PartyRole::class)],
            'parties.*.name' => ['required', 'string', 'max:200'],
            'parties.*.fiscal_code' => ['nullable', 'string', 'max:40'],
            'parties.*.uid' => ['nullable', 'string', 'max:40'],
            'parties.*.is_company' => ['nullable', 'boolean'],
            'parties.*.civil_status' => ['nullable', 'string', 'max:40'],
            'parties.*.marital_regime' => ['nullable', Rule::enum(MaritalRegime::class)],
            'parties.*.is_pep' => ['nullable', 'boolean'],
        ];
    }
}
