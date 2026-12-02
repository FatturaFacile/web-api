<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Replaces the branch assignments of a user. */
final class SaveAssignmentsRequest extends FormRequest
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
            'assignments' => ['present', 'array', 'max:500'],
            'assignments.*.branch_id' => ['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
            'assignments.*.is_default_branch' => ['sometimes', 'boolean'],
            'assignments.*.can_view_all_branches' => ['sometimes', 'boolean'],
        ];
    }
}
