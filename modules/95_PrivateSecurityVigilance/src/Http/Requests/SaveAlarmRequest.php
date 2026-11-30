<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmOutcome;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmType;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Receive or change an alarm intervention report.
 */
final class SaveAlarmRequest extends FormRequest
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
            'customer_id' => ['nullable', 'uuid', $this->contactInTenant(), 'required_without:site_id'],
            'site_id' => ['nullable', 'uuid', $this->inTenant('psv_sites')],
            'vigilance_contract_id' => ['nullable', 'uuid', $this->inTenant('psv_vigilance_contracts')],
            'guard_shift_schedule_id' => ['nullable', 'uuid', $this->inTenant('psv_guard_shift_schedules')],
            'assigned_guard_id' => ['nullable', 'uuid', $this->inTenant('psv_security_guards')],
            'alarm_zone' => ['nullable', 'string', 'max:80'],
            'alarm_type' => [$this->requiredOnCreate(), Rule::enum(AlarmType::class)],
            'alarm_received_at' => [$this->requiredOnCreate(), 'date'],
            'guard_dispatched_at' => ['nullable', 'date', 'after_or_equal:alarm_received_at'],
            'outcome' => ['nullable', Rule::enum(AlarmOutcome::class)],
            'police_notified' => ['sometimes', 'boolean'],
            'police_case_number' => ['nullable', 'string', 'max:60'],
            'findings_summary' => ['nullable', 'string', 'max:8000'],
            'photo_attachments' => ['nullable', 'array', 'max:20'],
            'photo_attachments.*.path' => ['required', 'string', 'max:255'],
            'photo_attachments.*.caption' => ['nullable', 'string', 'max:160'],
        ];
    }
}
