<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;

/**
 * Open a work order by hand, or change the editable fields of an open one.
 */
final class SaveWorkOrderRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'asset_id' => [$required, 'uuid'],
            'plan_id' => ['nullable', 'uuid'],
            'maintenance_type' => [$required, Rule::in(MaintenanceType::values())],
            'priority' => ['nullable', Rule::in(WorkOrderPriority::values())],
            'failure_description' => ['nullable', 'string', 'max:5000'],
            'scheduled_for' => ['nullable', 'date'],
            'assigned_technician_id' => ['nullable', 'uuid'],
            'external_vendor_id' => ['nullable', 'uuid'],
            'requires_loto' => ['nullable', 'boolean'],
        ];
    }
}
