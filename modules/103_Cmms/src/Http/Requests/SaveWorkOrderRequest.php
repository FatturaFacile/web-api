<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;
use Modules\Cmms\Domain\Enums\WorkOrderType;

/** Create or change a work order. */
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
        $tenantId = app(TenantContext::class)->getTenantId();
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'type' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::in(WorkOrderType::values())],
            'status' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::in(['draft', 'open'])],
            'asset_id' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
            'title' => [$required, 'string', 'max:255'],
            'description' => ['nullable', 'string', 'max:10000'],
            'priority' => ['sometimes', Rule::in(WorkOrderPriority::values())],
            'failure_mode' => ['nullable', 'string', 'max:255'],
            'symptom' => ['nullable', 'string', 'max:5000'],
            'root_cause' => ['nullable', 'string', 'max:5000'],
            'resolution_notes' => ['nullable', 'string', 'max:10000'],
            'failed_at' => ['nullable', 'date'],
            'scheduled_for' => ['nullable', 'date'],
            'due_date' => ['nullable', 'date'],
            'assigned_to_user_id' => ['nullable', 'uuid', 'exists:users,id'],
            'technician_id' => ['nullable', 'uuid', Rule::exists('esm_service_technicians', 'id')->where('tenant_id', $tenantId)],
        ];
    }
}
