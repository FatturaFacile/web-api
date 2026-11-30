<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmOutcome;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Close an alarm intervention with the outcome and the evidence.
 */
final class CloseAlarmRequest extends FormRequest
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
            'outcome' => ['required', Rule::enum(AlarmOutcome::class)],
            'intervention_closed_at' => ['nullable', 'date'],
            'police_notified' => ['sometimes', 'boolean'],
            'police_case_number' => ['nullable', 'string', 'max:60', 'required_if:police_notified,true'],
            'findings_summary' => ['required', 'string', 'max:8000'],
            'photo_attachments' => ['nullable', 'array', 'max:20'],
            'photo_attachments.*.path' => ['required', 'string', 'max:255'],
            'photo_attachments.*.caption' => ['nullable', 'string', 'max:160'],
        ];
    }
}
