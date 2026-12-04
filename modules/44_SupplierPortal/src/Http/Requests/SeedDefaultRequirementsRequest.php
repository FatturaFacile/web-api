<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Creation of the standard compliance templates; with apply_criticality the existing templates of the catalogue are
 * aligned with it (criticality, mandatory flag, alert steps).
 */
final class SeedDefaultRequirementsRequest extends FormRequest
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
            'apply_criticality' => ['sometimes', 'boolean'],
        ];
    }
}
