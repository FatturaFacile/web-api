<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;
use Modules\UniversitySis\Domain\Enums\PaymentStatus;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Models\CourseModule;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\ExamBooking;
use Modules\UniversitySis\Models\ExamSession;
use Modules\UniversitySis\Models\MobilityAgreement;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\StudyPlan;
use Modules\UniversitySis\Models\ThesisGraduation;
use Modules\UniversitySis\Models\TuitionFee;

/**
 * Reads of the student information system: the finders (a missing record is a 404 problem) and the filtered lists of the registrar and teacher consoles.
 */
final class UniversityQueries
{
    public function program(string $id): DegreeProgram
    {
        return DegreeProgram::query()->find($id) ?? throw UniversitySisException::because('program_not_found', [], 404);
    }

    public function course(string $id): CourseModule
    {
        return CourseModule::query()->find($id) ?? throw UniversitySisException::because('course_not_found', [], 404);
    }

    public function career(string $id): StudentCareer
    {
        return StudentCareer::query()->find($id) ?? throw UniversitySisException::because('career_not_found', [], 404);
    }

    public function session(string $id): ExamSession
    {
        return ExamSession::query()->find($id) ?? throw UniversitySisException::because('session_not_found', [], 404);
    }

    public function booking(string $id): ExamBooking
    {
        return ExamBooking::query()->find($id) ?? throw UniversitySisException::because('booking_not_found', [], 404);
    }

    public function plan(string $id): StudyPlan
    {
        return StudyPlan::query()->find($id) ?? throw UniversitySisException::because('plan_not_found', [], 404);
    }

    public function fee(string $id): TuitionFee
    {
        return TuitionFee::query()->find($id) ?? throw UniversitySisException::because('fee_not_found', [], 404);
    }

    public function mobility(string $id): MobilityAgreement
    {
        return MobilityAgreement::query()->find($id) ?? throw UniversitySisException::because('mobility_not_found', [], 404);
    }

    public function thesis(string $id): ThesisGraduation
    {
        return ThesisGraduation::query()->find($id) ?? throw UniversitySisException::because('thesis_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $filters  jurisdiction, level, is_active, q
     * @return LengthAwarePaginator<int, DegreeProgram>
     */
    public function programs(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = DegreeProgram::query();
        $this->equals($query, $filters, ['jurisdiction', 'level']);

        if (($filters['is_active'] ?? '') !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        $this->search($query, $filters, ['name', 'code']);

        return $query->orderBy('name')->orderBy('academic_year_cohort')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  degree_program_id, academic_year, semester, taf_or_category, teacher_id, q
     * @return LengthAwarePaginator<int, CourseModule>
     */
    public function courses(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = CourseModule::query();
        $this->equals($query, $filters, ['degree_program_id', 'academic_year', 'semester', 'taf_or_category', 'teacher_id']);
        $this->search($query, $filters, ['name', 'code']);

        return $query->orderBy('academic_year')->orderBy('semester')->orderBy('code')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  degree_program_id, enrollment_status, cohort_year, q
     * @return LengthAwarePaginator<int, StudentCareer>
     */
    public function careers(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = StudentCareer::query();
        $this->equals($query, $filters, ['degree_program_id', 'enrollment_status', 'cohort_year', 'user_id']);
        $this->search($query, $filters, ['last_name', 'first_name', 'matricola_number']);

        if (($filters['order'] ?? '') === 'admission') {
            $query->orderByRaw('admission_rank IS NULL')->orderBy('admission_rank');
        }

        return $query->orderBy('last_name')->orderBy('first_name')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  student_career_id, status, academic_year
     * @return LengthAwarePaginator<int, StudyPlan>
     */
    public function plans(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = StudyPlan::query();
        $this->equals($query, $filters, ['student_career_id', 'status', 'academic_year']);

        return $query->orderByDesc('academic_year')->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  student_career_id, academic_year, payment_status, regime, component, overdue
     * @return LengthAwarePaginator<int, TuitionFee>
     */
    public function fees(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = TuitionFee::query();
        $this->equals($query, $filters, ['student_career_id', 'academic_year', 'payment_status', 'regime', 'component']);

        if (filter_var($filters['overdue'] ?? false, FILTER_VALIDATE_BOOLEAN)) {
            $query->where('payment_status', PaymentStatus::Overdue->value);
        }

        return $query->orderBy('due_date')->orderBy('installment_number')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  course_module_id, status, academic_year, teacher_id, upcoming
     * @return LengthAwarePaginator<int, ExamSession>
     */
    public function sessions(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ExamSession::query()->with('course');
        $this->equals($query, $filters, ['course_module_id', 'status', 'academic_year']);

        if (($filters['teacher_id'] ?? '') !== '') {
            $query->whereHas('course', static fn (Builder $q) => $q->where('teacher_id', (string) $filters['teacher_id']));
        }

        if (filter_var($filters['upcoming'] ?? false, FILTER_VALIDATE_BOOLEAN)) {
            $query->where('exam_date', '>=', now()->startOfDay());
        }

        return $query->orderBy('exam_date')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  status, programme, student_career_id
     * @return LengthAwarePaginator<int, MobilityAgreement>
     */
    public function mobilityAgreements(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = MobilityAgreement::query();
        $this->equals($query, $filters, ['status', 'programme', 'student_career_id']);

        return $query->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  status, student_career_id
     * @return LengthAwarePaginator<int, ThesisGraduation>
     */
    public function theses(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ThesisGraduation::query();
        $this->equals($query, $filters, ['status', 'student_career_id']);

        return $query->orderByDesc('graduation_session_date')->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * The counters of the registrar dashboard.
     *
     * @return array<string, int>
     */
    public function dashboard(): array
    {
        return [
            'programs' => DegreeProgram::query()->where('is_active', true)->count(),
            'students_active' => StudentCareer::query()->whereIn('enrollment_status', [EnrollmentStatus::ActiveInCourse->value, EnrollmentStatus::OutOfCourse->value, EnrollmentStatus::Repeating->value])->count(),
            'pre_enrolled' => StudentCareer::query()->whereIn('enrollment_status', [EnrollmentStatus::PreEnrolled->value, EnrollmentStatus::AdmissionRanked->value])->count(),
            'plans_to_approve' => StudyPlan::query()->where('status', 'submitted')->count(),
            'overdue_installments' => TuitionFee::query()->where('payment_status', PaymentStatus::Overdue->value)->count(),
            'open_sessions' => ExamSession::query()->where('status', 'open_booking')->count(),
            'mobility_pending' => MobilityAgreement::query()->where('status', 'submitted')->count(),
            'graduations_scheduled' => ThesisGraduation::query()->where('status', 'scheduled')->count(),
        ];
    }

    /**
     * @param  Builder<covariant Model>  $query
     * @param  array<string, mixed>  $filters
     * @param  list<string>  $columns
     */
    private function equals(Builder $query, array $filters, array $columns): void
    {
        foreach ($columns as $column) {
            if (($filters[$column] ?? '') !== '') {
                $query->where($column, $filters[$column]);
            }
        }
    }

    /**
     * @param  Builder<covariant Model>  $query
     * @param  array<string, mixed>  $filters
     * @param  list<string>  $columns
     */
    private function search(Builder $query, array $filters, array $columns): void
    {
        $term = trim((string) ($filters['q'] ?? ''));

        if ($term === '') {
            return;
        }

        $like = '%'.mb_strtolower($term).'%';
        $query->where(static function (Builder $inner) use ($columns, $like): void {
            foreach ($columns as $column) {
                $inner->orWhereRaw('LOWER('.$column.') LIKE ?', [$like]);
            }
        });
    }
}
