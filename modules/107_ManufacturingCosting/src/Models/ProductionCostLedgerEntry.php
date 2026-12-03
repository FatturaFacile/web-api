<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;

/**
 * One immutable WIP posting of a production order: its source document, quantity, standard against actual rate and amount, the change of the WIP balance
 * and the General Ledger journal entry that posted it. An entry is never updated nor deleted; a correction is a new entry of the opposite sign.
 *
 * @property string $cost_ledger_id
 * @property string $production_order_id
 * @property LedgerEntryType $entry_type
 * @property Carbon $posting_date
 * @property string|null $source_type
 * @property string|null $source_id
 * @property string|null $mfg_item_id
 * @property string|null $work_center_id
 * @property string $quantity
 * @property string $standard_rate
 * @property string $actual_rate
 * @property string $standard_amount
 * @property string $actual_amount
 * @property string $wip_delta
 * @property string $wip_balance_after
 * @property string|null $journal_entry_id
 * @property string|null $description
 * @property string|null $created_by
 */
final class ProductionCostLedgerEntry extends BaseEnterpriseModel
{
    public const UPDATED_AT = null;

    protected $table = 'production_cost_ledger_entries';

    protected static function booted(): void
    {
        self::updating(static function (): void {
            throw ManufacturingCostingException::conflict('ledger_entry_immutable');
        });
        self::deleting(static function (): void {
            throw ManufacturingCostingException::conflict('ledger_entry_immutable');
        });
    }

    protected function casts(): array
    {
        return [
            'entry_type' => LedgerEntryType::class,
            'posting_date' => 'date:Y-m-d',
            'quantity' => 'decimal:4',
            'standard_rate' => 'decimal:6',
            'actual_rate' => 'decimal:6',
            'standard_amount' => 'decimal:4',
            'actual_amount' => 'decimal:4',
            'wip_delta' => 'decimal:4',
            'wip_balance_after' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<ProductionOrderCostLedger, $this>
     */
    public function ledger(): BelongsTo
    {
        return $this->belongsTo(ProductionOrderCostLedger::class, 'cost_ledger_id');
    }
}
