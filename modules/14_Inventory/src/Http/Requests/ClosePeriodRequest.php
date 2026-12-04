<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;
use Modules\Inventory\Models\InventoryPeriodClosing;

/**
 * Closing an inventory period: the month (YYYY-MM) and optionally one warehouse (default: every active warehouse).
 */
final class ClosePeriodRequest extends FormRequest
{
    use ValidatesTenantRecords;

    public function authorize(): bool
    {
        return $this->user()?->can('close', InventoryPeriodClosing::class) ?? false;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'period' => ['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'warehouse_id' => ['nullable', 'uuid', $this->tenantExists('warehouses')],
        ];
    }
}
