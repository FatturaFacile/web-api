<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * @property string|null $fiscal_code
 * @property float $payer_allocation_percent
 * @property bool $tax_730_opt_out
 */
class StudentGuardian extends BaseSchoolModel
{
    protected $table = 'school_student_guardians';

    protected $fillable = [
        'tenant_id',
        'student_id',
        'first_name',
        'last_name',
        'relationship',
        'email',
        'phone',
        'fiscal_code',
        'payer_allocation_percent',
        'is_primary_payer',
        'tax_730_opt_out',
        'user_id',
    ];

    protected $casts = [
        'payer_allocation_percent' => 'float',
        'is_primary_payer' => 'boolean',
        'tax_730_opt_out' => 'boolean',
    ];

    /**
     * @return BelongsTo<Student, $this>
     */
    public function student(): BelongsTo
    {
        return $this->belongsTo(Student::class, 'student_id');
    }
}
