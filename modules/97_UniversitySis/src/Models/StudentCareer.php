<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\UniversitySis\Domain\Enums\EnrollmentStatus;

/**
 * Student career: identity, enrollment status, tax data and the running grade point averages.
 *
 * @property ?string $matricola_number
 * @property ?string $sius_federal_id_ch
 * @property ?string $contact_id
 * @property ?string $user_id
 * @property string $first_name
 * @property string $last_name
 * @property ?CarbonInterface $birth_date
 * @property ?string $fiscal_code
 * @property ?string $email
 * @property string $degree_program_id
 * @property int $cohort_year
 * @property EnrollmentStatus $enrollment_status
 * @property ?string $admission_score
 * @property ?int $admission_rank
 * @property string $tax_domicile_country
 * @property ?string $swiss_canton_of_origin
 * @property ?string $isee_u_value
 * @property ?string $isee_u_protocol_inps
 * @property ?string $arithmetic_gpa
 * @property ?string $weighted_gpa
 * @property ?string $projected_graduation_base
 * @property int $earned_credits_cfu_ects
 */
final class StudentCareer extends BaseEnterpriseModel
{
    protected $table = 'uni_student_careers';

    protected function casts(): array
    {
        return [
            'birth_date' => 'date',
            'cohort_year' => 'integer',
            'enrollment_status' => EnrollmentStatus::class,
            'admission_score' => 'decimal:2',
            'admission_rank' => 'integer',
            'isee_u_value' => 'decimal:2',
            'arithmetic_gpa' => 'decimal:3',
            'weighted_gpa' => 'decimal:3',
            'projected_graduation_base' => 'decimal:2',
            'earned_credits_cfu_ects' => 'integer',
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
