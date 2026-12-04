<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * The employee takes the pool vehicle: the odometer at the start and the damage check.
 */
final class StartPoolBookingRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'start_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'],
            'damage_check_notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
