<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Internal transfer invoice between two separate VAT activities (Art. 36 co. 5 DPR 633/72). */
final class InternalTransferRequest extends FormRequest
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
        $activity = Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId);

        return [
            'from_activity_id' => ['required', 'uuid', $activity],
            'to_activity_id' => ['required', 'uuid', 'different:from_activity_id', $activity],
            'transfer_date' => ['required', 'date_format:Y-m-d'],
            'taxable_amount' => ['required', 'numeric', 'gt:0'],
            'vat_rate' => ['required', 'numeric', 'gt:0', 'max:100'],
            'description' => ['required', 'string', 'max:255'],
            'branch_id' => ['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
        ];
    }
}
