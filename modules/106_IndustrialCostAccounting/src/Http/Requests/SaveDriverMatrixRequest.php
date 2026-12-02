<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Upsert the cells of the driver matrix of a period.
 */
final class SaveDriverMatrixRequest extends FormRequest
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
        $center = Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at');

        return [
            'period_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'period_month' => ['required', 'integer', 'min:1', 'max:12'],
            'cells' => ['required', 'array', 'min:1', 'max:2000'],
            'cells.*.source_cost_center_id' => ['required', 'uuid', $center],
            'cells.*.target_cost_center_id' => ['required', 'uuid', $center],
            'cells.*.driver_id' => ['nullable', 'uuid', Rule::exists('cost_allocation_drivers', 'id')],
            'cells.*.driver_quantity' => ['nullable', 'numeric', 'min:0', 'max:1000000000000'],
            'cells.*.allocation_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'cells.*.is_override' => ['nullable', 'boolean'],
        ];
    }
}
