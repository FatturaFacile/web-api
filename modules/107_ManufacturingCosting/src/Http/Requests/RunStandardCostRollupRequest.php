<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;

/**
 * Create a simulated standard cost rollup version and run the multi-level explosion into it.
 */
final class RunStandardCostRollupRequest extends FormRequest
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
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', Rule::unique('standard_cost_rollup_versions', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'name' => ['required', 'string', 'max:160'],
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'effective_from' => ['required', 'date'],
            'effective_to' => ['nullable', 'date', 'after_or_equal:effective_from'],
            'valuation_standard' => ['required', Rule::enum(ValuationStandard::class)],
            'currency_code' => ['nullable', 'string', 'size:3'],
            'item_ids' => ['nullable', 'array', 'max:500'],
            'item_ids.*' => ['uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
