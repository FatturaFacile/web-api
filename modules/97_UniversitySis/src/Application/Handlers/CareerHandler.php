<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use App\Support\Database\TransactionLock;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\CareerEventType;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\GradePolicy;
use Modules\UniversitySis\Models\CareerEvent;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TranscriptRecord;

/**
 * Admission and career life cycle: pre-enrollment, the admission ranking with its sliding list, the matriculation number, status transitions, the annual
 * renewal, course switches and the incoming and outgoing university transfers with the validation of credits into the electronic booklet. Every change
 * leaves an entry in the career audit trail.
 */
final class CareerHandler
{
    /** Allowed manual status changes. Graduation is only reached by issuing the degree. */
    private const array TRANSITIONS = [
        'pre_enrolled' => ['withdrawn'],
        'admission_ranked' => ['withdrawn'],
        'active_in_course' => ['out_of_course', 'repeating', 'suspended', 'withdrawn', 'transferred'],
        'out_of_course' => ['active_in_course', 'repeating', 'suspended', 'withdrawn', 'transferred'],
        'repeating' => ['active_in_course', 'out_of_course', 'suspended', 'withdrawn', 'transferred'],
        'suspended' => ['active_in_course', 'out_of_course', 'repeating', 'withdrawn'],
        'withdrawn' => [],
        'transferred' => [],
        'graduated' => [],
    ];

    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly TranscriptService $transcript,
        private readonly GradePolicy $grades,
        private readonly TenantContext $tenant,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function preEnroll(array $data, ?string $userId): StudentCareer
    {
        $program = $this->queries->program((string) $data['degree_program_id']);

        if (! empty($data['fiscal_code']) && StudentCareer::query()->where('degree_program_id', $program->id)->where('cohort_year', (int) $data['cohort_year'])->where('fiscal_code', $data['fiscal_code'])->exists()) {
            throw UniversitySisException::because('duplicate_career');
        }

        return DB::transaction(function () use ($data, $userId): StudentCareer {
            $career = StudentCareer::query()->create($this->attributes($data) + ['enrollment_status' => EnrollmentStatus::PreEnrolled, 'created_by' => $userId]);
            $this->event($career, CareerEventType::PreEnrollment, null, EnrollmentStatus::PreEnrolled->value);

            return $career;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): StudentCareer
    {
        $career = $this->queries->career($id);
        $career->update($this->attributes($data) + ['updated_by' => $userId]);

        return $career->refresh();
    }

    /**
     * Ranks the applicants of a cohort by admission score (the younger applicant prevails on a tie) and admits as many as the seats still free. The
     * others keep their rank as the waiting list: ranking again after a withdrawal slides the list.
     *
     * @return Collection<int, StudentCareer>
     */
    public function rankAdmissions(string $programId, int $cohortYear, int $seats): Collection
    {
        $this->queries->program($programId);

        return DB::transaction(function () use ($programId, $cohortYear, $seats): Collection {
            $candidates = StudentCareer::query()->where('degree_program_id', $programId)->where('cohort_year', $cohortYear)
                ->whereIn('enrollment_status', [EnrollmentStatus::PreEnrolled->value, EnrollmentStatus::AdmissionRanked->value])->get()
                ->sort(static function (StudentCareer $a, StudentCareer $b): int {
                    return [(float) $b->admission_score, (string) $b->birth_date?->toDateString()] <=> [(float) $a->admission_score, (string) $a->birth_date?->toDateString()];
                })->values();
            $enrolled = StudentCareer::query()->where('degree_program_id', $programId)->where('cohort_year', $cohortYear)
                ->whereNotIn('enrollment_status', [EnrollmentStatus::PreEnrolled->value, EnrollmentStatus::AdmissionRanked->value, EnrollmentStatus::Withdrawn->value])->count();
            $free = max(0, $seats - $enrolled);

            foreach ($candidates as $index => $career) {
                $status = $index < $free ? EnrollmentStatus::AdmissionRanked : EnrollmentStatus::PreEnrolled;
                $changed = $career->enrollment_status !== $status;
                $from = $career->enrollment_status->value;
                $career->forceFill(['admission_rank' => $index + 1, 'enrollment_status' => $status])->save();

                if ($changed) {
                    $this->event($career, CareerEventType::AdmissionRanked, $from, $status->value, ['rank' => $index + 1, 'seats' => $seats]);
                }
            }

            return $candidates;
        });
    }

    /**
     * @throws UniversitySisException matriculation_requires_admission
     */
    public function matriculate(string $id, ?CarbonImmutable $date = null): StudentCareer
    {
        return DB::transaction(function () use ($id, $date): StudentCareer {
            $career = $this->queries->career($id);

            if ($career->enrollment_status !== EnrollmentStatus::AdmissionRanked) {
                throw UniversitySisException::because('matriculation_requires_admission');
            }

            $career->forceFill(['matricola_number' => $this->nextMatricola($career->cohort_year), 'enrollment_status' => EnrollmentStatus::ActiveInCourse])->save();
            $this->event($career, CareerEventType::Matriculation, EnrollmentStatus::AdmissionRanked->value, EnrollmentStatus::ActiveInCourse->value, ['matricola' => $career->matricola_number], null, $date);

            return $career->refresh();
        });
    }

    /**
     * @throws UniversitySisException invalid_status_transition
     */
    public function transition(string $id, EnrollmentStatus $to, ?string $notes): StudentCareer
    {
        return DB::transaction(function () use ($id, $to, $notes): StudentCareer {
            $career = $this->queries->career($id);
            $from = $career->enrollment_status;

            if (! in_array($to->value, self::TRANSITIONS[$from->value], true)) {
                throw UniversitySisException::because('invalid_status_transition', ['from' => $from->value, 'to' => $to->value]);
            }

            $career->forceFill(['enrollment_status' => $to])->save();
            $type = match (true) {
                $to === EnrollmentStatus::Suspended => CareerEventType::Suspension,
                $from === EnrollmentStatus::Suspended => CareerEventType::Resumption,
                $to === EnrollmentStatus::Withdrawn => CareerEventType::Withdrawal,
                $to === EnrollmentStatus::Transferred => CareerEventType::OutgoingTransfer,
                default => CareerEventType::StatusChange,
            };
            $this->event($career, $type, $from->value, $to->value, [], $notes);

            return $career->refresh();
        });
    }

    /**
     * Annual renewal: the career continues in course until the standard duration of the program is over, then it is out of course.
     */
    public function renew(string $id, string $academicYear): StudentCareer
    {
        return DB::transaction(function () use ($id, $academicYear): StudentCareer {
            $career = $this->queries->career($id);

            if (! in_array($career->enrollment_status, [EnrollmentStatus::ActiveInCourse, EnrollmentStatus::OutOfCourse, EnrollmentStatus::Repeating], true)) {
                throw UniversitySisException::because('career_not_active');
            }

            $program = $this->queries->program($career->degree_program_id);
            $year = (int) explode('/', $academicYear)[0] - $career->cohort_year + 1;
            $target = $year > $program->standard_duration_years ? EnrollmentStatus::OutOfCourse : EnrollmentStatus::ActiveInCourse;
            $from = $career->enrollment_status;

            if ($from !== EnrollmentStatus::Repeating || $target === EnrollmentStatus::OutOfCourse) {
                $career->forceFill(['enrollment_status' => $target])->save();
            }

            $this->event($career, CareerEventType::AnnualRenewal, $from->value, $career->enrollment_status->value, ['academic_year' => $academicYear, 'study_year' => $year]);

            return $this->transcript->recompute($career);
        });
    }

    /**
     * Moves the career to another program of the university. The recognitions map the exams already passed to the courses of the new program.
     *
     * @param  list<array{from_course_id: string, to_course_id: string}>  $recognitions
     */
    public function switchProgram(string $id, string $newProgramId, array $recognitions): StudentCareer
    {
        return DB::transaction(function () use ($id, $newProgramId, $recognitions): StudentCareer {
            $career = $this->queries->career($id);
            $new = $this->queries->program($newProgramId);

            if ($career->degree_program_id === $newProgramId) {
                throw UniversitySisException::because('same_program');
            }

            $moved = 0;

            foreach ($recognitions as $recognition) {
                $record = TranscriptRecord::query()->where('student_career_id', $career->id)->where('course_module_id', $recognition['from_course_id'])->first();
                $target = $this->queries->course($recognition['to_course_id']);

                if ($record === null || $target->degree_program_id !== $new->id) {
                    throw UniversitySisException::because('recognition_invalid');
                }

                if (TranscriptRecord::query()->where('student_career_id', $career->id)->where('course_module_id', $target->id)->exists()) {
                    throw UniversitySisException::because('course_already_recorded', ['code' => $target->code]);
                }

                $record->forceFill(['course_module_id' => $target->id])->save();
                $moved += $record->credits_cfu_ects;
            }

            $oldProgram = $career->degree_program_id;
            $career->forceFill(['degree_program_id' => $new->id])->save();
            $this->event($career, CareerEventType::CourseSwitch, null, null, ['from_program_id' => $oldProgram, 'to_program_id' => $new->id], null, null, $moved);

            return $this->transcript->recompute($career);
        });
    }

    /**
     * Validates the credits of a student coming from another university into the booklet. A mark is optional (an approval without a mark does not enter
     * the averages).
     *
     * @param  list<array{course_module_id: string, credits?: int|null, grade?: float|null, cum_laude?: bool}>  $items
     */
    public function incomingTransfer(string $id, string $institution, array $items, ?string $notes): StudentCareer
    {
        return DB::transaction(function () use ($id, $institution, $items, $notes): StudentCareer {
            $career = $this->queries->career($id);
            $program = $this->queries->program($career->degree_program_id);
            $credits = 0;

            foreach ($items as $item) {
                $course = $this->queries->course($item['course_module_id']);

                if ($course->degree_program_id !== $program->id) {
                    throw UniversitySisException::because('course_other_program', ['code' => $course->code]);
                }

                $grade = isset($item['grade']) ? (float) $item['grade'] : 0.0;
                $laude = (bool) ($item['cum_laude'] ?? false);

                if ($grade > 0) {
                    $this->grades->assertValid($program->degree_scale, $grade, $laude);

                    // Only a passed exam can be validated for a student coming from another university.
                    if (! $this->grades->passes($program->degree_scale, $grade)) {
                        throw UniversitySisException::because('invalid_grade', ['grade' => $grade, 'scale' => $program->degree_scale->value]);
                    }
                }

                $value = isset($item['credits']) ? (int) $item['credits'] : $course->cfu_ects;
                $this->transcript->record($career, $course, $grade, $laude, TranscriptOrigin::TransferValidation, CarbonImmutable::today(), null, null, $value);
                $credits += $value;
            }

            $this->event($career, CareerEventType::IncomingTransfer, null, null, ['courses' => count($items)], $notes, null, $credits, $institution);

            return $this->transcript->recompute($career);
        });
    }

    public function outgoingTransfer(string $id, string $institution, ?string $notes): StudentCareer
    {
        return DB::transaction(function () use ($id, $institution, $notes): StudentCareer {
            $career = $this->transition($id, EnrollmentStatus::Transferred, $notes);
            $event = CareerEvent::query()->where('student_career_id', $career->id)->where('event_type', CareerEventType::OutgoingTransfer->value)->latest('created_at')->first();
            $event?->forceFill(['counterpart_institution' => $institution, 'validated_credits' => $career->earned_credits_cfu_ects])->save();

            return $career;
        });
    }

    /**
     * @return Collection<int, CareerEvent>
     */
    public function events(string $id): Collection
    {
        $this->queries->career($id);

        return CareerEvent::query()->where('student_career_id', $id)->orderByDesc('event_date')->orderByDesc('created_at')->get();
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function event(StudentCareer $career, CareerEventType $type, ?string $from, ?string $to, array $payload = [], ?string $notes = null, ?CarbonImmutable $date = null, ?int $credits = null, ?string $institution = null): void
    {
        CareerEvent::query()->create([
            'student_career_id' => $career->id,
            'event_type' => $type,
            'event_date' => ($date ?? CarbonImmutable::today())->toDateString(),
            'from_status' => $from,
            'to_status' => $to,
            'validated_credits' => $credits,
            'counterpart_institution' => $institution,
            'payload' => $payload === [] ? null : $payload,
            'notes' => $notes,
        ]);
    }

    private function nextMatricola(int $cohortYear): string
    {
        TransactionLock::acquire('uni-matricola-'.$this->tenant->getTenantId().'-'.$cohortYear);
        $prefix = 'M'.$cohortYear;
        $last = StudentCareer::query()->withTrashed()->where('matricola_number', 'like', $prefix.'%')->max('matricola_number');
        $next = $last === null ? 1 : ((int) substr((string) $last, strlen($prefix))) + 1;

        return $prefix.str_pad((string) $next, 6, '0', STR_PAD_LEFT);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'contact_id', 'user_id', 'sius_federal_id_ch', 'first_name', 'last_name', 'birth_date', 'fiscal_code', 'email', 'degree_program_id', 'cohort_year', 'admission_score',
            'tax_domicile_country', 'swiss_canton_of_origin', 'isee_u_value', 'isee_u_protocol_inps',
        ]));
    }
}
