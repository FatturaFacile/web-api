<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Associations\Support\TenantRules;

final class MemberHouseholdRequest extends FormRequest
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
            'family_id' => ['sometimes', 'nullable', 'uuid', TenantRules::exists('assoc_families')],
            'is_household_head' => ['sometimes', 'boolean'],
            'voting_rights' => ['sometimes', 'nullable', 'boolean'],
        ];
    }
}
