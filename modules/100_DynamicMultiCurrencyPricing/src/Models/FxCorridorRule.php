<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\BreachDirection;

/**
 * FX pegging corridor of a currency price list: the reference rate, the tolerance on both sides and the consecutive days outside the corridor
 * after which a repricing proposal is raised.
 *
 * @property string $currency_price_list_id
 * @property string $reference_fx_rate
 * @property string $lower_tolerance_pct
 * @property string $upper_tolerance_pct
 * @property int $consecutive_breach_days_threshold
 * @property int $current_breach_streak_days
 * @property BreachDirection|null $last_breach_direction
 * @property CarbonInterface|null $last_evaluated_at
 * @property CarbonInterface|null $last_evaluated_rate_date
 * @property string|null $last_spot_rate
 * @property bool $auto_propose_recalculation
 * @property bool $is_active
 */
final class FxCorridorRule extends BaseEnterpriseModel
{
    protected $table = 'fx_corridor_rules';

    protected function casts(): array
    {
        return [
            'reference_fx_rate' => 'decimal:6',
            'lower_tolerance_pct' => 'decimal:4',
            'upper_tolerance_pct' => 'decimal:4',
            'consecutive_breach_days_threshold' => 'integer',
            'current_breach_streak_days' => 'integer',
            'last_breach_direction' => BreachDirection::class,
            'last_evaluated_at' => 'datetime',
            'last_evaluated_rate_date' => 'date',
            'last_spot_rate' => 'decimal:6',
            'auto_propose_recalculation' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<CurrencyPriceList, $this> */
    public function priceList(): BelongsTo
    {
        return $this->belongsTo(CurrencyPriceList::class, 'currency_price_list_id');
    }
}
