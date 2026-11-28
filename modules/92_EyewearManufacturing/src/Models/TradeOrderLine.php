<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Line of a trade fair order, split between ready stock and the next lot.
 *
 * @property string $order_id
 * @property string|null $variant_id
 * @property string|null $pop_rule_id
 * @property string|null $description
 * @property int $quantity
 * @property int $ready_quantity
 * @property int $production_quantity
 * @property Carbon|null $eta
 * @property string $unit_price
 * @property bool $is_free
 */
final class TradeOrderLine extends BaseEnterpriseModel
{
    protected $table = 'eyewear_trade_order_lines';

    protected function casts(): array
    {
        return [
            'quantity' => 'integer',
            'ready_quantity' => 'integer',
            'production_quantity' => 'integer',
            'eta' => 'date:Y-m-d',
            'unit_price' => 'decimal:2',
            'is_free' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<TradeOrder, $this>
     */
    public function order(): BelongsTo
    {
        return $this->belongsTo(TradeOrder::class, 'order_id');
    }

    /**
     * @return BelongsTo<Variant, $this>
     */
    public function variant(): BelongsTo
    {
        return $this->belongsTo(Variant::class, 'variant_id');
    }
}
