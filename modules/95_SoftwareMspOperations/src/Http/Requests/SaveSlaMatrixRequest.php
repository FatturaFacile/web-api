<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Domain\Enums\PenaltyType;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Create or change an SLA matrix with its four priority tiers.
 */
final class SaveSlaMatrixRequest extends FormRequest
{
    use MspRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->required();

        return [
            'code' => [$required, 'string', 'max:40', Rule::unique('sla_policy_matrices', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'uses_business_hours' => ['nullable', 'boolean'],
            'business_hours_calendar_id' => ['nullable', 'uuid', $this->inTenant('esm_business_hours_calendars')],
            'warning_percent' => ['nullable', 'integer', 'between:1,99'],
            'pause_statuses' => ['nullable', 'array'],
            'pause_statuses.*' => ['string', Rule::in(['pending_customer', 'on_hold'])],
            'penalty_cap_percent' => ['nullable', 'numeric', 'between:0,100'],
            'is_default' => ['nullable', 'boolean'],
            'is_active' => ['nullable', 'boolean'],
            'tiers' => ['required', 'array', 'size:4'],
            'tiers.*.priority' => ['required', Rule::enum(TicketPriority::class), 'distinct'],
            'tiers.*.frt_minutes' => ['required', 'integer', 'min:1', 'max:525600'],
            'tiers.*.resolution_minutes' => ['required', 'integer', 'min:1', 'max:525600', 'gte:tiers.*.frt_minutes'],
            'tiers.*.penalty_type' => ['nullable', Rule::enum(PenaltyType::class)],
            'tiers.*.penalty_value' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
        ];
    }
}
