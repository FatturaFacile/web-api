<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

class MinisterialExport extends BaseSchoolModel
{
    protected $table = 'school_ministerial_exports';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'export_type',
        'format',
        'tax_year',
        'record_count',
        'total_amount_cents',
        'validation_warnings_json',
        'file_name',
        'content_payload',
        'generated_by',
        'generated_at',
    ];

    protected $casts = [
        'tax_year' => 'integer',
        'record_count' => 'integer',
        'total_amount_cents' => 'integer',
        'generated_at' => 'datetime',
    ];
}
