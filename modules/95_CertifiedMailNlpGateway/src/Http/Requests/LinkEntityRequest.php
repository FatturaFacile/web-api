<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;

/**
 * Link a certified message to the customer, supplier, employee, legal case or project it is about (a null entity removes the link).
 */
final class LinkEntityRequest extends FormRequest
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
            'entity_type' => ['required', Rule::enum(LinkedEntityType::class)],
            'entity_id' => ['present', 'nullable', 'uuid'],
        ];
    }
}
