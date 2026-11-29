<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Enums\SerialLifecycleStatus;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

final class UpdateStockSerialRequest extends FormRequest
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
            'lot_id' => ['nullable', 'uuid', $this->tenantExists('stock_lots')],
            'stock_lot_id' => ['nullable', 'uuid', $this->tenantExists('stock_lots')],
            'status' => ['sometimes', Rule::enum(SerialLifecycleStatus::class)],
            'compliance_status' => ['sometimes', Rule::enum(LotComplianceStatus::class)],
            'current_warehouse_id' => ['nullable', 'uuid', $this->tenantExists('warehouses')],
            'current_warehouse_bin_id' => ['nullable', 'uuid', $this->tenantExists('warehouse_bins')],
            'current_location_id' => ['nullable', 'uuid', $this->tenantExists('warehouse_bins')],
            'warranty_months' => ['nullable', 'integer', 'min:0', 'max:240'],
            'warranty_start_date' => ['nullable', 'date'],
            'warranty_end_date' => ['nullable', 'date'],
            'warranty_terms' => ['nullable', 'string', 'max:2000'],
            'customer_id' => ['nullable', 'uuid', $this->tenantExists('contacts')],
            'sales_ddt_id' => ['nullable', 'uuid'],
            'invoice_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
