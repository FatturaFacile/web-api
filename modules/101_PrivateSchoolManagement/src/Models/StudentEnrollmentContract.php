<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Aggregate Root: StudentEnrollmentContract
 *
 * @property string $academic_year_id
 * @property string $student_id
 * @property string $class_id
 * @property string $school_level
 * @property string $status
 * @property int $net_annual_total_cents
 * @property int $installment_count
 * @property bool $arrears_locked
 * @property string|null $arrears_override_by
 * @property string|null $arrears_override_reason
 * @property CarbonInterface|null $arrears_override_at
 * @property string $fiscal_regime
 */
class StudentEnrollmentContract extends BaseSchoolModel
{
    protected $table = 'school_enrollment_contracts';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'student_id',
        'class_id',
        'contract_number',
        'school_level',
        'status',
        'annual_tuition_cents',
        'sibling_discount_cents',
        'scholarship_cents',
        'boarding_package_cents',
        'optional_services_cents',
        'net_annual_total_cents',
        'installment_count',
        'arrears_locked',
        'arrears_override_by',
        'arrears_override_reason',
        'arrears_override_at',
        'fiscal_regime',
    ];

    protected $casts = [
        'annual_tuition_cents' => 'integer',
        'sibling_discount_cents' => 'integer',
        'scholarship_cents' => 'integer',
        'boarding_package_cents' => 'integer',
        'optional_services_cents' => 'integer',
        'net_annual_total_cents' => 'integer',
        'installment_count' => 'integer',
        'arrears_locked' => 'boolean',
        'arrears_override_at' => 'datetime',
    ];

    /**
     * @return BelongsTo<AcademicYear, $this>
     */
    public function academicYear(): BelongsTo
    {
        return $this->belongsTo(AcademicYear::class, 'academic_year_id');
    }

    /**
     * @return BelongsTo<Student, $this>
     */
    public function student(): BelongsTo
    {
        return $this->belongsTo(Student::class, 'student_id');
    }

    /**
     * @return BelongsTo<SchoolClass, $this>
     */
    public function schoolClass(): BelongsTo
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    /**
     * @return HasMany<OptionalService, $this>
     */
    public function optionalServices(): HasMany
    {
        return $this->hasMany(OptionalService::class, 'contract_id');
    }

    /**
     * @return HasMany<SchoolTuitionInstallment, $this>
     */
    public function installments(): HasMany
    {
        return $this->hasMany(SchoolTuitionInstallment::class, 'contract_id');
    }

    /**
     * @return HasMany<MeteredConsumption, $this>
     */
    public function meteredConsumptions(): HasMany
    {
        return $this->hasMany(MeteredConsumption::class, 'contract_id');
    }
}
