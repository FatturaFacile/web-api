<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Time and attendance: ordinary and overtime hours from the attendance records (regular_hours, overtime_hours), paid hours not worked from the approved
 * leave requests (leave_hours, criteria `leave_category`: vacation, sick or maternity) and the hours lost to short-time work / CIG from the payroll
 * short-time claims (short_time_hours).
 */
final class TimeAttendanceExtractor extends AbstractExtractor
{
    /** @var array<string, list<string>> */
    private const array LEAVE_CATEGORIES = [
        'vacation' => ['vacation', 'holiday', 'annual', 'ferie'],
        'sick' => ['sick', 'illness', 'sickness', 'malattia'],
        'maternity' => ['maternity', 'paternity', 'parental', 'maternita'],
    ];

    public function domain(): SourceDomain
    {
        return SourceDomain::HR_TIME_ATTENDANCE;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return LineageKind::TIME;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return match ($spec->metric()) {
            'leave_hours' => [$this->col('employee_number'), $this->col('employee'), $this->col('reference'), $this->col('event_date', 'date'), $this->col('category'), $this->col('amount', 'number')],
            'short_time_hours' => [$this->col('employee_number'), $this->col('employee'), $this->col('period'), $this->col('amount', 'number')],
            default => [$this->col('employee_number'), $this->col('employee'), $this->col('event_date', 'date'), $this->col('amount', 'number')],
        };
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if (! $this->hasTables(['hr_attendance_records', 'hr_leave_requests', 'hr_leave_types', 'hr_employees', 'payroll_short_time_claims', 'payroll_short_time_lines'])) {
            return null;
        }

        return match ($spec->metric()) {
            'regular_hours' => $this->attendance($spec, 'COALESCE(a.regular_hours, 0)'),
            'overtime_hours' => $this->attendance($spec, 'COALESCE(a.overtime_hours, 0)'),
            'leave_hours' => $this->leave($spec),
            'short_time_hours' => $this->shortTime($spec),
            default => null,
        };
    }

    private function attendance(ExtractionSpec $spec, string $amount): Builder
    {
        return $this->table('hr_attendance_records', 'a', $spec)
            ->leftJoin('hr_employees as e', 'e.id', '=', 'a.employee_id')
            ->whereBetween('a.work_date', [$spec->fromDate(), $spec->toDate()])
            ->selectRaw("a.id as id, a.employee_id as subject_key, e.employee_number as employee_number, e.full_name as employee, a.work_date as event_date, {$amount} as amount");
    }

    private function leave(ExtractionSpec $spec): Builder
    {
        $categories = self::LEAVE_CATEGORIES[(string) $spec->criterion('leave_category', 'vacation')] ?? [];

        return $this->table('hr_leave_requests', 'lr', $spec)
            ->join('hr_leave_types as lt', 'lt.id', '=', 'lr.leave_type_id')
            ->leftJoin('hr_employees as e', 'e.id', '=', 'lr.employee_id')
            ->where('lr.status', 'approved')
            ->whereBetween('lr.start_date', [$spec->fromDate(), $spec->toDate()])
            ->whereRaw('LOWER(lt.category) IN ('.implode(',', array_fill(0, max(1, count($categories)), '?')).')', $categories === [] ? [''] : $categories)
            ->selectRaw('lr.id as id, lr.employee_id as subject_key, e.employee_number as employee_number, e.full_name as employee, lr.request_number as reference, lr.start_date as event_date, lt.name as category, COALESCE(lr.total_hours, lr.total_days * 8, 0) as amount');
    }

    private function shortTime(ExtractionSpec $spec): Builder
    {
        return $this->table('payroll_short_time_lines', 'l', $spec)
            ->join('payroll_short_time_claims as c', 'c.id', '=', 'l.short_time_claim_id')
            ->leftJoin('hr_employees as e', 'e.id', '=', 'l.employee_id')
            ->whereNotIn('c.status', ['draft', 'rejected'])
            ->whereRaw('(c.year * 100 + c.month) BETWEEN ? AND ?', [(int) $spec->from->format('Ym'), (int) $spec->to->format('Ym')])
            ->selectRaw('l.id as id, l.employee_id as subject_key, e.employee_number as employee_number, e.full_name as employee, (c.year * 100 + c.month) as period, COALESCE(l.lost_hours, 0) as amount');
    }
}
