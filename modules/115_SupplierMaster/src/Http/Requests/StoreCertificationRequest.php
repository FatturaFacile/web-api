<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Creates or renews a certification / document of a supplier (the update accepts the same fields, all optional).
 */
final class StoreCertificationRequest extends FormRequest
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

        return [
            'document_type' => [$required, 'string', 'max:50', 'regex:/^[a-z0-9_]+$/'],
            'certificate_number' => ['nullable', 'string', 'max:100'],
            'issuing_authority' => ['nullable', 'string', 'max:150'],
            'country_code' => ['nullable', 'string', 'size:2'],
            'issued_at' => ['nullable', 'date'],
            'expires_at' => ['nullable', 'date', 'after_or_equal:issued_at'],
            'is_mandatory' => ['sometimes', 'boolean'],
            'is_blocking' => ['sometimes', 'boolean'],
            'attachment_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
