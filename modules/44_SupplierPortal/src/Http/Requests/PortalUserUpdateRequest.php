<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Enums\PortalUserRole;

/**
 * Change of the name, role or language of a user of a supplier organisation.
 */
final class PortalUserUpdateRequest extends FormRequest
{
    /**
     * The portal role of the caller decides.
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
            'name' => ['sometimes', 'string', 'max:150'],
            'org_role' => ['sometimes', Rule::in(PortalUserRole::values())],
            'locale' => ['sometimes', 'nullable', Rule::in(['it', 'de', 'fr', 'en'])],
        ];
    }
}
