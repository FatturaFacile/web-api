<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\ValueObjects;

use Modules\MultiEchelonInventory\Domain\Enums\AbcCriterion;

/**
 * The optimization policy a company gets until it configures its own (and the template the reference seeder stores): ABC 80 / 15 / 5 on revenue
 * over 12 months, XYZ at CV 0.5 and 1.0, the 9-quadrant target service levels, 60 excess stock days.
 */
final class PolicyDefaults
{
    /** @var array<string, float> target service level in percent per quadrant */
    public const array SERVICE_LEVELS = [
        'AX' => 99.0, 'AY' => 98.0, 'AZ' => 95.0,
        'BX' => 97.0, 'BY' => 95.0, 'BZ' => 92.0,
        'CX' => 92.0, 'CY' => 90.0, 'CZ' => 85.0,
    ];

    /**
     * @return array<string, mixed>
     */
    public static function attributes(): array
    {
        return [
            'abc_criterion' => AbcCriterion::Revenue->value,
            'abc_a_pct' => 80.0,
            'abc_b_pct' => 15.0,
            'abc_c_pct' => 5.0,
            'lookback_months' => 12,
            'xyz_x_max_cv' => 0.5,
            'xyz_y_max_cv' => 1.0,
            'intermittent_zero_ratio' => 0.6,
            'croston_alpha' => 0.2,
            'service_levels' => self::SERVICE_LEVELS,
            'excess_stock_days' => 60,
            'ordering_cost' => 50.0,
            'holding_cost_rate_pct' => 20.0,
            'review_period_days' => 30,
            'default_lead_time_days' => 14,
            'is_active' => true,
        ];
    }
}
