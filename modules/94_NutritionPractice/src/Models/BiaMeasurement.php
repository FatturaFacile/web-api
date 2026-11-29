<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\NutritionPractice\Domain\Enums\VisitType;

/**
 * Anthropometric and bioelectrical impedance visit with the values derived by the clinical engine. The practitioner notes are encrypted at rest.
 *
 * @property string $nutrition_record_id
 * @property string|null $care_package_id
 * @property VisitType $visit_type
 * @property CarbonInterface $measured_at
 * @property string $weight_kg
 * @property string $height_cm
 * @property array<string, float>|null $skinfolds
 * @property string|null $bmi
 * @property string|null $whr
 * @property string|null $whtr
 * @property string|null $fat_mass_kg
 * @property string|null $fat_mass_pct
 * @property string|null $fat_free_mass_kg
 * @property string|null $phase_angle_deg
 * @property string|null $ecw_tbw_ratio
 * @property string|null $hydration_status
 * @property int|null $tdee_kcal
 * @property array<string, mixed>|null $derived
 * @property string|null $practitioner_notes
 */
final class BiaMeasurement extends BaseEnterpriseModel
{
    protected $table = 'bia_measurements';

    protected function casts(): array
    {
        return [
            'visit_type' => VisitType::class,
            'measured_at' => 'datetime',
            'skinfolds' => 'array',
            'derived' => 'array',
            'practitioner_notes' => 'encrypted',
            'weight_kg' => 'decimal:2',
            'height_cm' => 'decimal:1',
            'waist_cm' => 'decimal:1',
            'hip_cm' => 'decimal:1',
            'bmi' => 'decimal:2',
            'whr' => 'decimal:3',
            'whtr' => 'decimal:3',
            'fat_mass_kg' => 'decimal:2',
            'fat_mass_pct' => 'decimal:2',
            'fat_free_mass_kg' => 'decimal:2',
            'fat_free_mass_pct' => 'decimal:2',
            'tbw_liters' => 'decimal:2',
            'ecw_liters' => 'decimal:2',
            'icw_liters' => 'decimal:2',
            'ecw_tbw_ratio' => 'decimal:3',
            'phase_angle_deg' => 'decimal:2',
            'phase_angle_percentile' => 'decimal:1',
        ];
    }

    /** @return BelongsTo<NutritionRecord, $this> */
    public function record(): BelongsTo
    {
        return $this->belongsTo(NutritionRecord::class, 'nutrition_record_id');
    }

    /** @return BelongsTo<CarePackage, $this> */
    public function carePackage(): BelongsTo
    {
        return $this->belongsTo(CarePackage::class, 'care_package_id');
    }
}
