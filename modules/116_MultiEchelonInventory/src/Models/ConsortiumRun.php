<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * A consolidated demand run of a consortium: the net purchase requirements of the members summed per item, priced at the supplier price break and
 * allocated to the members.
 *
 * @property string $consortium_id
 * @property Carbon $run_date
 * @property string $status
 * @property string $allocation_method
 * @property string $currency
 * @property int $items_count
 * @property int $members_count
 * @property float $total_quantity
 * @property float $base_amount
 * @property float $total_amount
 * @property float $savings_amount
 * @property string|null $purchase_requisition_id
 * @property string|null $purchase_requisition_number
 * @property string|null $approved_by
 * @property Carbon|null $approved_at
 * @property Carbon|null $ordered_at
 */
final class ConsortiumRun extends BaseEnterpriseModel
{
    protected $table = 'purchasing_consortium_runs';

    protected function casts(): array
    {
        return [
            'run_date' => 'date',
            'items_count' => 'integer',
            'members_count' => 'integer',
            'total_quantity' => 'float',
            'base_amount' => 'float',
            'total_amount' => 'float',
            'savings_amount' => 'float',
            'approved_at' => 'datetime',
            'ordered_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PurchasingConsortium, $this>
     */
    public function consortium(): BelongsTo
    {
        return $this->belongsTo(PurchasingConsortium::class, 'consortium_id');
    }

    /**
     * @return HasMany<ConsortiumRunLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(ConsortiumRunLine::class, 'run_id');
    }

    /**
     * @return HasMany<ConsortiumAllocation, $this>
     */
    public function allocations(): HasMany
    {
        return $this->hasMany(ConsortiumAllocation::class, 'run_id');
    }
}
