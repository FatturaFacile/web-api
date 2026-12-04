<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Fleet\Fiscal\Enums\UsageClassification;

/**
 * Assigns a vehicle to an employee (or to an external driver) from a date.
 */
final class AssignVehicleRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'employee_id' => ['nullable', 'uuid', $this->ownRow('hr_employees')],
            'driver_label' => ['nullable', 'string', 'max:120', 'required_without:employee_id'],
            'effective_date' => ['required', 'date_format:Y-m-d'],
            'usage_classification' => ['required', Rule::in(UsageClassification::values())],
            'employee_monthly_withholding_gross' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'],
            'odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
