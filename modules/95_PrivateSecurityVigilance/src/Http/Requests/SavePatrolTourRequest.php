<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\PatrolRecurrence;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Create or change a patrol tour with its ordered checkpoints.
 */
final class SavePatrolTourRequest extends FormRequest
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
            'site_id' => ['nullable', 'uuid', $this->inTenant('psv_sites')],
            'tour_code' => [$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_patrol_tours', 'tour_code')],
            'name' => [$this->requiredOnCreate(), 'string', 'max:160'],
            'route_description' => ['nullable', 'string', 'max:4000'],
            'scheduled_start_time' => [$this->requiredOnCreate(), 'date_format:H:i'],
            'expected_duration_minutes' => ['sometimes', 'integer', 'between:1,1440'],
            'recurrence' => ['sometimes', Rule::enum(PatrolRecurrence::class)],
            'tolerance_minutes' => ['sometimes', 'integer', 'between:0,240'],
            'is_active' => ['sometimes', 'boolean'],
            'checkpoints' => ['sometimes', 'array', 'max:200'],
            'checkpoints.*.id' => ['nullable', 'uuid'],
            'checkpoints.*.sequence_order' => ['required', 'integer', 'min:1', 'distinct'],
            'checkpoints.*.checkpoint_name' => ['required', 'string', 'max:160'],
            'checkpoints.*.nfc_tag_uid' => ['required', 'string', 'max:60', 'distinct:ignore_case'],
            'checkpoints.*.qr_fallback_code' => ['nullable', 'string', 'max:60'],
            'checkpoints.*.latitude' => ['nullable', 'numeric', 'between:-90,90'],
            'checkpoints.*.longitude' => ['nullable', 'numeric', 'between:-180,180'],
            'checkpoints.*.geofence_radius_meters' => ['sometimes', 'integer', 'between:1,5000'],
            'checkpoints.*.expected_offset_minutes' => ['sometimes', 'integer', 'between:0,1440'],
            'checkpoints.*.mandatory_photo' => ['sometimes', 'boolean'],
            'checkpoints.*.instructions' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
