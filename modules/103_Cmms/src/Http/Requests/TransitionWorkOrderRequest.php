<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;

/** Move a work order to another status. */
final class TransitionWorkOrderRequest extends FormRequest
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
            'to' => ['required', Rule::in(WorkOrderStatus::values())],
            'notes' => ['nullable', 'string', 'max:5000'],
            'root_cause' => ['nullable', 'string', 'max:5000'],
            'resolution_notes' => ['nullable', 'string', 'max:10000'],
            'failure_mode' => ['nullable', 'string', 'max:255'],
            'restored_at' => ['nullable', 'date'],
        ];
    }
}
