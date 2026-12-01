<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * @property string $class_id
 * @property string $student_id
 * @property string $status
 */
class ClassAttendanceLog extends BaseSchoolModel
{
    protected $table = 'school_attendance_logs';

    protected $fillable = [
        'tenant_id',
        'lesson_id',
        'student_id',
        'class_id',
        'attendance_date',
        'status',
        'recorded_at',
        'parent_notified_at',
        'justification_reason',
        'justification_notes',
        'justification_status',
        'justified_by_guardian_id',
        'reviewed_by_teacher_id',
        'reviewed_at',
    ];

    protected $casts = [
        'attendance_date' => 'date',
        'recorded_at' => 'datetime',
        'parent_notified_at' => 'datetime',
        'reviewed_at' => 'datetime',
    ];

    /**
     * @return BelongsTo<Student, $this>
     */
    public function student(): BelongsTo
    {
        return $this->belongsTo(Student::class, 'student_id');
    }
}
