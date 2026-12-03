<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Assign a work order to a user and / or a field service technician and schedule it. */
final class AssignWorkOrderRequest extends FormRequest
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
            'assigned_to_user_id' => ['nullable', 'uuid', 'exists:users,id'],
            'technician_id' => ['nullable', 'uuid', Rule::exists('esm_service_technicians', 'id')->where('tenant_id', $tenantId)],
            'scheduled_for' => ['nullable', 'date'],
        ];
    }
}
