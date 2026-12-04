<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\AvailabilityStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\JurisdictionProfile;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Create or change a security guard.
 */
final class SaveGuardRequest extends FormRequest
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
            'badge_number' => [$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_security_guards', 'badge_number')],
            'full_name' => [$this->requiredOnCreate(), 'string', 'max:160'],
            'qualification' => [$this->requiredOnCreate(), Rule::enum(QualificationType::class)],
            'jurisdiction_profile' => [$this->requiredOnCreate(), Rule::enum(JurisdictionProfile::class)],
            'user_id' => ['nullable', 'uuid'],
            'employee_id' => ['nullable', 'uuid'],
            'weapon_serial' => ['nullable', 'string', 'max:60'],
            'weapon_caliber' => ['nullable', 'string', 'max:20'],
            'radio_terminal_id' => ['nullable', 'string', 'max:40'],
            'availability_status' => ['sometimes', Rule::enum(AvailabilityStatus::class)],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
