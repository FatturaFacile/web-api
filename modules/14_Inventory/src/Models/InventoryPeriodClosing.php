<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * The monthly closing of a warehouse: the valuation per item frozen at the period end (`lines`), reconciled with the
 * general ledger, after which no movement or valuation change may be dated inside the period. A reopened period keeps
 * its row (and its history in the audit ledger) and is closed again with a new version.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property string $warehouse_id
 * @property string $period YYYY-MM
 * @property Carbon $period_start
 * @property Carbon $period_end
 * @property string $status closed, reopened
 * @property string $accounting_standard kmu, oic, generic
 * @property int $items_count
 * @property string $total_quantity
 * @property string $total_valuation
 * @property string|null $gl_inventory_balance
 * @property string $gl_adjustment
 * @property string|null $journal_entry_id
 * @property int $version
 * @property string|null $closed_by
 * @property Carbon|null $closed_at
 * @property string|null $reopened_by
 * @property Carbon|null $reopened_at
 * @property string|null $reopen_reason
 */
final class InventoryPeriodClosing extends BaseEnterpriseModel
{
    public const string CLOSED = 'closed';

    public const string REOPENED = 'reopened';

    protected $table = 'inventory_period_closings';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'items_count' => 'integer',
            'total_quantity' => 'decimal:4',
            'total_valuation' => 'decimal:2',
            'gl_inventory_balance' => 'decimal:2',
            'gl_adjustment' => 'decimal:2',
            'version' => 'integer',
            'closed_at' => 'datetime',
            'reopened_at' => 'datetime',
        ];
    }

    public function isClosed(): bool
    {
        return $this->status === self::CLOSED;
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * @return HasMany<InventoryPeriodClosingLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(InventoryPeriodClosingLine::class, 'inventory_period_closing_id');
    }
}
