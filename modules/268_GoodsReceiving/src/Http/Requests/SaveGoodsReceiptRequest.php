<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GoodsReceiving\Enums\PackageCondition;

/**
 * Create or replace a goods receipt draft: header, lines and the lot / serial / expiry characteristics of every line.
 */
final class SaveGoodsReceiptRequest extends FormRequest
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
            'purchase_order_id' => ['required', 'uuid', Rule::exists('purchase_orders', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'warehouse_id' => ['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'supplier_ddt_number' => ['required', 'string', 'max:80'],
            'supplier_ddt_date' => ['nullable', 'date'],
            'physical_arrival_date' => ['required', 'date'],
            'carrier_name' => ['nullable', 'string', 'max:160'],
            'tracking_number' => ['nullable', 'string', 'max:120'],
            'package_count' => ['required', 'integer', 'min:0', 'max:100000'],
            'package_condition' => ['required', Rule::enum(PackageCondition::class)],
            'package_condition_notes' => ['nullable', 'required_unless:package_condition,'.PackageCondition::Intact->value, 'string', 'max:2000'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:1', 'max:500'],
            'lines.*.purchase_order_line_id' => ['required', 'uuid'],
            'lines.*.received_quantity' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'lines.*.rejected_quantity' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
            'lines.*.is_final_delivery' => ['nullable', 'boolean'],
            'lines.*.destination_location_id' => ['nullable', 'uuid'],
            'lines.*.notes' => ['nullable', 'string', 'max:2000'],
            'lines.*.tracking' => ['nullable', 'array', 'max:5000'],
            'lines.*.tracking.*.lot_number' => ['nullable', 'string', 'max:80'],
            'lines.*.tracking.*.serial_number' => ['nullable', 'string', 'max:120'],
            'lines.*.tracking.*.expiration_date' => ['nullable', 'date'],
            'lines.*.tracking.*.manufacturing_date' => ['nullable', 'date'],
            'lines.*.tracking.*.quantity' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'lines.*.tracking.*.storage_location_id' => ['nullable', 'uuid'],
        ];
    }
}
