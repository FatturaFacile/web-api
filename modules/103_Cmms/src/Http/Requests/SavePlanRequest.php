<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\TaskType;
use Modules\Cmms\Domain\Enums\TimeUnit;
use Modules\Cmms\Domain\Enums\TriggerType;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;

/** Create or change a preventive maintenance plan with its checklist and parts. */
final class SavePlanRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $id = $this->route('id');

        return [
            'code' => [$required, 'string', 'max:60', Rule::unique('cmms_maintenance_plans', 'code')->where('tenant_id', $tenantId)->ignore($id)],
            'name' => [$required, 'string', 'max:200'],
            'description' => ['nullable', 'string', 'max:5000'],
            'asset_id' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
            'trigger_type' => [$required, Rule::in(TriggerType::values())],
            'time_interval' => ['nullable', 'integer', 'min:1', 'max:3650'],
            'time_unit' => ['nullable', Rule::in(TimeUnit::values())],
            'usage_interval' => ['nullable', 'numeric', 'gt:0'],
            'advance_notice_days' => ['sometimes', 'integer', 'min:0', 'max:365'],
            'tolerance_days' => ['sometimes', 'integer', 'min:0', 'max:365'],
            'estimated_duration_minutes' => ['sometimes', 'integer', 'min:1', 'max:100000'],
            'required_skills' => ['nullable', 'array', 'max:50'],
            'required_skills.*' => ['string', 'max:120'],
            'safety_instructions' => ['nullable', 'string', 'max:5000'],
            'loto_procedure' => ['nullable', 'string', 'max:5000'],
            'priority' => ['sometimes', Rule::in(WorkOrderPriority::values())],
            'is_active' => ['sometimes', 'boolean'],
            'start_date' => ['nullable', 'date'],
            'tasks' => ['sometimes', 'array', 'max:200'],
            'tasks.*.title' => ['required', 'string', 'max:255'],
            'tasks.*.description' => ['nullable', 'string', 'max:2000'],
            'tasks.*.task_type' => ['required', Rule::in(TaskType::values())],
            'tasks.*.unit' => ['nullable', 'string', 'max:30'],
            'tasks.*.min_value' => ['nullable', 'numeric'],
            'tasks.*.max_value' => ['nullable', 'numeric', 'gte:tasks.*.min_value'],
            'tasks.*.is_required' => ['sometimes', 'boolean'],
            'parts' => ['sometimes', 'array', 'max:200'],
            'parts.*.product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'parts.*.quantity' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
