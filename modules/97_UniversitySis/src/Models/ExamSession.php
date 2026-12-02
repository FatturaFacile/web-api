<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\UniversitySis\Domain\Enums\ExamSessionStatus;

/**
 * Exam session (appello) of a course with its commission and the FEQ sealed minutes.
 *
 * @property string $course_module_id
 * @property string $academic_year
 * @property string $session_name
 * @property CarbonInterface $exam_date
 * @property ?string $room
 * @property ?string $commission_president_id
 * @property ?array $commission_members_json
 * @property ExamSessionStatus $status
 * @property ?int $decision_window_days
 * @property ?CarbonInterface $grades_published_at
 * @property ?string $feq_signature_hash
 * @property ?CarbonInterface $feq_signed_at
 * @property ?array $feq_signer_certificate_meta
 */
final class ExamSession extends BaseEnterpriseModel
{
    protected $table = 'uni_exam_sessions';

    protected function casts(): array
    {
        return [
            'exam_date' => 'datetime',
            'commission_members_json' => 'array',
            'status' => ExamSessionStatus::class,
            'decision_window_days' => 'integer',
            'grades_published_at' => 'datetime',
            'feq_signed_at' => 'datetime',
            'feq_signer_certificate_meta' => 'array',
        ];
    }

    /**
     * @return BelongsTo<CourseModule, $this>
     */
    public function course(): BelongsTo
    {
        return $this->belongsTo(CourseModule::class, 'course_module_id');
    }
}
