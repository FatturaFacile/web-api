<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Completion record of the anonymous ANVUR teaching evaluation survey of a course.
 *
 * @property string $student_career_id
 * @property string $course_module_id
 * @property string $academic_year
 * @property CarbonInterface $completed_at
 */
final class AnvurSurvey extends BaseEnterpriseModel
{
    protected $table = 'uni_anvur_surveys';

    protected function casts(): array
    {
        return [
            'completed_at' => 'datetime',
        ];
    }
}
