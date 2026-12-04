<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * The employee returns the pool vehicle: the odometer at the return and the damage check.
 */
final class CompletePoolBookingRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'end_odometer_km' => ['required', 'integer', 'min:0', 'max:9999999'],
            'start_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'],
            'damage_check_notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
