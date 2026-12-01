<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * @property string $code
 * @property string|null $track_code
 */
class SchoolClass extends BaseSchoolModel
{
    protected $table = 'school_classes';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'code',
        'name',
        'school_level',
        'section',
        'track_code',
        'capacity',
        'homeroom_teacher_id',
    ];

    protected $casts = [
        'capacity' => 'integer',
    ];

    /**
     * @return BelongsTo<AcademicYear, $this>
     */
    public function academicYear(): BelongsTo
    {
        return $this->belongsTo(AcademicYear::class, 'academic_year_id');
    }

    /**
     * @return HasMany<TeacherAssignment, $this>
     */
    public function teacherAssignments(): HasMany
    {
        return $this->hasMany(TeacherAssignment::class, 'class_id');
    }

    /**
     * @return HasMany<StudentEnrollmentContract, $this>
     */
    public function enrollments(): HasMany
    {
        return $this->hasMany(StudentEnrollmentContract::class, 'class_id');
    }
}
