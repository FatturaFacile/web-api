<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Save the stages of the pre-purchase examination entered so far (any subset; completeness is checked when the report is signed).
 */
final class SavePpeRequest extends FormRequest
{
    use EquineRules;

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
            'buyer_name' => ['nullable', 'string', 'max:160'],
            'buyer_contact_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'insurance_notes' => ['nullable', 'string', 'max:5000'],
            'stage_1_rest' => ['nullable', 'array'],
            'stage_2_movement' => ['nullable', 'array'],
            'stage_3_flexion' => ['nullable', 'array'],
            'stage_3_flexion.tests' => ['nullable', 'array', 'max:40'],
            'stage_3_flexion.tests.*.limb' => ['required', 'in:LF,RF,LH,RH'],
            'stage_3_flexion.tests.*.test' => ['required', 'string', 'max:40'],
            'stage_3_flexion.tests.*.baseline_aaep' => ['required', 'integer', 'between:0,5'],
            'stage_3_flexion.tests.*.post_flexion_aaep' => ['required', 'integer', 'between:0,5'],
            'stage_4_exercise' => ['nullable', 'array'],
            'stage_4_exercise.mode' => ['nullable', 'in:LUNGE,RIDDEN'],
            'stage_4_exercise.respiratory_noise' => ['nullable', 'boolean'],
            'stage_4_exercise.recovery_heart_rate_bpm' => ['nullable', 'integer', 'between:10,300'],
            'stage_5_radiography' => ['nullable', 'array'],
            'stage_5_radiography.projections' => ['nullable', 'array', 'max:60'],
            'stage_5_radiography.projections.*.code' => ['required', 'string', 'max:60'],
            'stage_5_radiography.projections.*.done' => ['required', 'boolean'],
            'stage_5_radiography.projections.*.finding' => ['nullable', 'string', 'max:2000'],
            'stage_5_radiography.endoscopy' => ['nullable', 'array'],
            'stage_5_radiography.endoscopy.laryngeal_grade' => ['nullable', 'in:I,II,III,IV'],
            'stage_5_radiography.endoscopy.notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
