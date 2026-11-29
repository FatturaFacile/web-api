<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\NutritionPractice\Domain\Enums\Jurisdiction;
use Modules\NutritionPractice\Domain\Enums\PractitionerCategory;

/**
 * Fiscal profile of the practice (one per company): Italian ENPAB / ENPAM, art. 10 n. 18, stamp duty and Sistema TS; Swiss ZSR, GLN, canton and tax point value.
 *
 * @property Jurisdiction $jurisdiction
 * @property PractitionerCategory $practitioner_category
 * @property string|null $cassa_rate_override
 * @property string|null $wellness_vat_rate
 * @property bool $bollo_charged_to_patient
 * @property bool $sistema_ts_enabled
 * @property string|null $professional_register_number
 * @property string|null $zsr_number
 * @property string|null $gln
 * @property string|null $canton
 * @property string|null $tax_point_value
 */
final class BillingProfile extends BaseEnterpriseModel
{
    protected $table = 'nutrition_billing_profiles';

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'practitioner_category' => PractitionerCategory::class,
            'bollo_charged_to_patient' => 'boolean',
            'sistema_ts_enabled' => 'boolean',
            'cassa_rate_override' => 'decimal:2',
            'wellness_vat_rate' => 'decimal:2',
            'tax_point_value' => 'decimal:4',
        ];
    }
}
