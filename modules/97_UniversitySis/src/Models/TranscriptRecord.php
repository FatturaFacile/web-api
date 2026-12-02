<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\UniversitySis\Domain\Enums\TranscriptOrigin;

/**
 * Entry of the official, immutable electronic booklet (libretto elettronico).
 *
 * @property string $student_career_id
 * @property string $course_module_id
 * @property ?string $exam_session_id
 * @property int $credits_cfu_ects
 * @property string $grade_numeric
 * @property string $grade_display
 * @property bool $cum_laude
 * @property CarbonInterface $recorded_date
 * @property TranscriptOrigin $origin
 * @property ?string $feq_verification_hash
 */
final class TranscriptRecord extends BaseEnterpriseModel
{
    protected $table = 'uni_transcript_records';

    protected function casts(): array
    {
        return [
            'credits_cfu_ects' => 'integer',
            'grade_numeric' => 'decimal:2',
            'cum_laude' => 'boolean',
            'recorded_date' => 'date',
            'origin' => TranscriptOrigin::class,
        ];
    }

    /**
     * @return BelongsTo<CourseModule, $this>
     */
    public function course(): BelongsTo
    {
        return $this->belongsTo(CourseModule::class, 'course_module_id');
    }
}
