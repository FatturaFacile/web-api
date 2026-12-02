<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\AssetLevel;
use Modules\Cmms\Domain\Enums\Criticality;
use Modules\Cmms\Domain\Enums\OperationalStatus;
use Modules\Cmms\Domain\Enums\StockHealth;
use Modules\Cmms\Domain\Enums\TriggerType;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;
use Modules\Cmms\Domain\Enums\WorkOrderType;

/** Query filters and paging of the list endpoints. */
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'search' => ['nullable', 'string', 'max:120'],
            'asset_level' => ['nullable', Rule::in(AssetLevel::values())],
            'operational_status' => ['nullable', Rule::in(OperationalStatus::values())],
            'criticality' => ['nullable', Rule::in(Criticality::values())],
            'parent_id' => ['nullable', 'uuid'],
            'root_id' => ['nullable', 'uuid'],
            'asset_id' => ['nullable', 'uuid'],
            'plan_id' => ['nullable', 'uuid'],
            'product_id' => ['nullable', 'uuid'],
            'trigger_type' => ['nullable', Rule::in(TriggerType::values())],
            'type' => ['nullable', Rule::in(WorkOrderType::values())],
            'status' => ['nullable', 'string', 'max:20'],
            'priority' => ['nullable', Rule::in(WorkOrderPriority::values())],
            'assigned_to_user_id' => ['nullable', 'uuid'],
            'health' => ['nullable', Rule::in(StockHealth::values())],
            'is_critical' => ['nullable', 'boolean'],
            'is_active' => ['nullable', 'boolean'],
            'overdue' => ['nullable', 'boolean'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
