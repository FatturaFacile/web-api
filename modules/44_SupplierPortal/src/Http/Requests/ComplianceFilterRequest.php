<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\Criticality;
use Modules\SupplierPortal\Enums\VerificationStatus;

/**
 * Filters of the compliance lists (suppliers and documents).
 */
final class ComplianceFilterRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
     */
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
            'blocked' => ['nullable', 'boolean'],
            'verification_status' => ['nullable', Rule::in(VerificationStatus::values())],
            'criticality' => ['nullable', Rule::in(Criticality::values())],
            'expiring_within_days' => ['nullable', 'integer', 'min:0', 'max:3650'],
            'supplier_id' => ['nullable', 'uuid'],
            'requirement_id' => ['nullable', 'uuid'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
