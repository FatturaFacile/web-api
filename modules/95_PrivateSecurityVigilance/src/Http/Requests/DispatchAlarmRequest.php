<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Dispatch a guard to an alarm.
 */
final class DispatchAlarmRequest extends FormRequest
{
    use PrivateSecurityRules;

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
            'assigned_guard_id' => ['required', 'uuid', $this->inTenant('psv_security_guards')],
            'guard_dispatched_at' => ['nullable', 'date'],
            'guard_shift_schedule_id' => ['nullable', 'uuid', $this->inTenant('psv_guard_shift_schedules')],
        ];
    }
}
