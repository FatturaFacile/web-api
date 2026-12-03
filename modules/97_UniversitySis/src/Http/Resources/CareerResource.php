<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\StudentCareer;

/**
 * A student career with the running averages.
 *
 * @mixin StudentCareer
 */
final class CareerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'matricola_number' => $this->matricola_number,
            'sius_federal_id_ch' => $this->sius_federal_id_ch,
            'contact_id' => $this->contact_id,
            'user_id' => $this->user_id,
            'first_name' => $this->first_name,
            'last_name' => $this->last_name,
            'birth_date' => $this->birth_date?->toDateString(),
            'fiscal_code' => $this->fiscal_code,
            'email' => $this->email,
            'degree_program_id' => $this->degree_program_id,
            'cohort_year' => $this->cohort_year,
            'enrollment_status' => $this->enrollment_status->value,
            'admission_score' => $this->admission_score === null ? null : (float) $this->admission_score,
            'admission_rank' => $this->admission_rank,
            'tax_domicile_country' => $this->tax_domicile_country,
            'swiss_canton_of_origin' => $this->swiss_canton_of_origin,
            'isee_u_value' => $this->isee_u_value === null ? null : (float) $this->isee_u_value,
            'isee_u_protocol_inps' => $this->isee_u_protocol_inps,
            'arithmetic_gpa' => $this->arithmetic_gpa === null ? null : (float) $this->arithmetic_gpa,
            'weighted_gpa' => $this->weighted_gpa === null ? null : (float) $this->weighted_gpa,
            'projected_graduation_base' => $this->projected_graduation_base === null ? null : (float) $this->projected_graduation_base,
            'earned_credits_cfu_ects' => $this->earned_credits_cfu_ects,
        ];
    }
}
