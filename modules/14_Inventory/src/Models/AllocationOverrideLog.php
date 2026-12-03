<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use LogicException;

/**
 * Immutable audit record of one manual override of the FEFO sequence or of a customer's minimum residual shelf life.
 * Rows are only ever inserted: updating or deleting one throws.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $sales_order_id
 * @property string|null $sales_order_line_id
 * @property string|null $pick_list_id
 * @property string|null $pick_line_id
 * @property string|null $stock_item_id
 * @property string|null $product_id
 * @property string|null $selected_lot_id
 * @property string|null $recommended_fefo_lot_id
 * @property string $violation_type
 * @property string $enforcement_mode
 * @property string $override_reason_code
 * @property string $justification_notes
 * @property int|null $calculated_residual_days
 * @property string|null $calculated_residual_percent
 * @property int|null $required_residual_days
 * @property string|null $required_residual_percent
 * @property string|null $requested_by_user_id
 * @property string $authorized_by_user_id
 * @property Carbon $authorized_at
 * @property string|null $ip_address
 */
final class AllocationOverrideLog extends BaseEnterpriseModel
{
    protected $table = 'allocation_override_logs';

    protected function casts(): array
    {
        return [
            'calculated_residual_days' => 'integer',
            'calculated_residual_percent' => 'decimal:2',
            'required_residual_days' => 'integer',
            'required_residual_percent' => 'decimal:2',
            'authorized_at' => 'datetime',
        ];
    }

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw new LogicException('Allocation override logs are immutable.');
        });

        self::deleting(static function (): never {
            throw new LogicException('Allocation override logs are immutable.');
        });
    }

    /**
     * @return BelongsTo<StockItem, $this>
     */
    public function item(): BelongsTo
    {
        return $this->belongsTo(StockItem::class, 'stock_item_id');
    }

    /**
     * @return BelongsTo<StockLot, $this>
     */
    public function selectedLot(): BelongsTo
    {
        return $this->belongsTo(StockLot::class, 'selected_lot_id');
    }

    /**
     * @return BelongsTo<StockLot, $this>
     */
    public function recommendedLot(): BelongsTo
    {
        return $this->belongsTo(StockLot::class, 'recommended_fefo_lot_id');
    }

    /**
     * @return BelongsTo<StockPickList, $this>
     */
    public function pickList(): BelongsTo
    {
        return $this->belongsTo(StockPickList::class, 'pick_list_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function requestedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'requested_by_user_id');
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function authorizedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'authorized_by_user_id');
    }
}
