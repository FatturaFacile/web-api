<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;

/**
 * Directed edge of the prerequisite matrix: the course cannot be examined before the prerequisite course is passed or attended.
 *
 * @property string $degree_program_id
 * @property string $course_module_id
 * @property string $prerequisite_course_module_id
 * @property PrerequisiteRule $rule_type
 */
final class ExamPrerequisite extends BaseEnterpriseModel
{
    protected $table = 'uni_exam_prerequisites';

    protected function casts(): array
    {
        return [
            'rule_type' => PrerequisiteRule::class,
        ];
    }
}
