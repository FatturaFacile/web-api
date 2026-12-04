<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * Request the picking of a stored set, optionally for a work order and a due time.
 */
final class RequestTirePickingRequest extends FormRequest
{
    use WorkshopTireShopRules;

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
            'work_order_id' => ['nullable', 'uuid', $this->inTenant('wts_work_orders')],
            'due_at' => ['nullable', 'date'],
        ];
    }
}
