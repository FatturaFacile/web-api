<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Application\Services\TranscriptService;
use Modules\UniversitySis\Domain\Enums\EctsGrade;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;
use Modules\UniversitySis\Domain\Enums\MobilityProgramme;
use Modules\UniversitySis\Domain\Enums\MobilityStatus;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\EctsGradeConverter;
use Modules\UniversitySis\Models\MobilityAgreement;
use Modules\UniversitySis\Models\TranscriptRecord;

/**
 * Erasmus+ and SEMP mobility: the online learning agreement (OLA) with its approval, the host transcript of records (ToR) and the conversion of the ECTS
 * grades into the home scale, recorded in the electronic booklet as recognition of the mobility period.
 */
final class MobilityHandler
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly TranscriptService $transcript,
        private readonly EctsGradeConverter $converter,
    ) {}

    /**
     * @param  array<string, mixed>  $data  programme, host_institution_name, host_country, academic_year, semester, ola (host_courses, mappings, start_date, end_date), ects_grade_conversion_table
     */
    public function propose(string $careerId, array $data, ?string $userId): MobilityAgreement
    {
        $career = $this->queries->career($careerId);
        $program = $this->queries->program($career->degree_program_id);
        $programme = MobilityProgramme::from((string) $data['programme']);

        if ($programme === MobilityProgramme::SempCh && $program->jurisdiction !== Jurisdiction::Ch) {
            throw UniversitySisException::because('semp_requires_swiss_program');
        }

        $ola = (array) $data['ola'];
        $this->assertOla($program->id, $ola);

        return MobilityAgreement::query()->create([
            'student_career_id' => $career->id,
            'programme' => $programme,
            'host_institution_name' => $data['host_institution_name'],
            'host_country' => strtoupper((string) $data['host_country']),
            'academic_year' => $data['academic_year'],
            'semester' => (int) ($data['semester'] ?? 1),
            'status' => MobilityStatus::Draft,
            'ola_learning_agreement_json' => $ola,
            'ects_grade_conversion_table_json' => $data['ects_grade_conversion_table'] ?? null,
            'created_by' => $userId,
        ]);
    }

    public function submit(string $id): MobilityAgreement
    {
        return $this->move($id, [MobilityStatus::Draft, MobilityStatus::Rejected], MobilityStatus::Submitted);
    }

    public function approve(string $id): MobilityAgreement
    {
        return $this->move($id, [MobilityStatus::Submitted], MobilityStatus::Approved, ['rejection_reason' => null]);
    }

    public function reject(string $id, string $reason): MobilityAgreement
    {
        return $this->move($id, [MobilityStatus::Submitted], MobilityStatus::Rejected, ['rejection_reason' => $reason]);
    }

    /**
     * Stores the transcript of records sent by the host institution.
     *
     * @param  array<string, mixed>  $tor  issued_at and courses (host_code, name, ects, ects_grade)
     */
    public function ingestTor(string $id, array $tor): MobilityAgreement
    {
        $agreement = $this->queries->mobility($id);

        if (! in_array($agreement->status, [MobilityStatus::Approved, MobilityStatus::Ongoing], true)) {
            throw UniversitySisException::because('mobility_invalid_state', ['status' => $agreement->status->value]);
        }

        foreach ((array) ($tor['courses'] ?? []) as $course) {
            if (EctsGrade::tryFrom((string) ($course['ects_grade'] ?? '')) === null) {
                throw UniversitySisException::because('ects_grade_not_convertible', ['grade' => (string) ($course['ects_grade'] ?? '')]);
            }
        }

        $agreement->forceFill(['tor_transcript_json' => $tor, 'status' => MobilityStatus::Ongoing])->save();

        return $agreement->refresh();
    }

    /**
     * Converts the passed host courses into the home grades and records them in the booklet. A failed host course (ECTS F) or one that is already in the
     * booklet is reported and skipped.
     *
     * @return array{agreement: MobilityAgreement, recognized: list<array<string, mixed>>, skipped: list<array<string, mixed>>}
     */
    public function recognize(string $id): array
    {
        return DB::transaction(function () use ($id): array {
            $agreement = $this->queries->mobility($id);

            if ($agreement->status !== MobilityStatus::Ongoing || $agreement->tor_transcript_json === null) {
                throw UniversitySisException::because('mobility_invalid_state', ['status' => $agreement->status->value]);
            }

            $career = $this->queries->career($agreement->student_career_id);
            $program = $this->queries->program($career->degree_program_id);
            $mappings = [];

            foreach ((array) ($agreement->ola_learning_agreement_json['mappings'] ?? []) as $mapping) {
                $mappings[(string) $mapping['host_code']] = (string) $mapping['home_course_id'];
            }

            $recognized = [];
            $skipped = [];

            foreach ((array) $agreement->tor_transcript_json['courses'] as $hostCourse) {
                $code = (string) $hostCourse['host_code'];
                $converted = $this->converter->convert(EctsGrade::from((string) $hostCourse['ects_grade']), $program->degree_scale, $agreement->ects_grade_conversion_table_json);

                if (! isset($mappings[$code])) {
                    $skipped[] = ['host_code' => $code, 'reason' => 'not_in_learning_agreement'];

                    continue;
                }

                $home = $this->queries->course($mappings[$code]);

                if (! $converted['passed']) {
                    $skipped[] = ['host_code' => $code, 'reason' => 'failed'];

                    continue;
                }

                if (TranscriptRecord::query()->where('student_career_id', $career->id)->where('course_module_id', $home->id)->exists()) {
                    $skipped[] = ['host_code' => $code, 'reason' => 'already_recorded'];

                    continue;
                }

                $this->transcript->record($career, $home, $converted['grade'], $converted['laude'], TranscriptOrigin::ErasmusSempRecognition, CarbonImmutable::today());
                $recognized[] = ['host_code' => $code, 'home_course_id' => $home->id, 'home_code' => $home->code, 'ects_grade' => (string) $hostCourse['ects_grade'], 'grade' => $converted['grade'], 'credits' => $home->cfu_ects];
            }

            $this->transcript->recompute($career);
            $agreement->forceFill(['status' => MobilityStatus::Completed])->save();

            return ['agreement' => $agreement->refresh(), 'recognized' => $recognized, 'skipped' => $skipped];
        });
    }

    /**
     * @param  list<MobilityStatus>  $from
     * @param  array<string, mixed>  $extra
     */
    private function move(string $id, array $from, MobilityStatus $to, array $extra = []): MobilityAgreement
    {
        $agreement = $this->queries->mobility($id);

        if (! in_array($agreement->status, $from, true)) {
            throw UniversitySisException::because('mobility_invalid_state', ['status' => $agreement->status->value]);
        }

        $agreement->forceFill(['status' => $to] + $extra)->save();

        return $agreement->refresh();
    }

    /**
     * @param  array<string, mixed>  $ola
     */
    private function assertOla(string $programId, array $ola): void
    {
        $hostCodes = array_column((array) ($ola['host_courses'] ?? []), 'code');
        $mappings = (array) ($ola['mappings'] ?? []);

        if ($hostCodes === [] || $mappings === []) {
            throw UniversitySisException::because('ola_empty');
        }

        foreach ($mappings as $mapping) {
            if (! in_array($mapping['host_code'] ?? null, $hostCodes, true)) {
                throw UniversitySisException::because('ola_mapping_unknown_host_course', ['code' => (string) ($mapping['host_code'] ?? '')]);
            }

            if ($this->queries->course((string) $mapping['home_course_id'])->degree_program_id !== $programId) {
                throw UniversitySisException::because('course_other_program', ['code' => (string) $mapping['home_course_id']]);
            }
        }
    }
}
