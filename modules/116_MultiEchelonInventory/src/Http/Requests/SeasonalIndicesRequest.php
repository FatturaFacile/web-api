<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Http\Requests\Concerns\ValidatesOptimizationInput;

/**
 * Filters of the seasonal indices: an item and / or a warehouse.
 */
final class SeasonalIndicesRequest extends FormRequest
{
    use ValidatesOptimizationInput;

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
            'warehouse_id' => $this->warehouseRules(),
            'stock_item_id' => ['nullable', 'uuid', Rule::exists('stock_items', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())],
        ];
    }
}
