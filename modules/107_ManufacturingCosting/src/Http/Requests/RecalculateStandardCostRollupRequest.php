<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;

/**
 * Recalculate a simulated standard cost rollup version (a frozen version cannot be recalculated).
 */
final class RecalculateStandardCostRollupRequest extends FormRequest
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
            'name' => ['required', 'string', 'max:160'],
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'effective_from' => ['required', 'date'],
            'effective_to' => ['nullable', 'date', 'after_or_equal:effective_from'],
            'valuation_standard' => ['required', Rule::enum(ValuationStandard::class)],
            'item_ids' => ['nullable', 'array', 'max:500'],
            'item_ids.*' => ['uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
