<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

class SchoolSubject extends BaseSchoolModel
{
    protected $table = 'school_subjects';

    protected $fillable = [
        'tenant_id',
        'code',
        'name',
        'school_level',
        'default_weight',
        'is_mandatory',
    ];

    protected $casts = [
        'default_weight' => 'float',
        'is_mandatory' => 'boolean',
    ];
}
