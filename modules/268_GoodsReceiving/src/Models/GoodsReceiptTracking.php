<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Technical warehouse characteristics of a received quantity: lot, serial number, dates and storage location.
 *
 * @property string $id
 * @property string $goods_receipt_line_id
 * @property string|null $lot_number
 * @property string|null $serial_number
 * @property Carbon|null $expiration_date
 * @property Carbon|null $manufacturing_date
 * @property string $quantity
 * @property string|null $storage_location_id
 */
final class GoodsReceiptTracking extends BaseEnterpriseModel
{
    protected $table = 'goods_receiving_tracking';

    protected function casts(): array
    {
        return [
            'expiration_date' => 'date',
            'manufacturing_date' => 'date',
            'quantity' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<GoodsReceiptLine, $this>
     */
    public function line(): BelongsTo
    {
        return $this->belongsTo(GoodsReceiptLine::class, 'goods_receipt_line_id');
    }
}
