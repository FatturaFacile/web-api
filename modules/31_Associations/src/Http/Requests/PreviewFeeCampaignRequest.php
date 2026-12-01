<?php

declare(strict_types=1);

namespace Modules\Associations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Associations\Support\TenantRules;

class PreviewFeeCampaignRequest extends FormRequest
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
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'due_date' => ['required', 'date'],
            'membership_type_ids' => ['sometimes', 'nullable', 'array', 'max:100'],
            'membership_type_ids.*' => ['uuid', TenantRules::exists('assoc_membership_types')],
        ];
    }
}
