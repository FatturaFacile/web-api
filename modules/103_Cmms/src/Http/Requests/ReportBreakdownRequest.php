<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;

/** Report a breakdown ("Segnala guasto"): a corrective work order with the failure stamp. */
final class ReportBreakdownRequest extends FormRequest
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
            'asset_id' => ['required', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
            'title' => ['required', 'string', 'max:255'],
            'symptom' => ['nullable', 'string', 'max:5000'],
            'failure_mode' => ['nullable', 'string', 'max:255'],
            'description' => ['nullable', 'string', 'max:10000'],
            'priority' => ['nullable', Rule::in(WorkOrderPriority::values())],
            'failed_at' => ['nullable', 'date', 'before_or_equal:now'],
        ];
    }
}
