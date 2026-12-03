<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * @property string $student_code
 * @property string $first_name
 * @property string $last_name
 * @property CarbonInterface $birth_date
 * @property string|null $fiscal_code
 * @property string $nationality
 * @property bool $bes_flag
 * @property bool $disability_flag
 */
class Student extends BaseSchoolModel
{
    protected $table = 'school_students';

    protected $fillable = [
        'tenant_id',
        'student_code',
        'first_name',
        'last_name',
        'birth_date',
        'fiscal_code',
        'nationality',
        'bes_flag',
        'disability_flag',
        'health_notes',
        'user_id',
    ];

    protected $casts = [
        'birth_date' => 'date',
        'bes_flag' => 'boolean',
        'disability_flag' => 'boolean',
    ];

    /**
     * @return HasMany<StudentGuardian, $this>
     */
    public function guardians(): HasMany
    {
        return $this->hasMany(StudentGuardian::class, 'student_id');
    }

    /**
     * @return HasMany<StudentEnrollmentContract, $this>
     */
    public function enrollmentContracts(): HasMany
    {
        return $this->hasMany(StudentEnrollmentContract::class, 'student_id');
    }
}
