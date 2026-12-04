<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\UniversitySis\Domain\Enums\DegreeLevel;
use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;

/**
 * Degree program of a cohort (Italian laurea class or Swiss BSc/MSc) with its credit rule groups, grading scale and graduation formula.
 *
 * @property string $code
 * @property string $name
 * @property DegreeLevel $level
 * @property Jurisdiction $jurisdiction
 * @property ?string $ministerial_class
 * @property ?string $sius_federal_code
 * @property string $academic_year_cohort
 * @property int $required_credits_cfu_ects
 * @property int $standard_duration_years
 * @property GradeScale $degree_scale
 * @property ?array $graduation_formula
 * @property ?array $credit_rules
 * @property ?array $tuition_config
 * @property ?string $field_group
 * @property ?string $host_canton
 * @property ?string $creditor_fiscal_code
 * @property ?string $creditor_iban
 * @property bool $is_active
 */
final class DegreeProgram extends BaseEnterpriseModel
{
    protected $table = 'uni_degree_programs';

    protected function casts(): array
    {
        return [
            'level' => DegreeLevel::class,
            'jurisdiction' => Jurisdiction::class,
            'required_credits_cfu_ects' => 'integer',
            'standard_duration_years' => 'integer',
            'degree_scale' => GradeScale::class,
            'graduation_formula' => 'array',
            'credit_rules' => 'array',
            'tuition_config' => 'array',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<CourseModule, $this>
     */
    public function courses(): HasMany
    {
        return $this->hasMany(CourseModule::class, 'degree_program_id');
    }
}
