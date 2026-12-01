<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\UniversitySis\Domain\Enums\MobilityProgramme;
use Modules\UniversitySis\Domain\Enums\MobilityStatus;

/**
 * Erasmus+ / SEMP learning agreement with the host transcript of records and the ECTS grade conversion table.
 *
 * @property string $student_career_id
 * @property MobilityProgramme $programme
 * @property string $host_institution_name
 * @property string $host_country
 * @property string $academic_year
 * @property int $semester
 * @property MobilityStatus $status
 * @property array $ola_learning_agreement_json
 * @property ?array $tor_transcript_json
 * @property ?array $ects_grade_conversion_table_json
 * @property ?string $rejection_reason
 */
final class MobilityAgreement extends BaseEnterpriseModel
{
    protected $table = 'uni_erasmus_semp_agreements';

    protected function casts(): array
    {
        return [
            'programme' => MobilityProgramme::class,
            'semester' => 'integer',
            'status' => MobilityStatus::class,
            'ola_learning_agreement_json' => 'array',
            'tor_transcript_json' => 'array',
            'ects_grade_conversion_table_json' => 'array',
        ];
    }
}
