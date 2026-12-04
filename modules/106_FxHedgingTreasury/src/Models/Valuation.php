<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One mark-to-market valuation of a derivative with the split into effective and ineffective portion (audit history and fair value hierarchy).
 *
 * @property string $contract_id
 * @property CarbonInterface $valuation_date
 * @property string $spot_rate
 * @property string $forward_rate
 * @property string $discount_factor
 * @property string $fair_value_sell_currency
 * @property string $fair_value
 * @property string $carrying_amount
 * @property string $hypothetical_fair_value
 * @property string $effective_portion
 * @property string $ineffective_portion
 * @property string|null $offset_ratio
 * @property bool|null $within_corridor
 * @property bool $market_observable
 * @property string $hierarchy_level
 * @property string $reporting_currency
 */
final class Valuation extends BaseEnterpriseModel
{
    protected $table = 'fxh_valuations';

    protected function casts(): array
    {
        return [
            'valuation_date' => 'date',
            'spot_rate' => 'decimal:8',
            'forward_rate' => 'decimal:8',
            'discount_factor' => 'decimal:8',
            'fair_value_sell_currency' => 'decimal:2',
            'fair_value' => 'decimal:2',
            'carrying_amount' => 'decimal:2',
            'hypothetical_fair_value' => 'decimal:2',
            'effective_portion' => 'decimal:2',
            'ineffective_portion' => 'decimal:2',
            'offset_ratio' => 'decimal:2',
            'within_corridor' => 'boolean',
            'market_observable' => 'boolean',
        ];
    }

    /** @return BelongsTo<FxHedgingDerivativeContract, $this> */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(FxHedgingDerivativeContract::class, 'contract_id');
    }
}
