<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;

/**
 * Adds an item to a horizon or changes its lot sizing and stock parameters.
 */
final class SaveMpsItemScheduleRequest extends FormRequest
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
            'mfg_item_id' => ['required', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)],
            'warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)],
            'lot_sizing_policy' => ['required', Rule::enum(LotSizingPolicy::class)],
            'fixed_order_qty' => ['nullable', 'numeric', 'min:0', 'required_if:lot_sizing_policy,FixedOrderQty'],
            'eoq_qty' => ['nullable', 'numeric', 'min:0', 'required_if:lot_sizing_policy,EconomicOrderQty_EOQ'],
            'period_order_buckets' => ['nullable', 'integer', 'min:1', 'max:52'],
            'minimum_order_qty' => ['nullable', 'numeric', 'min:0'],
            'order_multiple_qty' => ['nullable', 'numeric', 'min:0'],
            'lead_time_days' => ['nullable', 'integer', 'min:0', 'max:3650'],
            'safety_stock_qty' => ['nullable', 'numeric', 'min:0'],
            'initial_on_hand_qty' => ['nullable', 'numeric', 'min:0'],
            'sales_quota_share_pct' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
