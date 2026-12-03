<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\FxHedgingTreasury\Domain\Enums\AllocationStatus;
use Modules\FxHedgingTreasury\Domain\Enums\CommercialItemType;

/**
 * Allocation of an FX contract (full or partial notional) to a customer / supplier invoice or an order: the forward rate locked in for it.
 *
 * @property string $contract_id
 * @property CommercialItemType $item_type
 * @property string $item_id
 * @property string|null $item_reference
 * @property string $item_currency
 * @property CarbonInterface|null $item_due_date
 * @property string $allocated_amount
 * @property string $allocated_notional
 * @property string $locked_rate
 * @property AllocationStatus $status
 * @property string $settled_amount
 * @property CarbonInterface|null $settlement_date
 * @property string|null $settlement_spot_rate
 * @property string|null $hedged_value_reporting
 * @property string|null $unhedged_value_reporting
 * @property string|null $realized_result
 */
final class ContractAllocation extends BaseEnterpriseModel
{
    protected $table = 'fxh_contract_allocations';

    protected function casts(): array
    {
        return [
            'item_type' => CommercialItemType::class,
            'status' => AllocationStatus::class,
            'item_due_date' => 'date',
            'allocated_amount' => 'decimal:2',
            'allocated_notional' => 'decimal:2',
            'locked_rate' => 'decimal:8',
            'settled_amount' => 'decimal:2',
            'settlement_date' => 'date',
            'settlement_spot_rate' => 'decimal:8',
            'hedged_value_reporting' => 'decimal:2',
            'unhedged_value_reporting' => 'decimal:2',
            'realized_result' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<FxHedgingDerivativeContract, $this> */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(FxHedgingDerivativeContract::class, 'contract_id');
    }
}
