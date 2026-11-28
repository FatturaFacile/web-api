<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Add a TAC of the shop to the model catalogue.
 */
final class SaveTacRequest extends FormRequest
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
            'tac' => ['required', 'string', 'size:8', 'regex:/^\d{8}$/', $this->uniqueInTenant('erepair_tac_models', 'tac')],
            'brand' => ['required', 'string', 'max:60'],
            'model' => ['required', 'string', 'max:120'],
            'device_type' => ['nullable', Rule::in(DeviceType::values())],
        ];
    }
}
