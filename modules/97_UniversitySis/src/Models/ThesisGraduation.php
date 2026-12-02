<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\UniversitySis\Domain\Enums\ThesisStatus;

/**
 * Thesis and graduation session of a student with the starting base, the commission bonus and the final grade.
 *
 * @property string $student_career_id
 * @property string $thesis_title
 * @property ?string $supervisor_teacher_id
 * @property ?string $co_supervisor_name
 * @property ThesisStatus $status
 * @property ?string $plagiarism_similarity_score
 * @property ?CarbonInterface $plagiarism_checked_at
 * @property ?string $pdfa_file_path
 * @property ?string $pdfa_sha256
 * @property ?CarbonInterface $supervisor_approved_at
 * @property ?CarbonInterface $graduation_session_date
 * @property ?string $starting_weighted_base_110
 * @property ?string $commission_bonus_points
 * @property bool $commission_laude
 * @property ?string $final_grade_display
 * @property ?string $final_grade_numeric
 * @property ?string $virtual_stamp_duty_auth
 * @property ?CarbonInterface $minutes_closed_at
 */
final class ThesisGraduation extends BaseEnterpriseModel
{
    protected $table = 'uni_thesis_graduations';

    protected function casts(): array
    {
        return [
            'status' => ThesisStatus::class,
            'plagiarism_similarity_score' => 'decimal:2',
            'plagiarism_checked_at' => 'datetime',
            'supervisor_approved_at' => 'datetime',
            'graduation_session_date' => 'date',
            'starting_weighted_base_110' => 'decimal:2',
            'commission_bonus_points' => 'decimal:2',
            'commission_laude' => 'boolean',
            'final_grade_numeric' => 'decimal:2',
            'minutes_closed_at' => 'datetime',
        ];
    }
}
