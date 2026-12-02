<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\UniversitySis\Application\Commands\IssueGraduationDegreeAndBilingualDiplomaSupplementCommand;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\DiplomaSupplementComposer;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\CareerEventType;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;
use Modules\UniversitySis\Domain\Enums\MobilityStatus;
use Modules\UniversitySis\Domain\Enums\ThesisStatus;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\GraduationBaseCalculator;
use Modules\UniversitySis\Domain\Services\OpenBadgeBuilder;
use Modules\UniversitySis\Models\CareerEvent;
use Modules\UniversitySis\Models\DiplomaSupplement;
use Modules\UniversitySis\Models\MobilityAgreement;
use Modules\UniversitySis\Models\ThesisGraduation;

/**
 * Thesis and graduation workflow: the thesis request, the supervisor approval, the plagiarism check, the PDF/A deposit, the graduation session, and the
 * issue of the degree (starting base, commission grade, bilingual Diploma Supplement and Open Badge).
 */
final class GraduationHandler
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly TranscriptService $transcript,
        private readonly GraduationBaseCalculator $calculator,
        private readonly DiplomaSupplementComposer $composer,
        private readonly OpenBadgeBuilder $badges,
        private readonly TenantContext $tenant,
    ) {}

    /**
     * @param  array<string, mixed>  $data  thesis_title, supervisor_teacher_id, co_supervisor_name
     */
    public function requestThesis(string $careerId, array $data, ?string $userId): ThesisGraduation
    {
        $career = $this->queries->career($careerId);

        if (! in_array($career->enrollment_status, [EnrollmentStatus::ActiveInCourse, EnrollmentStatus::OutOfCourse, EnrollmentStatus::Repeating], true)) {
            throw UniversitySisException::because('career_not_active');
        }

        if (ThesisGraduation::query()->where('student_career_id', $career->id)->where('status', '!=', ThesisStatus::Graduated->value)->exists()) {
            throw UniversitySisException::because('thesis_exists');
        }

        return ThesisGraduation::query()->create(array_intersect_key($data, array_flip(['thesis_title', 'supervisor_teacher_id', 'co_supervisor_name'])) + [
            'student_career_id' => $career->id,
            'status' => ThesisStatus::Requested,
            'created_by' => $userId,
        ]);
    }

    public function approveSupervisor(string $id): ThesisGraduation
    {
        $thesis = $this->queries->thesis($id);
        $this->assertStatus($thesis, [ThesisStatus::Requested]);
        $thesis->forceFill(['status' => ThesisStatus::SupervisorApproved, 'supervisor_approved_at' => now()])->save();

        return $thesis->refresh();
    }

    public function recordPlagiarism(string $id, float $similarity): ThesisGraduation
    {
        $thesis = $this->queries->thesis($id);
        $this->assertStatus($thesis, [ThesisStatus::Requested, ThesisStatus::SupervisorApproved, ThesisStatus::Deposited]);
        $thesis->forceFill(['plagiarism_similarity_score' => $similarity, 'plagiarism_checked_at' => now()])->save();

        return $thesis->refresh();
    }

    /**
     * Deposits the thesis file. The file must be PDF/A (identified by its XMP metadata), the supervisor must have approved and the similarity score must be
     * recorded and within the limit of the institution.
     */
    public function deposit(string $id, UploadedFile $file): ThesisGraduation
    {
        $thesis = $this->queries->thesis($id);
        $this->assertStatus($thesis, [ThesisStatus::SupervisorApproved, ThesisStatus::Deposited]);

        if ($thesis->plagiarism_similarity_score === null) {
            throw UniversitySisException::because('plagiarism_not_checked');
        }

        if ((float) $thesis->plagiarism_similarity_score > (float) config('university_sis.plagiarism_max_similarity', 25.0)) {
            throw UniversitySisException::because('plagiarism_above_threshold', ['max' => (float) config('university_sis.plagiarism_max_similarity', 25.0)]);
        }

        $contents = (string) file_get_contents($file->getRealPath());

        if (! $this->isPdfA($contents)) {
            throw UniversitySisException::because('pdfa_invalid');
        }

        $path = 'university/'.$this->tenant->getTenantId().'/thesis/'.$thesis->id.'.pdf';
        Storage::disk('local')->put($path, $contents);
        $thesis->forceFill(['pdfa_file_path' => $path, 'pdfa_sha256' => hash('sha256', $contents), 'status' => ThesisStatus::Deposited])->save();

        return $thesis->refresh();
    }

    /**
     * Fixes the date of the graduation session. The student must have earned all the credits but the final exam.
     */
    public function schedule(string $id, CarbonImmutable $date): ThesisGraduation
    {
        $thesis = $this->queries->thesis($id);
        $this->assertStatus($thesis, [ThesisStatus::Deposited, ThesisStatus::Scheduled]);
        $career = $this->queries->career($thesis->student_career_id);
        $program = $this->queries->program($career->degree_program_id);
        $final = (int) ($program->graduation_formula['final_exam_credits'] ?? config('university_sis.graduation.final_exam_credits', 0));
        $missing = $program->required_credits_cfu_ects - $final - $career->earned_credits_cfu_ects;

        if ($missing > 0) {
            throw UniversitySisException::because('credits_insufficient', ['missing' => $missing]);
        }

        $thesis->forceFill(['graduation_session_date' => $date->toDateString(), 'status' => ThesisStatus::Scheduled])->save();

        return $thesis->refresh();
    }

    /**
     * @return array{thesis: ThesisGraduation, supplement: DiplomaSupplement}
     */
    public function issue(IssueGraduationDegreeAndBilingualDiplomaSupplementCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $thesis = $this->queries->thesis($command->thesisGraduationId);
            $this->assertStatus($thesis, [ThesisStatus::Scheduled]);
            $career = $this->queries->career($thesis->student_career_id);
            $program = $this->queries->program($career->degree_program_id);

            if ($program->jurisdiction === Jurisdiction::It && ($command->virtualStampDutyAuth === null || trim($command->virtualStampDutyAuth) === '')) {
                throw UniversitySisException::because('virtual_stamp_duty_missing');
            }

            $exams = $this->transcript->gradedCredits($career->id);

            if ($exams === []) {
                throw UniversitySisException::because('no_graded_exams');
            }

            $formula = $this->transcript->formula($program);
            $start = $this->calculator->startingBase($program->degree_scale, $exams, $formula, $this->inCourse($career->cohort_year, $program->standard_duration_years, $command->graduationDate));
            $final = $this->calculator->finalGrade($program->degree_scale, $start['base'], $program->degree_scale === GradeScale::Ch16 ? 0.0 : $command->commissionBonusPoints, $command->commissionLaude, $formula, $command->thesisGrade);

            $thesis->forceFill([
                'graduation_session_date' => $command->graduationDate->toDateString(),
                'starting_weighted_base_110' => $start['base'],
                'commission_bonus_points' => $program->degree_scale === GradeScale::Ch16 ? 0 : $command->commissionBonusPoints,
                'commission_laude' => $final['laude'],
                'final_grade_display' => $final['display'],
                'final_grade_numeric' => $final['numeric'],
                'virtual_stamp_duty_auth' => $command->virtualStampDutyAuth,
                'minutes_closed_at' => now(),
                'status' => ThesisStatus::Graduated,
            ])->save();

            $from = $career->enrollment_status->value;
            $career->forceFill(['enrollment_status' => EnrollmentStatus::Graduated, 'projected_graduation_base' => $start['base']])->save();
            CareerEvent::query()->create([
                'student_career_id' => $career->id,
                'event_type' => CareerEventType::Graduation,
                'event_date' => $command->graduationDate->toDateString(),
                'from_status' => $from,
                'to_status' => EnrollmentStatus::Graduated->value,
                'payload' => ['final_grade' => $final['display']],
            ]);

            $secondary = 'en';
            $institution = (string) ($this->tenant->getTenant()->legal_name ?? $this->tenant->getTenant()->name ?? '');
            $mobility = MobilityAgreement::query()->where('student_career_id', $career->id)->where('status', MobilityStatus::Completed->value)->get();
            $sections = $this->composer->compose($career, $program, $thesis, $this->transcript->records($career->id), $mobility, $institution, $command->primaryLanguage, $secondary);
            $issuedAt = CarbonImmutable::now();
            $credentialId = (string) Str::uuid7();
            $badge = $this->badges->build(
                $credentialId,
                (array) config('university_sis.badge.contexts'),
                ['name' => $institution, 'url' => (string) config('app.url')],
                ['id' => $career->id, 'family_name' => $career->last_name, 'given_name' => $career->first_name, 'matricola' => $career->matricola_number],
                ['name' => $program->name, 'level' => $program->level->value, 'credits' => $program->required_credits_cfu_ects, 'grade' => $final['display'], 'language' => $command->primaryLanguage],
                $issuedAt,
            );

            $supplement = DiplomaSupplement::query()->create([
                'thesis_graduation_id' => $thesis->id,
                'student_career_id' => $career->id,
                'primary_language' => $command->primaryLanguage,
                'secondary_language' => $secondary,
                'structured_sections_1_to_8_json' => $sections,
                'open_badge_jsonld' => $badge['credential'],
                'verifiable_credential_hash' => $badge['hash'],
                'issued_at' => $issuedAt,
            ]);

            return ['thesis' => $thesis->refresh(), 'supplement' => $supplement];
        });
    }

    public function supplementOf(string $thesisId): DiplomaSupplement
    {
        $this->queries->thesis($thesisId);

        return DiplomaSupplement::query()->where('thesis_graduation_id', $thesisId)->first() ?? throw UniversitySisException::because('supplement_not_found', [], 404);
    }

    /**
     * @return list<ThesisGraduation>
     */
    public function ofCareer(string $careerId): array
    {
        return ThesisGraduation::query()->where('student_career_id', $careerId)->orderByDesc('created_at')->get()->all();
    }

    /**
     * Regular duration: the academic year (November to October) of the graduation counts from the cohort year.
     */
    private function inCourse(int $cohortYear, int $standardYears, CarbonImmutable $date): bool
    {
        $academicYearStart = $date->month >= 11 ? $date->year : $date->year - 1;

        return $academicYearStart - $cohortYear + 1 <= $standardYears;
    }

    /**
     * PDF/A files declare their conformance level in the XMP metadata (pdfaid:part): a plain PDF has none.
     */
    private function isPdfA(string $contents): bool
    {
        return str_starts_with($contents, '%PDF-') && preg_match('/pdfaid:part\s*(=\s*"|>)\s*[1-4]/', $contents) === 1;
    }

    /**
     * @param  list<ThesisStatus>  $allowed
     */
    private function assertStatus(ThesisGraduation $thesis, array $allowed): void
    {
        if (! in_array($thesis->status, $allowed, true)) {
            throw UniversitySisException::because('thesis_invalid_state', ['status' => $thesis->status->value]);
        }
    }
}
