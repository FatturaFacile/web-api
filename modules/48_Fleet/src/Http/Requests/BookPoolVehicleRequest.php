<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * Books a pool vehicle for an employee.
 */
final class BookPoolVehicleRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'vehicle_id' => ['required', 'uuid', $this->ownRow('fleet_vehicles')],
            'employee_id' => ['required', 'uuid', $this->ownRow('hr_employees')],
            'start_datetime' => ['required', 'date'],
            'end_datetime' => ['required', 'date', 'after:start_datetime'],
            'purpose' => ['nullable', 'string', 'max:255'],
        ];
    }
}
