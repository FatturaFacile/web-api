<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

class ReportCardSubject extends BaseSchoolModel
{
    protected $table = 'school_report_card_subjects';

    protected $fillable = [
        'tenant_id',
        'report_card_id',
        'subject_id',
        'proposed_mark',
        'ratified_mark',
        'teacher_notes',
    ];

    protected $casts = [
        'proposed_mark' => 'float',
        'ratified_mark' => 'float',
    ];

    /**
     * @return BelongsTo<TermReportCard, $this>
     */
    public function reportCard(): BelongsTo
    {
        return $this->belongsTo(TermReportCard::class, 'report_card_id');
    }

    /**
     * @return BelongsTo<SchoolSubject, $this>
     */
    public function subject(): BelongsTo
    {
        return $this->belongsTo(SchoolSubject::class, 'subject_id');
    }
}
