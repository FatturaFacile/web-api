<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\FxHedgingTreasury\Domain\Enums\EntryEvent;
use Modules\FxHedgingTreasury\Domain\Enums\EntryStatus;

/**
 * Accounting entry generated for a derivative event (valuation, settlement, recycling): proposed, then posted to the general ledger.
 *
 * @property string $contract_id
 * @property string|null $allocation_id
 * @property string|null $valuation_id
 * @property EntryEvent $event_type
 * @property CarbonInterface $entry_date
 * @property string $standard
 * @property string $jurisdiction
 * @property string $description
 * @property array $lines
 * @property string $total_amount
 * @property EntryStatus $status
 * @property string|null $journal_entry_id
 * @property CarbonInterface|null $posted_at
 */
final class AccountingEntry extends BaseEnterpriseModel
{
    protected $table = 'fxh_accounting_entries';

    protected function casts(): array
    {
        return [
            'event_type' => EntryEvent::class,
            'status' => EntryStatus::class,
            'entry_date' => 'date',
            'lines' => 'array',
            'total_amount' => 'decimal:2',
            'posted_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<FxHedgingDerivativeContract, $this> */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(FxHedgingDerivativeContract::class, 'contract_id');
    }
}
