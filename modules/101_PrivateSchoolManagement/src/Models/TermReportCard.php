<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Aggregate Root: TermReportCard
 *
 * @property string $student_id
 * @property string $class_id
 * @property string $outcome
 * @property string $status
 * @property CarbonInterface|null $published_at
 * @property CarbonInterface|null $family_read_at
 */
class TermReportCard extends BaseSchoolModel
{
    protected $table = 'school_report_cards';

    protected $fillable = [
        'tenant_id',
        'academic_year_id',
        'student_id',
        'class_id',
        'term_period',
        'status',
        'conduct_grade',
        'school_credits',
        'global_evaluation',
        'outcome',
        'principal_signature_hash',
        'signed_by_principal_id',
        'signed_at',
        'published_at',
        'family_read_at',
    ];

    protected $casts = [
        'conduct_grade' => 'float',
        'school_credits' => 'integer',
        'signed_at' => 'datetime',
        'published_at' => 'datetime',
        'family_read_at' => 'datetime',
    ];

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
     * @return HasMany<ReportCardSubject, $this>
     */
    public function subjects(): HasMany
    {
        return $this->hasMany(ReportCardSubject::class, 'report_card_id');
    }
}
