<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Batch generator of serial numbers / QR codes. */
final class GenerateUnitsRequest extends FormRequest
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
        return [
            'rti_container_type_id' => $this->typeRule(),
            'prefix' => ['nullable', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/'],
            'start' => ['nullable', 'integer', 'min:0', 'max:99999999'],
            'count' => ['required', 'integer', 'min:1', 'max:500'],
            'padding' => ['nullable', 'integer', 'min:1', 'max:10'],
            'warehouse_id' => $this->warehouseRule(),
            'last_inspection_at' => ['nullable', 'date'],
            'next_inspection_due_at' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
