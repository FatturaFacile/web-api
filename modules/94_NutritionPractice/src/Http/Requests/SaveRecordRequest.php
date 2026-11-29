<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;
use Modules\NutritionPractice\Domain\Enums\BiologicalSex;
use Modules\NutritionPractice\Domain\Enums\PhysiologicalState;
use Modules\NutritionPractice\Domain\Enums\PractitionerCategory;
use Modules\NutritionPractice\Domain\Enums\RecordStatus;
use Modules\NutritionPractice\Http\Requests\Concerns\NutritionRules;

/**
 * Create or change a patient record (the code is unique inside the company; the macro split targets add up to 100 percent).
 */
final class SaveRecordRequest extends FormRequest
{
    use NutritionRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'record_code' => [$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:40', Rule::unique('nutrition_records', 'record_code')->where('tenant_id', $this->tenantId())],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'patient_user_id' => ['nullable', 'uuid', Rule::exists('users', 'id')],
            'patient_name' => [$required, 'string', 'max:160'],
            'biological_sex' => [$required, Rule::enum(BiologicalSex::class)],
            'birth_date' => [$required, 'date', 'before:today', 'after:1900-01-01'],
            'height_cm' => [$required, 'numeric', 'min:40', 'max:250'],
            'activity_level_pal' => ['nullable', 'numeric', 'min:1', 'max:2.5'],
            'clinical_notes' => ['nullable', 'string', 'max:10000'],
            'allergies_intolerances' => ['nullable', 'array', 'max:50'],
            'allergies_intolerances.*' => ['string', 'max:80'],
            'pathological_conditions' => ['nullable', 'array', 'max:50'],
            'pathological_conditions.*' => ['string', 'max:80'],
            'physiological_state' => ['nullable', Rule::enum(PhysiologicalState::class)],
            'target_weight_kg' => ['nullable', 'numeric', 'min:20', 'max:400'],
            'target_kcal' => ['nullable', 'integer', 'min:500', 'max:8000'],
            'macro_split_target' => ['nullable', 'array'],
            'macro_split_target.proteins_pct' => ['required_with:macro_split_target', 'numeric', 'min:0', 'max:100'],
            'macro_split_target.carbs_pct' => ['required_with:macro_split_target', 'numeric', 'min:0', 'max:100'],
            'macro_split_target.fats_pct' => ['required_with:macro_split_target', 'numeric', 'min:0', 'max:100'],
            'practitioner_category' => [$required, Rule::enum(PractitionerCategory::class)],
            'professional_register_number' => ['nullable', 'string', 'max:60'],
            'informed_consent_at' => ['nullable', 'date'],
            'privacy_policy_version' => ['nullable', 'string', 'max:20'],
            'sistema_ts_opt_out' => ['nullable', 'boolean'],
            'status' => ['sometimes', Rule::enum(RecordStatus::class)],
        ];
    }

    public function after(): array
    {
        return [
            function (Validator $validator): void {
                $split = $this->input('macro_split_target');

                if (is_array($split) && abs(array_sum(array_map('floatval', array_intersect_key($split, array_flip(['proteins_pct', 'carbs_pct', 'fats_pct'])))) - 100) > 0.5) {
                    $validator->errors()->add('macro_split_target', (string) __('nutrition_practice.errors.macro_split_not_100'));
                }
            },
        ];
    }
}
