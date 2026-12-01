<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\UniversitySis\Domain\Enums\BookingStatus;
use Modules\UniversitySis\Domain\Enums\StudentDecision;

/**
 * Booking of a student to an exam session with the grade and the student decision.
 *
 * @property string $exam_session_id
 * @property string $student_career_id
 * @property bool $anvur_survey_completed
 * @property BookingStatus $booking_status
 * @property ?string $raw_grade
 * @property ?string $grade_label
 * @property bool $cum_laude
 * @property ?bool $is_passed
 * @property StudentDecision $student_decision
 * @property ?CarbonInterface $decision_deadline_at
 * @property ?CarbonInterface $decided_at
 */
final class ExamBooking extends BaseEnterpriseModel
{
    protected $table = 'uni_exam_bookings';

    protected function casts(): array
    {
        return [
            'anvur_survey_completed' => 'boolean',
            'booking_status' => BookingStatus::class,
            'raw_grade' => 'decimal:2',
            'cum_laude' => 'boolean',
            'is_passed' => 'boolean',
            'student_decision' => StudentDecision::class,
            'decision_deadline_at' => 'datetime',
            'decided_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<ExamSession, $this>
     */
    public function session(): BelongsTo
    {
        return $this->belongsTo(ExamSession::class, 'exam_session_id');
    }

    /**
     * @return BelongsTo<StudentCareer, $this>
     */
    public function career(): BelongsTo
    {
        return $this->belongsTo(StudentCareer::class, 'student_career_id');
    }
}
