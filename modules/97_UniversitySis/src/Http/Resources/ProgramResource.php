<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\DegreeProgram;

/**
 * A degree program with its credit rules, grading scale and graduation formula.
 *
 * @mixin DegreeProgram
 */
final class ProgramResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'level' => $this->level->value,
            'jurisdiction' => $this->jurisdiction->value,
            'ministerial_class' => $this->ministerial_class,
            'sius_federal_code' => $this->sius_federal_code,
            'academic_year_cohort' => $this->academic_year_cohort,
            'required_credits_cfu_ects' => $this->required_credits_cfu_ects,
            'standard_duration_years' => $this->standard_duration_years,
            'degree_scale' => $this->degree_scale->value,
            'graduation_formula' => $this->graduation_formula,
            'credit_rules' => $this->credit_rules,
            'tuition_config' => $this->tuition_config,
            'field_group' => $this->field_group,
            'host_canton' => $this->host_canton,
            'creditor_fiscal_code' => $this->creditor_fiscal_code,
            'creditor_iban' => $this->creditor_iban,
            'is_active' => $this->is_active,
        ];
    }
}
