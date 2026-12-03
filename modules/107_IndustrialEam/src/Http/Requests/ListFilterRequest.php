<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\CriticalityClass;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\SpareHealth;
use Modules\IndustrialEam\Domain\Enums\TriggerType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;

/**
 * Filters and paging of the list endpoints (assets, plans, work orders, spares, register).
 */
final class ListFilterRequest extends FormRequest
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
            'q' => ['nullable', 'string', 'max:120'],
            'status' => ['nullable', Rule::in(array_merge(AssetStatus::values(), WorkOrderStatus::values()))],
            'criticality_class' => ['nullable', Rule::in(CriticalityClass::values())],
            'hierarchy_level' => ['nullable', Rule::in(HierarchyLevel::values())],
            'parent_asset_id' => ['nullable', 'uuid'],
            'jurisdiction' => ['nullable', Rule::in(Jurisdiction::values())],
            'asset_id' => ['nullable', 'uuid'],
            'trigger_type' => ['nullable', Rule::in(TriggerType::values())],
            'is_active' => ['nullable', 'boolean'],
            'overdue' => ['nullable', 'boolean'],
            'maintenance_type' => ['nullable', Rule::in(MaintenanceType::values())],
            'priority' => ['nullable', Rule::in(WorkOrderPriority::values())],
            'assigned_technician_id' => ['nullable', 'uuid'],
            'health' => ['nullable', Rule::in(SpareHealth::values())],
            'only_low' => ['nullable', 'boolean'],
            'outcome' => ['nullable', Rule::in(InspectionOutcome::values())],
            'days' => ['nullable', 'integer', 'min:1', 'max:3650'],
            'from' => ['nullable', 'date_format:Y-m-d'],
            'to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:from'],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
