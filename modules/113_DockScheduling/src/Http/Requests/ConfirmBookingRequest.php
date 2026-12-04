<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;

final class ConfirmBookingRequest extends FormRequest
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
            'slot_start' => ['required', 'date'],
            'dock_id' => ['nullable', 'uuid'],
            'tractor_plate' => ['required', 'string', 'max:20'],
            'trailer_plate' => ['nullable', 'string', 'max:20'],
            'driver_name' => ['required', 'string', 'max:120'],
            'driver_phone' => ['required', 'string', 'max:40'],
            'driver_email' => ['nullable', 'email', 'max:160'],
            'driver_language' => ['required', Rule::in(DriverLanguage::values())],
            'carrier_company_name' => ['nullable', 'string', 'max:160'],
            'locale' => ['nullable', Rule::in(DriverLanguage::values())],
        ];
    }
}
