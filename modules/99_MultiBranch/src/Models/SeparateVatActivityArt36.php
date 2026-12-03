<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\MultiBranch\Domain\Enums\Art36RegimeType;

/**
 * A separate VAT activity (attività separata, Art. 36 DPR 633/72): own registers, own periodic settlement and own pro-rata deduction.
 *
 * @property string $activity_code
 * @property string|null $ateco_code
 * @property string $description
 * @property Art36RegimeType $regime_type
 * @property float $pro_rata_deduction_pct
 * @property bool $is_main_activity
 * @property bool $is_active
 * @property string|null $created_by
 */
final class SeparateVatActivityArt36 extends BaseEnterpriseModel
{
    protected $table = 'separate_vat_activities_art36';

    protected function casts(): array
    {
        return [
            'regime_type' => Art36RegimeType::class,
            'pro_rata_deduction_pct' => 'float',
            'is_main_activity' => 'boolean',
            'is_active' => 'boolean',
        ];
    }
}
