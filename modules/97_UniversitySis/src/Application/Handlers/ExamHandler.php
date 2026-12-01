<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Queries\ValidateExamBookingEligibilityQuery;
use Modules\UniversitySis\Application\Queries\ValidateExamBookingEligibilityQueryHandler;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\BookingStatus;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\ExamSessionStatus;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Enums\StudentDecision;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\GradePolicy;
use Modules\UniversitySis\Models\AnvurSurvey;
use Modules\UniversitySis\Models\AnvurSurveyResponse;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\ExamBooking;
use Modules\UniversitySis\Models\ExamSession;
use Modules\UniversitySis\Models\StudentCareer;

/**
 * Exam sessions (appelli): the teacher creates the session and its commission, students book it once the four eligibility conditions hold, the teacher
 * enters and publishes the grades, and the student accepts or rejects a passing grade within the window (the silence of the student is the consent when
 * the window ends). The digital minutes are closed by the MinutesHandler.
 */
final class ExamHandler
{
    private const array BOOKING_CAREER_STATUSES = [EnrollmentStatus::ActiveInCourse, EnrollmentStatus::OutOfCourse, EnrollmentStatus::Repeating];

    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly ValidateExamBookingEligibilityQueryHandler $eligibility,
        private readonly TranscriptService $transcript,
        private readonly GradePolicy $grades,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function createSession(array $data, ?string $userId): ExamSession
    {
        $this->queries->course((string) $data['course_module_id']);

        return ExamSession::query()->create($this->attributes($data) + ['status' => ExamSessionStatus::OpenBooking, 'created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateSession(string $id, array $data, ?string $userId): ExamSession
    {
        $session = $this->queries->session($id);

        if (! in_array($session->status, [ExamSessionStatus::OpenBooking, ExamSessionStatus::ClosedBooking], true)) {
            throw UniversitySisException::because('session_locked');
        }

        $session->update($this->attributes($data) + ['updated_by' => $userId]);

        return $session->refresh();
    }

    public function deleteSession(string $id): void
    {
        $session = $this->queries->session($id);

        if (ExamBooking::query()->where('exam_session_id', $id)->exists()) {
            throw UniversitySisException::because('session_has_bookings');
        }

        $session->delete();
    }

    public function closeBooking(string $id): ExamSession
    {
        $session = $this->queries->session($id);

        if ($session->status !== ExamSessionStatus::OpenBooking) {
            throw UniversitySisException::because('session_locked');
        }

        $session->forceFill(['status' => ExamSessionStatus::ClosedBooking])->save();

        return $session->refresh();
    }

    /**
     * @return Collection<int, ExamBooking>
     */
    public function bookings(string $sessionId): Collection
    {
        $this->queries->session($sessionId);

        return ExamBooking::query()->with('career')->where('exam_session_id', $sessionId)->get()
            ->sortBy(static fn (ExamBooking $b): string => mb_strtolower((string) $b->career?->last_name.' '.(string) $b->career?->first_name))->values();
    }

    /**
     * @return Collection<int, ExamBooking>
     */
    public function bookingsOfCareer(string $careerId): Collection
    {
        return ExamBooking::query()->with('session.course')->where('student_career_id', $careerId)->orderByDesc('created_at')->get();
    }

    /**
     * The sessions a student can see in the booking board: the open ones of the courses of the program, each with the live eligibility checks.
     *
     * @return list<array{session: ExamSession, eligibility: array<string, mixed>, booking: ExamBooking|null}>
     */
    public function board(string $careerId): array
    {
        $career = $this->queries->career($careerId);
        $courseIds = CourseModule::query()->where('degree_program_id', $career->degree_program_id)->pluck('id')->all();
        $sessions = ExamSession::query()->with('course')->whereIn('course_module_id', $courseIds)->where('status', ExamSessionStatus::OpenBooking->value)->orderBy('exam_date')->get();
        $bookings = ExamBooking::query()->where('student_career_id', $career->id)->whereIn('exam_session_id', $sessions->pluck('id'))->get()->keyBy('exam_session_id');
        $passed = $this->transcript->passedCourseIds($career->id);
        $board = [];

        foreach ($sessions as $session) {
            $check = isset($passed[$session->course_module_id])
                ? ['eligible' => false, 'checks' => [], 'already_passed' => true]
                : $this->eligibility->handle(new ValidateExamBookingEligibilityQuery($career->id, $session->id)) + ['already_passed' => false];
            $board[] = ['session' => $session, 'eligibility' => $check, 'booking' => $bookings->get($session->id)];
        }

        return $board;
    }

    /**
     * @throws UniversitySisException booking_not_eligible with the checks in the context
     */
    public function book(string $sessionId, string $careerId, ?string $userId): ExamBooking
    {
        return DB::transaction(function () use ($sessionId, $careerId, $userId): ExamBooking {
            $session = $this->queries->session($sessionId);
            $career = $this->queries->career($careerId);

            if ($session->status !== ExamSessionStatus::OpenBooking) {
                throw UniversitySisException::because('session_booking_closed');
            }

            if (! in_array($career->enrollment_status, self::BOOKING_CAREER_STATUSES, true)) {
                throw UniversitySisException::because('career_not_active');
            }

            if (isset($this->transcript->passedCourseIds($career->id)[$session->course_module_id])) {
                throw UniversitySisException::because('course_already_passed');
            }

            if (ExamBooking::query()->where('exam_session_id', $session->id)->where('student_career_id', $career->id)->where('booking_status', '!=', BookingStatus::Cancelled->value)->exists()) {
                throw UniversitySisException::because('already_booked');
            }

            $result = $this->eligibility->handle(new ValidateExamBookingEligibilityQuery($career->id, $session->id));

            if (! $result['eligible']) {
                throw UniversitySisException::because('booking_not_eligible', ['checks' => $result['checks']]);
            }

            $cancelled = ExamBooking::query()->where('exam_session_id', $session->id)->where('student_career_id', $career->id)->first();
            $values = ['anvur_survey_completed' => true, 'booking_status' => BookingStatus::Booked, 'raw_grade' => null, 'grade_label' => null, 'cum_laude' => false, 'is_passed' => null, 'student_decision' => StudentDecision::Pending, 'decision_deadline_at' => null, 'decided_at' => null];

            if ($cancelled !== null) {
                $cancelled->forceFill($values)->save();

                return $cancelled->refresh();
            }

            return ExamBooking::query()->create($values + ['exam_session_id' => $session->id, 'student_career_id' => $career->id, 'created_by' => $userId]);
        });
    }

    public function cancel(string $bookingId): ExamBooking
    {
        $booking = $this->queries->booking($bookingId);
        $session = $this->queries->session($booking->exam_session_id);

        if ($booking->booking_status !== BookingStatus::Booked || $session->status !== ExamSessionStatus::OpenBooking) {
            throw UniversitySisException::because('booking_locked');
        }

        $booking->forceFill(['booking_status' => BookingStatus::Cancelled])->save();

        return $booking->refresh();
    }

    /**
     * Enters the grades of the session (before publication). A null grade records the student as absent.
     *
     * @param  list<array{booking_id: string, grade: float|int|string|null, cum_laude?: bool}>  $entries
     * @return Collection<int, ExamBooking>
     */
    public function enterGrades(string $sessionId, array $entries): Collection
    {
        return DB::transaction(function () use ($sessionId, $entries): Collection {
            $session = $this->queries->session($sessionId);

            if (! in_array($session->status, [ExamSessionStatus::OpenBooking, ExamSessionStatus::ClosedBooking], true)) {
                throw UniversitySisException::because('grades_already_published');
            }

            $scale = $this->scaleOf($session);
            $updated = new Collection;

            foreach ($entries as $entry) {
                $booking = $this->queries->booking($entry['booking_id']);

                if ($booking->exam_session_id !== $session->id || $booking->booking_status === BookingStatus::Cancelled) {
                    throw UniversitySisException::because('booking_not_in_session');
                }

                if ($entry['grade'] === null || $entry['grade'] === '') {
                    $booking->forceFill(['raw_grade' => null, 'grade_label' => null, 'cum_laude' => false, 'is_passed' => false, 'booking_status' => BookingStatus::Graded])->save();
                } else {
                    $grade = (float) $entry['grade'];
                    $laude = (bool) ($entry['cum_laude'] ?? false);
                    $this->grades->assertValid($scale, $grade, $laude);
                    $booking->forceFill([
                        'raw_grade' => $grade,
                        'grade_label' => $this->grades->display($scale, $grade, $laude),
                        'cum_laude' => $laude,
                        'is_passed' => $this->grades->passes($scale, $grade),
                        'booking_status' => BookingStatus::Graded,
                    ])->save();
                }

                $updated->push($booking->refresh());
            }

            return $updated;
        });
    }

    /**
     * Publishes the grades: the passing ones wait for the decision of the student until the window ends; failed and absent bookings are final.
     */
    public function publishGrades(string $sessionId): ExamSession
    {
        return DB::transaction(function () use ($sessionId): ExamSession {
            $session = $this->queries->session($sessionId);

            if (! in_array($session->status, [ExamSessionStatus::OpenBooking, ExamSessionStatus::ClosedBooking], true)) {
                throw UniversitySisException::because('grades_already_published');
            }

            $bookings = ExamBooking::query()->where('exam_session_id', $session->id)->where('booking_status', '!=', BookingStatus::Cancelled->value)->get();

            if ($bookings->contains(static fn (ExamBooking $b): bool => $b->booking_status === BookingStatus::Booked)) {
                throw UniversitySisException::because('grades_missing');
            }

            $window = $session->decision_window_days ?? (int) config('university_sis.decision_window_days', 7);
            $deadline = now()->addDays($window);

            foreach ($bookings as $booking) {
                if ($booking->is_passed === true) {
                    $booking->forceFill(['student_decision' => StudentDecision::Pending, 'decision_deadline_at' => $deadline])->save();
                } else {
                    $booking->forceFill(['student_decision' => StudentDecision::Accepted, 'booking_status' => BookingStatus::Closed, 'decision_deadline_at' => null, 'decided_at' => now()])->save();
                }
            }

            $session->forceFill(['status' => ExamSessionStatus::GradesPublished, 'grades_published_at' => now()])->save();

            return $session->refresh();
        });
    }

    /**
     * The student accepts or rejects a published passing grade; a rejected grade is not recorded and the student can book again.
     */
    public function decide(string $bookingId, StudentDecision $decision): ExamBooking
    {
        if (! in_array($decision, [StudentDecision::Accepted, StudentDecision::Rejected], true)) {
            throw UniversitySisException::because('invalid_decision');
        }

        return DB::transaction(function () use ($bookingId, $decision): ExamBooking {
            $booking = $this->queries->booking($bookingId);
            $session = $this->queries->session($booking->exam_session_id);

            if ($session->status !== ExamSessionStatus::GradesPublished || $booking->is_passed !== true || $booking->student_decision !== StudentDecision::Pending) {
                throw UniversitySisException::because('decision_not_allowed');
            }

            if ($booking->decision_deadline_at !== null && $booking->decision_deadline_at->isPast()) {
                throw UniversitySisException::because('decision_window_closed');
            }

            $booking->forceFill(['student_decision' => $decision, 'decided_at' => now()])->save();

            return $booking->refresh();
        });
    }

    /**
     * Silent consent: the passing grades whose decision window is over are accepted. Returns how many were accepted.
     */
    public function applySilentConsent(string $sessionId, ?CarbonImmutable $now = null): int
    {
        $this->queries->session($sessionId);

        return ExamBooking::query()->where('exam_session_id', $sessionId)->where('student_decision', StudentDecision::Pending->value)->where('is_passed', true)
            ->where('decision_deadline_at', '<', ($now ?? CarbonImmutable::now())->toDateTimeString())
            ->update(['student_decision' => StudentDecision::AutoAcceptedSilentConsent->value, 'decided_at' => ($now ?? CarbonImmutable::now())->toDateTimeString()]);
    }

    /**
     * Completes the anonymous ANVUR teaching evaluation of a course: the completion is stored with the student (it unlocks the booking), the answers are
     * stored without any link to the student.
     *
     * @param  array<string, mixed>  $answers
     */
    public function completeSurvey(string $careerId, string $courseId, string $academicYear, array $answers): AnvurSurvey
    {
        return DB::transaction(function () use ($careerId, $courseId, $academicYear, $answers): AnvurSurvey {
            $career = $this->queries->career($careerId);
            $course = $this->queries->course($courseId);

            if ($course->degree_program_id !== $career->degree_program_id) {
                throw UniversitySisException::because('course_other_program', ['code' => $course->code]);
            }

            if (AnvurSurvey::query()->where('student_career_id', $career->id)->where('course_module_id', $course->id)->where('academic_year', $academicYear)->exists()) {
                throw UniversitySisException::because('survey_already_completed');
            }

            AnvurSurveyResponse::query()->create(['course_module_id' => $course->id, 'academic_year' => $academicYear, 'answers' => $answers]);

            return AnvurSurvey::query()->create(['student_career_id' => $career->id, 'course_module_id' => $course->id, 'academic_year' => $academicYear, 'completed_at' => now()]);
        });
    }

    public function careerOf(ExamBooking $booking): StudentCareer
    {
        return $this->queries->career($booking->student_career_id);
    }

    private function scaleOf(ExamSession $session): GradeScale
    {
        return $this->queries->program($this->queries->course($session->course_module_id)->degree_program_id)->degree_scale;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $values = array_intersect_key($data, array_flip(['course_module_id', 'academic_year', 'session_name', 'exam_date', 'room', 'commission_president_id', 'decision_window_days']));

        if (array_key_exists('commission_members', $data)) {
            $values['commission_members_json'] = $data['commission_members'];
        }

        return $values;
    }
}
