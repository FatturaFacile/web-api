<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Anonymous answers of the ANVUR survey (never linked to a student).
 *
 * @property string $course_module_id
 * @property string $academic_year
 * @property array $answers
 */
final class AnvurSurveyResponse extends BaseEnterpriseModel
{
    protected $table = 'uni_anvur_survey_responses';

    protected function casts(): array
    {
        return [
            'answers' => 'array',
        ];
    }
}
