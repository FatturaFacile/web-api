<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Enums\SerialLifecycleStatus;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

final class StoreStockSerialRequest extends FormRequest
{
    use ValidatesTenantRecords;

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
            'stock_item_id' => ['required', 'uuid', $this->tenantExists('stock_items')],
            'product_id' => ['nullable', 'uuid', $this->tenantExists('products')],
            'lot_id' => ['nullable', 'uuid', $this->tenantExists('stock_lots')],
            'stock_lot_id' => ['nullable', 'uuid', $this->tenantExists('stock_lots')],
            'serial_number' => ['required', 'string', 'max:120'],
            'status' => ['nullable', Rule::enum(SerialLifecycleStatus::class)],
            'compliance_status' => ['nullable', Rule::enum(LotComplianceStatus::class)],
            'current_warehouse_id' => ['nullable', 'uuid', $this->tenantExists('warehouses')],
            'current_warehouse_bin_id' => ['nullable', 'uuid', $this->tenantExists('warehouse_bins')],
            'current_location_id' => ['nullable', 'uuid', $this->tenantExists('warehouse_bins')],
            'warranty_months' => ['nullable', 'integer', 'min:0', 'max:240'],
            'warranty_start_date' => ['nullable', 'date'],
            'warranty_end_date' => ['nullable', 'date', 'after_or_equal:warranty_start_date'],
            'warranty_terms' => ['nullable', 'string', 'max:2000'],
            'purchase_date' => ['nullable', 'date'],
            'purchase_value' => ['nullable', 'numeric', 'min:0'],
            'purchase_currency' => ['nullable', 'string', 'size:3'],
            'customer_id' => ['nullable', 'uuid', $this->tenantExists('contacts')],
            'sales_ddt_id' => ['nullable', 'uuid'],
            'invoice_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
