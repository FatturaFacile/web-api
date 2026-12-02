<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversitySis\Domain\Enums\DegreeLevel;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;

/**
 * Create (POST) or change (PUT) a degree program.
 */
final class SaveProgramRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'code' => [$required, 'string', 'max:40'],
            'name' => [$required, 'string', 'max:160'],
            'level' => [$required, Rule::enum(DegreeLevel::class)],
            'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)],
            'ministerial_class' => ['nullable', 'string', 'max:20'],
            'sius_federal_code' => ['nullable', 'string', 'max:30'],
            'academic_year_cohort' => [$required, 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'required_credits_cfu_ects' => [$required, 'integer', 'between:1,600'],
            'standard_duration_years' => ['sometimes', 'integer', 'between:1,8'],
            'degree_scale' => [$required, Rule::enum(GradeScale::class)],
            'graduation_formula' => ['nullable', 'array'],
            'graduation_formula.worst_cfu_drop' => ['nullable', 'integer', 'min:0', 'max:60'],
            'graduation_formula.in_course_bonus' => ['nullable', 'numeric', 'min:0', 'max:10'],
            'graduation_formula.honors_bonus_per_laude' => ['nullable', 'numeric', 'min:0', 'max:5'],
            'graduation_formula.honors_bonus_cap' => ['nullable', 'numeric', 'min:0', 'max:10'],
            'graduation_formula.thesis_weight_ch' => ['nullable', 'numeric', 'min:0', 'max:1'],
            'graduation_formula.ch_rounding_step' => ['nullable', 'numeric', 'in:0.1,0.25,0.5'],
            'graduation_formula.max_commission_bonus' => ['nullable', 'numeric', 'min:0', 'max:20'],
            'graduation_formula.final_exam_credits' => ['nullable', 'integer', 'min:0', 'max:60'],
            'credit_rules' => ['nullable', 'array', 'max:12'],
            'credit_rules.*.category' => ['required', 'string', 'max:20'],
            'credit_rules.*.min' => ['required', 'integer', 'min:0', 'max:600'],
            'credit_rules.*.max' => ['nullable', 'integer', 'min:0', 'max:600'],
            'tuition_config' => ['nullable', 'array'],
            'field_group' => ['nullable', 'string', 'in:humanities,sciences,engineering,medicine'],
            'host_canton' => ['nullable', 'string', 'size:2'],
            'creditor_fiscal_code' => ['nullable', 'string', 'regex:/^\d{11}$/'],
            'creditor_iban' => ['nullable', 'string', 'max:34'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
