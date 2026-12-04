<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Enums\ShelfLifeTrafficLight;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

final class ShelfLifeDashboardRequest extends FormRequest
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
            'traffic_light' => ['nullable', Rule::enum(ShelfLifeTrafficLight::class)],
            'warehouse_id' => ['nullable', 'uuid', $this->tenantExists('warehouses')],
            'stock_item_id' => ['nullable', 'uuid', $this->tenantExists('stock_items')],
            'status' => ['nullable', Rule::enum(LotComplianceStatus::class)],
            'search' => ['nullable', 'string', 'max:100'],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:200'],
        ];
    }
}
