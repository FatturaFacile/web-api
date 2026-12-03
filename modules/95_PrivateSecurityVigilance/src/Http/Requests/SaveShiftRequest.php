<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Create or change a shift.
 */
final class SaveShiftRequest extends FormRequest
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
            'security_guard_id' => [$this->requiredOnCreate(), 'uuid', $this->inTenant('psv_security_guards')],
            'site_id' => ['nullable', 'uuid', $this->inTenant('psv_sites')],
            'patrol_tour_id' => ['nullable', 'uuid', $this->inTenant('psv_patrol_tours')],
            'vehicle_code' => ['nullable', 'string', 'max:40'],
            'service_type' => [$this->requiredOnCreate(), Rule::enum(ServiceType::class)],
            'scheduled_start_at' => [$this->requiredOnCreate(), 'date'],
            'scheduled_end_at' => [$this->requiredOnCreate(), 'date', 'after:scheduled_start_at'],
            'requires_armed_guard' => ['sometimes', 'boolean'],
            'handover_notes' => ['nullable', 'string', 'max:4000'],
        ];
    }
}
