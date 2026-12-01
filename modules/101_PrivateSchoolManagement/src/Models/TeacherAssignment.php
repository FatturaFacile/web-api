<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

class TeacherAssignment extends BaseSchoolModel
{
    protected $table = 'school_teacher_assignments';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'class_id',
        'subject_id',
        'teacher_id',
        'weekly_hours',
        'is_council_member',
    ];

    protected $casts = [
        'weekly_hours' => 'integer',
        'is_council_member' => 'boolean',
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
}
