<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Register or change a serialized unit. */
final class SaveUnitRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'rti_container_type_id' => $this->isMethod('POST') ? $this->typeRule() : ['prohibited'],
            'serial_number' => [$required, 'string', 'max:80'],
            'qr_code' => ['nullable', 'string', 'max:120'],
            'rfid_epc' => ['nullable', 'string', 'max:64', 'regex:/^[A-Fa-f0-9]+$/'],
            'warehouse_id' => $this->warehouseRule(),
            'current_warehouse_id' => $this->warehouseRule(),
            'status' => [$this->isMethod('POST') ? 'prohibited' : 'sometimes', Rule::in(UnitStatus::values())],
            'last_inspection_at' => ['nullable', 'date'],
            'next_inspection_due_at' => ['nullable', 'date'],
            'next_sanitation_due_at' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
