<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\ShelfLifeSalesChannel;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

final class AllocateFefoRequest extends FormRequest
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
            'warehouse_id' => ['required', 'uuid', $this->tenantExists('warehouses')],
            'mode' => ['nullable', Rule::in(['simulate', 'execute'])],
            'sales_order_id' => ['nullable', 'uuid', $this->tenantExists('sales_orders'), 'required_without_all:pick_list_id,items'],
            'pick_list_id' => ['nullable', 'uuid', $this->tenantExists('stock_pick_lists'), 'required_without_all:sales_order_id,items'],
            'items' => ['nullable', 'array', 'min:1', 'required_without_all:sales_order_id,pick_list_id'],
            'items.*.stock_item_id' => ['required_with:items', 'uuid', $this->tenantExists('stock_items')],
            'items.*.quantity' => ['required_with:items', 'numeric', 'gt:0'],
            'customer_id' => ['nullable', 'uuid', $this->tenantExists('contacts')],
            'sales_channel' => ['nullable', Rule::enum(ShelfLifeSalesChannel::class)],
            'reference_date' => ['nullable', 'date'],
            'assigned_picker_user_id' => ['nullable', 'uuid'],
        ];
    }
}
