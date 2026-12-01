<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

class SchoolClassLesson extends BaseSchoolModel
{
    protected $table = 'school_class_lessons';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'class_id',
        'subject_id',
        'teacher_id',
        'lesson_date',
        'hour_slot',
        'topic_covered',
        'homework_assigned',
        'disciplinary_notes',
        'signed_at',
    ];

    protected $casts = [
        'lesson_date' => 'date',
        'hour_slot' => 'integer',
        'signed_at' => 'datetime',
    ];

    /**
     * @return BelongsTo<SchoolClass, $this>
     */
    public function schoolClass(): BelongsTo
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    /**
     * @return BelongsTo<SchoolSubject, $this>
     */
    public function subject(): BelongsTo
    {
        return $this->belongsTo(SchoolSubject::class, 'subject_id');
    }

    /**
     * @return HasMany<ClassAttendanceLog, $this>
     */
    public function attendanceLogs(): HasMany
    {
        return $this->hasMany(ClassAttendanceLog::class, 'lesson_id');
    }
}
