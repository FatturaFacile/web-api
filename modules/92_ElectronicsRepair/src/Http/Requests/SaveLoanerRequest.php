<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\DeviceCondition;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Create or change a courtesy device of the fleet.
 */
final class SaveLoanerRequest extends FormRequest
{
    use RepairRules;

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
            'label' => ['required', 'string', 'max:80'],
            'device_type' => ['nullable', Rule::in(DeviceType::values())],
            'imei_or_serial' => ['required', 'string', 'max:40', $this->uniqueInTenant('erepair_loaner_devices', 'imei_or_serial', $this->route('id'))],
            'condition' => ['nullable', Rule::in(DeviceCondition::values())],
            'deposit_amount' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'is_active' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
