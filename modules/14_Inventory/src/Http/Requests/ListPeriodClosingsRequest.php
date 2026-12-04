<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Models\SalesOrderAutoReservation;

/**
 * Filters of the period closing list and of the automatic reservation list.
 */
final class ListPeriodClosingsRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user()?->can('viewAny', InventoryPeriodClosing::class) ?? false;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'period' => ['sometimes', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'warehouse_id' => ['sometimes', 'uuid'],
            'status' => ['sometimes', 'string', 'in:'.implode(',', [InventoryPeriodClosing::CLOSED, InventoryPeriodClosing::REOPENED, ...SalesOrderAutoReservation::FINAL, SalesOrderAutoReservation::PENDING, SalesOrderAutoReservation::FAILED])],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:200'],
        ];
    }
}
