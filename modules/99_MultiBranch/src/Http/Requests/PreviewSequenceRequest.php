<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Live preview of the prefix pattern of a sequence: nothing is saved. */
final class PreviewSequenceRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'branch_id' => ['required', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
            'separate_vat_activity_art36_id' => ['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)],
            'fiscal_year' => ['sometimes', 'integer', 'between:2000,2100'],
            'prefix_pattern' => ['required', 'string', 'max:120'],
            'padding_length' => ['sometimes', 'integer', 'between:1,12'],
            'current_last_number' => ['sometimes', 'integer', 'min:0'],
        ];
    }
}
