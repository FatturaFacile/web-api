<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\WorkOrderPriority;

/**
 * Opens the field work order of an anomaly; the assignee and the due date are optional.
 */
final class DefectWorkOrderRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'assigned_to' => ['nullable', 'string', 'max:160'],
            'due_date' => ['nullable', 'date'],
            'priority' => ['nullable', Rule::enum(WorkOrderPriority::class)],
        ];
    }
}
