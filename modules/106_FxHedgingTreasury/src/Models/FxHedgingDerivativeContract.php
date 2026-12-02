<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\FxHedgingTreasury\Domain\Enums\ContractStatus;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;

/**
 * FX derivative contract (forward outright, swap, option collar) with its designation, notional and cumulative valuation.
 *
 * @property string|null $company_id
 * @property string $contract_code
 * @property string|null $bank_counterparty_id
 * @property string|null $bank_counterparty_name
 * @property InstrumentType $instrument_type
 * @property HedgePurpose $hedge_purpose
 * @property string $buy_currency
 * @property string $sell_currency
 * @property string $notional_amount
 * @property string $forward_strike_rate
 * @property string|null $spot_rate_at_inception
 * @property string $swap_points
 * @property string|null $option_cap_rate
 * @property string|null $option_floor_rate
 * @property CarbonInterface $trade_date
 * @property CarbonInterface $value_date
 * @property CarbonInterface $maturity_date
 * @property ContractStatus $status
 * @property string $jurisdiction
 * @property string $reporting_currency
 * @property string|null $hedged_item_description
 * @property string|null $hedge_documentation
 * @property string $allocated_notional
 * @property string $settled_notional
 * @property string $mark_to_market_fair_value
 * @property string $carrying_amount
 * @property CarbonInterface|null $last_mtm_valuation_date
 * @property string $effective_portion_mtm
 * @property string $ineffective_portion_mtm
 */
final class FxHedgingDerivativeContract extends BaseEnterpriseModel
{
    protected $table = 'fxh_derivative_contracts';

    protected function casts(): array
    {
        return [
            'instrument_type' => InstrumentType::class,
            'hedge_purpose' => HedgePurpose::class,
            'status' => ContractStatus::class,
            'notional_amount' => 'decimal:2',
            'forward_strike_rate' => 'decimal:8',
            'spot_rate_at_inception' => 'decimal:8',
            'swap_points' => 'decimal:8',
            'option_cap_rate' => 'decimal:8',
            'option_floor_rate' => 'decimal:8',
            'trade_date' => 'date',
            'value_date' => 'date',
            'maturity_date' => 'date',
            'last_mtm_valuation_date' => 'date',
            'allocated_notional' => 'decimal:2',
            'settled_notional' => 'decimal:2',
            'mark_to_market_fair_value' => 'decimal:2',
            'carrying_amount' => 'decimal:2',
            'effective_portion_mtm' => 'decimal:2',
            'ineffective_portion_mtm' => 'decimal:2',
        ];
    }

    /** @return HasMany<ContractAllocation, $this> */
    public function allocations(): HasMany
    {
        return $this->hasMany(ContractAllocation::class, 'contract_id');
    }

    /** @return HasMany<Valuation, $this> */
    public function valuations(): HasMany
    {
        return $this->hasMany(Valuation::class, 'contract_id');
    }

    /** @return HasMany<AccountingEntry, $this> */
    public function accountingEntries(): HasMany
    {
        return $this->hasMany(AccountingEntry::class, 'contract_id');
    }
}
