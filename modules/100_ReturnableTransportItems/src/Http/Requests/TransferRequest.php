<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Internal transfer between warehouses. */
final class TransferRequest extends FormRequest
{
    use RtiRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['warehouse_id' => $this->warehouseRule(true), 'movement_date' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:2000']] + $this->itemRules();
    }
}
