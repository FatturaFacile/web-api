<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\UniversitySis\Application\Commands\CloseExamMinutesWithTeacherSignatureAndRecomputeGpaCommand;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\BookingStatus;
use Modules\UniversitySis\Domain\Enums\ExamSessionStatus;
use Modules\UniversitySis\Domain\Enums\StudentDecision;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\FeqSealer;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\ExamBooking;
use Modules\UniversitySis\Models\ExamSession;
use Modules\UniversitySis\Models\StudentCareer;

/**
 * Handler of the minutes closing: the commission president signs, the minutes are sealed with a SHA-256 tamper-evident hash, the accepted passing grades
 * are written to the electronic booklets and the averages of every student are recomputed in one transaction.
 */
final class CloseExamMinutesHandler
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly ExamHandler $exams,
        private readonly TranscriptService $transcript,
        private readonly FeqSealer $sealer,
    ) {}

    /**
     * @throws UniversitySisException signer_not_president, decisions_pending, session_not_published
     */
    public function handle(CloseExamMinutesWithTeacherSignatureAndRecomputeGpaCommand $command): ExamSession
    {
        return DB::transaction(function () use ($command): ExamSession {
            $session = $this->queries->session($command->examSessionId);

            if ($session->status !== ExamSessionStatus::GradesPublished) {
                throw UniversitySisException::because('session_not_published');
            }

            if (! $command->actingAsRegistrar && $session->commission_president_id !== null && $session->commission_president_id !== $command->signerUserId) {
                throw UniversitySisException::because('signer_not_president', [], 403);
            }

            $this->exams->applySilentConsent($session->id);
            $bookings = ExamBooking::query()->where('exam_session_id', $session->id)->where('booking_status', '!=', BookingStatus::Cancelled->value)->get();

            if ($bookings->contains(static fn (ExamBooking $b): bool => $b->is_passed === true && $b->student_decision === StudentDecision::Pending)) {
                throw UniversitySisException::because('decisions_pending');
            }

            $course = $this->queries->course($session->course_module_id);
            $signedAt = CarbonImmutable::now();
            $signer = [
                'standard' => 'FEQ',
                'user_id' => $command->signerUserId,
                'name' => $command->signerName,
                'certificate_serial' => $command->certificateSerial,
                'certificate_issuer' => $command->certificateIssuer,
                'signed_at' => $signedAt->toIso8601String(),
            ];
            $minutes = $this->minutes($session, $course, $bookings);
            $hash = $this->sealer->seal($minutes, $signer);
            $affected = [];

            foreach ($bookings as $booking) {
                if ($booking->is_passed === true && in_array($booking->student_decision, [StudentDecision::Accepted, StudentDecision::AutoAcceptedSilentConsent], true)) {
                    $career = $this->queries->career($booking->student_career_id);
                    $this->transcript->record($career, $course, (float) $booking->raw_grade, $booking->cum_laude, TranscriptOrigin::ExamMinutes, $session->exam_date, $session->id, $hash);
                    $affected[$career->id] = $career;
                }

                $booking->forceFill(['booking_status' => BookingStatus::Closed])->save();
            }

            array_map(fn (StudentCareer $career): StudentCareer => $this->transcript->recompute($career), $affected);

            $session->forceFill(['status' => ExamSessionStatus::MinutesClosedFeq, 'feq_signature_hash' => $hash, 'feq_signed_at' => $signedAt, 'feq_signer_certificate_meta' => $signer])->save();

            return $session->refresh();
        });
    }

    /**
     * Whether the stored seal still matches the minutes rebuilt from the booklet entries: proves the minutes were not altered after the signature.
     */
    public function verify(string $sessionId): bool
    {
        $session = $this->queries->session($sessionId);

        if ($session->feq_signature_hash === null || $session->feq_signer_certificate_meta === null) {
            return false;
        }

        $course = $this->queries->course($session->course_module_id);
        $bookings = ExamBooking::query()->where('exam_session_id', $session->id)->where('booking_status', '!=', BookingStatus::Cancelled->value)->get();
        $minutes = $this->minutes($session, $course, $bookings);

        return $this->sealer->verify($session->feq_signature_hash, $minutes, $session->feq_signer_certificate_meta);
    }

    /**
     * @param  Collection<int, ExamBooking>  $bookings
     * @return array<string, mixed>
     */
    private function minutes(ExamSession $session, CourseModule $course, Collection $bookings): array
    {
        return [
            'session_id' => $session->id,
            'course_code' => $course->code,
            'course_credits' => $course->cfu_ects,
            'academic_year' => $session->academic_year,
            'exam_date' => $session->exam_date->toIso8601String(),
            'lines' => $bookings->sortBy('student_career_id')->map(static fn (ExamBooking $b): array => [
                'career_id' => $b->student_career_id,
                'grade' => $b->grade_label,
                'passed' => $b->is_passed === true,
                'decision' => $b->student_decision->value,
            ])->values()->all(),
        ];
    }
}
