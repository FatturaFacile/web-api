<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Domain\Enums\CourseCategory;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;
use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\PrerequisiteRuleEngine;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\ExamPrerequisite;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TranscriptRecord;

/**
 * Degree programs with their credit rule groups, the course catalog and the prerequisite matrix. Keeps the program consistent (Italian programs use the
 * 18-30 scale and the TAF groups, Swiss programs the 1-6 scale and Core/Major/Minor/Elective), the workload within 25-30 hours per credit and the
 * prerequisite graph free of cycles.
 */
final class CurriculumHandler
{
    private const array IT_CATEGORIES = ['TAF_A', 'TAF_B', 'TAF_C', 'TAF_D', 'TAF_E', 'TAF_F'];

    private const array CH_CATEGORIES = ['CORE', 'MAJOR', 'MINOR', 'ELECTIVE'];

    public function __construct(private readonly UniversityQueries $queries, private readonly PrerequisiteRuleEngine $engine) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function createProgram(array $data, ?string $userId): DegreeProgram
    {
        $this->assertProgramConsistent($data);
        $this->assertProgramUnique((string) $data['code'], (string) $data['academic_year_cohort'], null);

        return DegreeProgram::query()->create($this->programAttributes($data) + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateProgram(string $id, array $data, ?string $userId): DegreeProgram
    {
        $program = $this->queries->program($id);
        $merged = array_merge($program->only(['jurisdiction', 'degree_scale', 'required_credits_cfu_ects']), array_map(static fn (mixed $v): mixed => $v instanceof \BackedEnum ? $v->value : $v, $data));
        $merged['jurisdiction'] = $merged['jurisdiction'] instanceof Jurisdiction ? $merged['jurisdiction']->value : $merged['jurisdiction'];
        $merged['degree_scale'] = $merged['degree_scale'] instanceof GradeScale ? $merged['degree_scale']->value : $merged['degree_scale'];
        $merged['credit_rules'] ??= $program->credit_rules;
        $this->assertProgramConsistent($merged);

        if (isset($data['code']) || isset($data['academic_year_cohort'])) {
            $this->assertProgramUnique((string) ($data['code'] ?? $program->code), (string) ($data['academic_year_cohort'] ?? $program->academic_year_cohort), $id);
        }

        $changesRegime = (isset($data['jurisdiction']) && $data['jurisdiction'] !== $program->jurisdiction->value) || (isset($data['degree_scale']) && $data['degree_scale'] !== $program->degree_scale->value);

        if ($changesRegime && StudentCareer::query()->where('degree_program_id', $id)->exists()) {
            throw UniversitySisException::because('program_has_students');
        }

        $program->update($this->programAttributes($data) + ['updated_by' => $userId]);

        return $program->refresh();
    }

    public function deleteProgram(string $id): void
    {
        $program = $this->queries->program($id);

        if (StudentCareer::query()->where('degree_program_id', $id)->exists()) {
            throw UniversitySisException::because('program_has_students');
        }

        DB::transaction(function () use ($program): void {
            ExamPrerequisite::query()->where('degree_program_id', $program->id)->delete();
            CourseModule::query()->where('degree_program_id', $program->id)->delete();
            $program->delete();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createCourse(array $data, ?string $userId): CourseModule
    {
        $program = $this->queries->program((string) $data['degree_program_id']);
        $this->assertCourseConsistent($program, $data);
        $this->assertCourseCodeUnique($program->id, (string) $data['code'], null);
        $data['workload_hours'] ??= (int) $data['cfu_ects'] * $this->hoursPerCredit($program);

        return CourseModule::query()->create($this->courseAttributes($data) + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateCourse(string $id, array $data, ?string $userId): CourseModule
    {
        $course = $this->queries->course($id);
        $program = $this->queries->program($course->degree_program_id);
        $merged = array_merge($course->only(['cfu_ects', 'workload_hours']), ['taf_or_category' => $course->taf_or_category->value], $data);
        $this->assertCourseConsistent($program, $merged);

        if (isset($data['code'])) {
            $this->assertCourseCodeUnique($program->id, (string) $data['code'], $id);
        }

        if (isset($data['cfu_ects']) && ! isset($data['workload_hours']) && (int) $data['cfu_ects'] !== $course->cfu_ects) {
            $data['workload_hours'] = (int) $data['cfu_ects'] * $this->hoursPerCredit($program);
        }

        $course->update($this->courseAttributes($data) + ['updated_by' => $userId]);

        return $course->refresh();
    }

    public function deleteCourse(string $id): void
    {
        $course = $this->queries->course($id);

        if (TranscriptRecord::query()->where('course_module_id', $id)->exists()) {
            throw UniversitySisException::because('course_in_use');
        }

        DB::transaction(function () use ($course): void {
            ExamPrerequisite::query()->where('course_module_id', $course->id)->orWhere('prerequisite_course_module_id', $course->id)->delete();
            $course->delete();
        });
    }

    /**
     * @param  array<string, mixed>  $data  course_module_id, prerequisite_course_module_id, rule_type
     */
    public function savePrerequisite(array $data, ?string $userId): ExamPrerequisite
    {
        $course = $this->queries->course((string) $data['course_module_id']);
        $prerequisite = $this->queries->course((string) $data['prerequisite_course_module_id']);

        if ($course->degree_program_id !== $prerequisite->degree_program_id) {
            throw UniversitySisException::because('prerequisite_other_program');
        }

        $existing = ExamPrerequisite::query()->where('course_module_id', $course->id)->where('prerequisite_course_module_id', $prerequisite->id)->first();
        $rule = PrerequisiteRule::from((string) ($data['rule_type'] ?? PrerequisiteRule::BlockingPass->value));

        if ($existing !== null) {
            $existing->update(['rule_type' => $rule, 'updated_by' => $userId]);

            return $existing->refresh();
        }

        if ($this->engine->wouldCreateCycle($this->edges($course->degree_program_id), $course->id, $prerequisite->id)) {
            throw UniversitySisException::because('prerequisite_cycle', ['course' => $course->code, 'prerequisite' => $prerequisite->code]);
        }

        return ExamPrerequisite::query()->create([
            'degree_program_id' => $course->degree_program_id,
            'course_module_id' => $course->id,
            'prerequisite_course_module_id' => $prerequisite->id,
            'rule_type' => $rule,
            'created_by' => $userId,
        ]);
    }

    public function deletePrerequisite(string $id): void
    {
        (ExamPrerequisite::query()->find($id) ?? throw UniversitySisException::because('prerequisite_not_found', [], 404))->delete();
    }

    /**
     * The edges of the prerequisite matrix of a program in the shape of the rule engine.
     *
     * @return list<array{course: string, prerequisite: string, rule: PrerequisiteRule}>
     */
    public function edges(string $programId): array
    {
        return ExamPrerequisite::query()->where('degree_program_id', $programId)->get()
            ->map(static fn (ExamPrerequisite $p): array => ['course' => $p->course_module_id, 'prerequisite' => $p->prerequisite_course_module_id, 'rule' => $p->rule_type])
            ->values()->all();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertProgramConsistent(array $data): void
    {
        $jurisdiction = (string) ($data['jurisdiction'] ?? '');
        $scale = (string) ($data['degree_scale'] ?? '');

        if (($jurisdiction === 'IT') !== ($scale === GradeScale::It30110->value)) {
            throw UniversitySisException::because('scale_jurisdiction_mismatch');
        }

        $allowed = $jurisdiction === 'IT' ? self::IT_CATEGORIES : self::CH_CATEGORIES;
        $minimum = 0;
        $seen = [];

        foreach ((array) ($data['credit_rules'] ?? []) as $rule) {
            $category = (string) ($rule['category'] ?? '');

            if (! in_array($category, $allowed, true)) {
                throw UniversitySisException::because('category_not_allowed', ['category' => $category]);
            }

            if (isset($seen[$category])) {
                throw UniversitySisException::because('duplicate_credit_rule', ['category' => $category]);
            }

            if (isset($rule['max']) && (int) $rule['max'] < (int) $rule['min']) {
                throw UniversitySisException::because('credit_rule_max_below_min', ['category' => $category]);
            }

            $seen[$category] = true;
            $minimum += (int) $rule['min'];
        }

        if ($minimum > (int) ($data['required_credits_cfu_ects'] ?? PHP_INT_MAX)) {
            throw UniversitySisException::because('rule_minimums_exceed_required', ['minimum' => $minimum]);
        }
    }

    private function assertProgramUnique(string $code, string $cohort, ?string $ignoreId): void
    {
        $query = DegreeProgram::query()->where('code', $code)->where('academic_year_cohort', $cohort);

        if ($ignoreId !== null) {
            $query->where('id', '!=', $ignoreId);
        }

        if ($query->exists()) {
            throw UniversitySisException::because('duplicate_program', ['code' => $code, 'cohort' => $cohort]);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertCourseConsistent(DegreeProgram $program, array $data): void
    {
        $category = (string) ($data['taf_or_category'] ?? '');
        $allowed = $program->jurisdiction === Jurisdiction::It ? self::IT_CATEGORIES : self::CH_CATEGORIES;

        if (CourseCategory::tryFrom($category) === null || ! in_array($category, $allowed, true)) {
            throw UniversitySisException::because('category_not_allowed', ['category' => $category]);
        }

        if (isset($data['workload_hours'], $data['cfu_ects'])) {
            $per = (int) $data['workload_hours'] / max(1, (int) $data['cfu_ects']);

            if ($per < 25 || $per > 30) {
                throw UniversitySisException::because('workload_out_of_range', ['credits' => (int) $data['cfu_ects']]);
            }
        }
    }

    private function assertCourseCodeUnique(string $programId, string $code, ?string $ignoreId): void
    {
        $query = CourseModule::query()->where('degree_program_id', $programId)->where('code', $code);

        if ($ignoreId !== null) {
            $query->where('id', '!=', $ignoreId);
        }

        if ($query->exists()) {
            throw UniversitySisException::because('duplicate_course', ['code' => $code]);
        }
    }

    private function hoursPerCredit(DegreeProgram $program): int
    {
        return $program->jurisdiction === Jurisdiction::It ? 25 : 30;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function programAttributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'code', 'name', 'level', 'jurisdiction', 'ministerial_class', 'sius_federal_code', 'academic_year_cohort', 'required_credits_cfu_ects', 'standard_duration_years',
            'degree_scale', 'graduation_formula', 'credit_rules', 'tuition_config', 'field_group', 'host_canton', 'creditor_fiscal_code', 'creditor_iban', 'is_active',
        ]));
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function courseAttributes(array $data): array
    {
        return array_intersect_key($data, array_flip([
            'degree_program_id', 'code', 'name', 'ssd', 'cfu_ects', 'workload_hours', 'academic_year', 'semester', 'taf_or_category', 'is_mandatory', 'teacher_id', 'teacher_name', 'is_active',
        ]));
    }
}
