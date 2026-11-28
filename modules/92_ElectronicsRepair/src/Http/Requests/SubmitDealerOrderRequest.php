<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ElectronicsRepair\Domain\Enums\DealerServiceType;

/**
 * Submit a Level 3 board repair of a partner shop.
 */
final class SubmitDealerOrderRequest extends FormRequest
{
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
            'service_type' => ['required', Rule::in(DealerServiceType::values())],
            'device_label' => ['required', 'string', 'max:160'],
            'serial_or_imei' => ['nullable', 'string', 'max:40'],
            'fault_description' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
