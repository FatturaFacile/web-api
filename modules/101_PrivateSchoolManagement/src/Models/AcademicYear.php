<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\HasMany;

class AcademicYear extends BaseSchoolModel
{
    protected $table = 'school_academic_years';

    protected $fillable = [
        'tenant_id',
        'code',
        'name',
        'start_date',
        'end_date',
        'is_active',
        'grading_system',
    ];

    protected $casts = [
        'start_date' => 'date',
        'end_date' => 'date',
        'is_active' => 'boolean',
    ];

    /**
     * @return HasMany<SchoolClass, $this>
     */
    public function classes(): HasMany
    {
        return $this->hasMany(SchoolClass::class, 'academic_year_id');
    }
}
