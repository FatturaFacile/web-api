<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Creates or updates a runbook: remediation steps, diagnostic checks, escalation policy and on-call rotation metadata.
 */
final class SaveRunbookRequest extends FormRequest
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
        return [
            'title' => ['required', 'string', 'max:160'],
            'summary' => ['nullable', 'string', 'max:2000'],
            'tenant_id' => ['nullable', 'uuid', Rule::exists('tenants', 'id')],
            'steps' => ['required', 'array', 'min:1', 'max:50'],
            'steps.*.title' => ['required', 'string', 'max:200'],
            'steps.*.detail' => ['nullable', 'string', 'max:4000'],
            'diagnostics' => ['sometimes', 'array', 'max:30'],
            'diagnostics.*.label' => ['required', 'string', 'max:200'],
            'diagnostics.*.command' => ['nullable', 'string', 'max:1000'],
            'escalation' => ['sometimes', 'array', 'max:10'],
            'escalation.*.level' => ['required', 'integer', 'min:1', 'max:10'],
            'escalation.*.contact' => ['required', 'string', 'max:200'],
            'escalation.*.after_minutes' => ['required', 'integer', 'min:0', 'max:10080'],
            'oncall' => ['sometimes', 'array'],
            'oncall.rotation' => ['nullable', 'string', 'max:200'],
            'oncall.timezone' => ['nullable', 'timezone:all'],
            'oncall.handoff' => ['nullable', 'string', 'max:200'],
            'oncall.members' => ['sometimes', 'array', 'max:30'],
            'oncall.members.*.name' => ['required', 'string', 'max:160'],
            'oncall.members.*.contact' => ['nullable', 'string', 'max:200'],
        ];
    }
}
