<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\MasterData;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\HumanResources\Enums\ResidencePermitType;

/**
 * An Italian residence / work permit of a non-EU employee. A permit that expires needs its issue and expiry dates; the
 * EU long-term permit does not expire.
 */
final class SaveResidencePermitRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $expires = ResidencePermitType::tryFrom((string) $this->input('permit_type'))?->expires() ?? true;

        return [
            'permit_type' => [$required, Rule::enum(ResidencePermitType::class)],
            'permit_number' => ['sometimes', 'nullable', 'string', 'max:60'],
            'issued_on' => [Rule::when($expires && $this->isMethod('POST'), 'required', 'sometimes'), 'nullable', 'date_format:Y-m-d'],
            'expires_on' => [Rule::when($expires && $this->isMethod('POST'), 'required', 'sometimes'), 'nullable', 'date_format:Y-m-d', Rule::when($this->filled('issued_on'), 'after:issued_on')],
            'renewal_requested' => ['sometimes', 'boolean'],
            'renewal_requested_on' => [Rule::requiredIf(fn (): bool => $this->boolean('renewal_requested')), 'nullable', 'date_format:Y-m-d'],
            'notes' => ['sometimes', 'nullable', 'string', 'max:1000'],
        ];
    }
}
