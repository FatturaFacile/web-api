<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\TriggerType;

/**
 * Create or update a preventive maintenance plan. The interval fields required depend on the trigger type (checked by the service).
 */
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'asset_id' => [$required, 'uuid'],
            'plan_code' => [$required, 'string', 'max:60', Rule::unique('ieam_preventive_plans', 'plan_code')->where('tenant_id', $tenantId)->ignore($this->route('id'))],
            'title' => [$required, 'string', 'max:200'],
            'description' => ['nullable', 'string', 'max:5000'],
            'trigger_type' => [$required, Rule::in(TriggerType::values())],
            'calendar_interval_days' => ['nullable', 'integer', 'min:1', 'max:36500'],
            'hours_interval' => ['nullable', 'numeric', 'gt:0'],
            'strokes_interval' => ['nullable', 'integer', 'min:1'],
            'iot_metric_key' => ['nullable', 'string', 'max:80'],
            'iot_threshold_value' => ['nullable', 'numeric'],
            'checklist_tasks' => ['nullable', 'array'],
            'checklist_tasks.*.step' => ['nullable', 'integer', 'min:1'],
            'checklist_tasks.*.description' => ['required', 'string', 'max:500'],
            'checklist_tasks.*.mandatory' => ['nullable', 'boolean'],
            'required_spare_parts_kit' => ['nullable', 'array'],
            'required_spare_parts_kit.*.warehouse_item_id' => ['required', 'uuid'],
            'required_spare_parts_kit.*.quantity' => ['required', 'numeric', 'gt:0'],
            'estimated_downtime_minutes' => ['nullable', 'integer', 'min:0', 'max:525600'],
            'requires_loto' => ['nullable', 'boolean'],
            'safety_lockout_procedure_loto' => ['nullable', 'array'],
            'safety_lockout_procedure_loto.template_code' => ['nullable', 'string', 'max:60'],
            'safety_lockout_procedure_loto.steps' => ['nullable', 'array'],
            'safety_lockout_procedure_loto.steps.*.step' => ['required', 'integer', 'min:1'],
            'safety_lockout_procedure_loto.steps.*.text' => ['required', 'string', 'max:500'],
            'safety_lockout_procedure_loto.notes' => ['nullable', 'string', 'max:2000'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
