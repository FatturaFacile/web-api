<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\PortalUserRole;

/**
 * Invitation of a person to the portal of a supplier, by the purchasing staff or by an administrator of the supplier.
 */
final class PortalUserInviteRequest extends FormRequest
{
    /**
     * The module access middleware and the policy (backoffice) or the portal role (organisation) decide.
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
            'name' => ['required', 'string', 'max:150'],
            'email' => ['required', 'string', 'email', 'max:255'],
            'org_role' => ['required', Rule::in(PortalUserRole::values())],
            'locale' => ['nullable', Rule::in(['it', 'de', 'fr', 'en'])],
        ];
    }
}
