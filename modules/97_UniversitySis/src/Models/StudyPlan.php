<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\UniversitySis\Domain\Enums\StudyPlanStatus;

/**
 * Individual study plan of a student for an academic year with its validation diagnostics.
 *
 * @property string $student_career_id
 * @property string $academic_year
 * @property StudyPlanStatus $status
 * @property ?string $curriculum
 * @property array $selected_course_ids
 * @property int $total_credits
 * @property ?array $validation_diagnostics
 * @property ?CarbonInterface $submitted_at
 * @property ?CarbonInterface $decided_at
 * @property ?string $decided_by
 * @property ?string $rejection_reason
 */
final class StudyPlan extends BaseEnterpriseModel
{
    protected $table = 'uni_study_plans';

    protected function casts(): array
    {
        return [
            'status' => StudyPlanStatus::class,
            'selected_course_ids' => 'array',
            'total_credits' => 'integer',
            'validation_diagnostics' => 'array',
            'submitted_at' => 'datetime',
            'decided_at' => 'datetime',
        ];
    }
}
