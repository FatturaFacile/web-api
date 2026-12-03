<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\UniversitySis\Domain\Enums\CourseCategory;

/**
 * Academic course or module of a degree program with its credits, workload, rule group and teacher.
 *
 * @property string $degree_program_id
 * @property string $code
 * @property string $name
 * @property ?string $ssd
 * @property int $cfu_ects
 * @property int $workload_hours
 * @property int $academic_year
 * @property int $semester
 * @property CourseCategory $taf_or_category
 * @property bool $is_mandatory
 * @property ?string $teacher_id
 * @property ?string $teacher_name
 * @property bool $is_active
 */
final class CourseModule extends BaseEnterpriseModel
{
    protected $table = 'uni_course_catalog_modules';

    protected function casts(): array
    {
        return [
            'cfu_ects' => 'integer',
            'workload_hours' => 'integer',
            'academic_year' => 'integer',
            'semester' => 'integer',
            'taf_or_category' => CourseCategory::class,
            'is_mandatory' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<DegreeProgram, $this>
     */
    public function program(): BelongsTo
    {
        return $this->belongsTo(DegreeProgram::class, 'degree_program_id');
    }
}
