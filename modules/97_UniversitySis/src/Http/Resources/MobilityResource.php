<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\MobilityAgreement;

/**
 * An Erasmus+ / SEMP learning agreement.
 *
 * @mixin MobilityAgreement
 */
final class MobilityResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'student_career_id' => $this->student_career_id,
            'programme' => $this->programme->value,
            'host_institution_name' => $this->host_institution_name,
            'host_country' => $this->host_country,
            'academic_year' => $this->academic_year,
            'semester' => $this->semester,
            'status' => $this->status->value,
            'ola_learning_agreement_json' => $this->ola_learning_agreement_json,
            'tor_transcript_json' => $this->tor_transcript_json,
            'ects_grade_conversion_table_json' => $this->ects_grade_conversion_table_json,
            'rejection_reason' => $this->rejection_reason,
        ];
    }
}
