<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\ComplianceScope;

/**
 * Grant of an emergency override of the compliance block: reason and expiry are mandatory. The policy reserves it to
 * owners, administrators, procurement managers and members granted supplier_portal.compliance_override.
 */
final class ComplianceOverrideRequest extends FormRequest
{
    use TenantScopedRules;

    /**
     * The policy decides in the controller.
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
            'supplier_id' => ['required', 'uuid', $this->tenantOwns('suppliers')],
            'scope' => ['required', Rule::in(ComplianceScope::values())],
            'reason' => ['required', 'string', 'min:5', 'max:2000'],
            'expires_at' => ['required', 'date'],
        ];
    }
}
