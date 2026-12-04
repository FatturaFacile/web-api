<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * Calculates the fringe benefit of a month (YYYY-MM) for the assigned vehicles and, optionally, hands it to payroll.
 */
final class CalculateFringeBenefitRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'period' => ['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'legal_entity_id' => ['nullable', 'uuid'],
            'sync_payroll' => ['sometimes', 'boolean'],
        ];
    }
}
