<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

class StudentGrade extends BaseSchoolModel
{
    protected $table = 'school_student_grades';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'student_id',
        'class_id',
        'subject_id',
        'teacher_id',
        'term_period',
        'grading_system',
        'raw_value',
        'numeric_score',
        'weight',
        'category',
        'notes',
        'graded_at',
    ];

    protected $casts = [
        'numeric_score' => 'float',
        'weight' => 'float',
        'graded_at' => 'datetime',
    ];

    /**
     * @return BelongsTo<Student, $this>
     */
    public function student(): BelongsTo
    {
        return $this->belongsTo(Student::class, 'student_id');
    }

    /**
     * @return BelongsTo<SchoolSubject, $this>
     */
    public function subject(): BelongsTo
    {
        return $this->belongsTo(SchoolSubject::class, 'subject_id');
    }
}
