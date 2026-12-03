<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;
use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterSubCategory;

/**
 * Create or change a cost center of the BAB.
 */
final class SaveCostCenterRequest extends FormRequest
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

        return [
            'parent_id' => ['nullable', 'uuid', Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'code' => [$required, 'string', 'max:40', Rule::unique('industrial_cost_centers', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'category' => [$required, Rule::enum(CostCenterCategory::class)],
            'sub_category' => ['nullable', Rule::enum(CostCenterSubCategory::class)],
            'allocation_order' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'capacity_normal_hours' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'capacity_practical_hours' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'fixed_cost_pool' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'variable_cost_pool' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'kalkulatorische_depreciation_delta' => ['nullable', 'numeric', 'min:-100000000000', 'max:100000000000'],
            'kalkulatorische_interest_rate' => ['nullable', 'numeric', 'min:0', 'max:1'],
            'invested_capital_base' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'standard_hourly_rate' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'mes_machine_center_id' => ['nullable', 'uuid'],
            'gl_account_prefix' => ['nullable', 'string', 'max:20'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
