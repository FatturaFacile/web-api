<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Create or change a regulatory document of a guard.
 */
final class SaveLicenseRequest extends FormRequest
{
    use PrivateSecurityRules;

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
            'document_type' => [$this->requiredOnCreate(), Rule::enum(DocumentType::class)],
            'document_number' => ['nullable', 'string', 'max:80'],
            'issuing_authority' => ['nullable', 'string', 'max:160'],
            'issue_date' => ['nullable', 'date'],
            'expiry_date' => [$this->requiredOnCreate(), 'date', 'after_or_equal:issue_date'],
            'grace_days' => ['sometimes', 'integer', 'between:0,365'],
            'verification_status' => ['sometimes', Rule::enum(VerificationStatus::class)],
            'attachment_path' => ['nullable', 'string', 'max:255'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
