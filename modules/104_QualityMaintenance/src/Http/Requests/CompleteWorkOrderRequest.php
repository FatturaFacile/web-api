<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Completion data of a work order: costs, downtime override, failure analysis and the meter at completion.
 */
final class CompleteWorkOrderRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'downtime_hours' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:99999999'],
            'labor_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'parts_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'external_service_cost' => ['sometimes', 'numeric', 'min:0', 'max:999999999999'],
            'capitalize_as_upgrade' => ['sometimes', 'boolean'],
            'condition_after_maintenance' => ['sometimes', 'string', 'max:40'],
            'resolution_notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'cause' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'remedy' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'failure_code' => ['sometimes', 'nullable', 'string', 'max:60'],
            'meter_reading' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999999'],
        ];
    }
}
