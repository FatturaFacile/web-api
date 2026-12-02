<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialCostAccounting\Domain\Enums\ActivityType;

/**
 * Create or change an activity pool of the ABC.
 */
final class SaveActivityPoolRequest extends FormRequest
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
            'cost_center_id' => ['nullable', 'uuid', Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'code' => [$required, 'string', 'max:40', Rule::unique('abc_activity_pools', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:160'],
            'activity_type' => [$required, Rule::enum(ActivityType::class)],
            'driver_id' => ['nullable', 'uuid', Rule::exists('cost_allocation_drivers', 'id')],
            'total_activity_cost' => ['nullable', 'numeric', 'min:0', 'max:100000000000'],
            'total_driver_volume' => ['nullable', 'numeric', 'min:0', 'max:1000000000000'],
            'standard_rate_per_driver_unit' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
        ];
    }
}
