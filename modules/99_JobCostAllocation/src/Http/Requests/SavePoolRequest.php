<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;

/** Create or change an overhead cost pool with its allocation key. */
final class SavePoolRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();
        $unique = Rule::unique('cost_allocation_pools', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at');

        if ($this->route('id') !== null) {
            $unique->ignore((string) $this->route('id'));
        }

        return [
            'code' => [$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9_.\-]+$/', $unique],
            'name' => [$required, 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'cost_tier' => [$required, Rule::in(CostTier::values())],
            'driver_type' => [$required, Rule::in(DriverType::values())],
            'fallback_driver_type' => ['nullable', Rule::in(DriverType::values())],
            'source_account_codes' => ['nullable', 'array', 'max:100'],
            'source_account_codes.*' => ['string', 'max:40'],
            'source_cost_center_ids' => ['nullable', 'array', 'max:100'],
            'source_cost_center_ids.*' => ['uuid', Rule::exists('cost_centers', 'id')->where('tenant_id', $tenantId)],
            'eligibility_filters' => ['nullable', 'array'],
            'eligibility_filters.project_types' => ['sometimes', 'array'],
            'eligibility_filters.project_types.*' => ['string', 'max:60'],
            'eligibility_filters.statuses' => ['sometimes', 'array'],
            'eligibility_filters.statuses.*' => ['string', 'max:40'],
            'eligibility_filters.excluded_project_ids' => ['sometimes', 'array'],
            'eligibility_filters.excluded_project_ids.*' => ['uuid'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
