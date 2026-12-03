<?php

declare(strict_types=1);

namespace Modules\CpqConfigurator\Http\Requests;

/**
 * Production hand-off of a configured instance.
 */
final class ProductionHandoffRequest extends CpqFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'quantity' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'planned_start_date' => ['nullable', 'date'],
            'planned_end_date' => ['nullable', 'date', 'after_or_equal:planned_start_date'],
            'sales_order_id' => ['nullable', 'uuid', $this->tenantOwns('sales_orders')],
            'quote_id' => ['nullable', 'uuid', $this->tenantOwns('quotes')],
            'warehouse_id' => ['nullable', 'uuid', $this->tenantExists('warehouses')],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
