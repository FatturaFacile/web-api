<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Models;

use App\Models\Product;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Line of a POS order. `lot_or_serial_id` points at the stock lot or the serial number picked at the till (Mod 053).
 *
 * @property string $pos_order_id
 * @property string|null $product_id
 * @property string|null $variant_id
 * @property string|null $lot_or_serial_id
 * @property string $description
 * @property string|null $barcode_scanned
 * @property string $quantity
 * @property string $unit_price_net
 * @property string $discount_percent
 * @property string|null $vat_rate_id
 * @property string $vat_rate
 * @property string $net_amount
 * @property string $vat_amount
 * @property string $line_total_gross
 * @property int $position
 */
final class PosOrderLine extends BaseEnterpriseModel
{
    protected $table = 'pos_order_lines';

    protected function casts(): array
    {
        return [
            'quantity' => 'decimal:4',
            'unit_price_net' => 'decimal:4',
            'discount_percent' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'net_amount' => 'decimal:2',
            'vat_amount' => 'decimal:2',
            'line_total_gross' => 'decimal:2',
            'position' => 'integer',
        ];
    }

    /** @return BelongsTo<PosOrder, $this> */
    public function order(): BelongsTo
    {
        return $this->belongsTo(PosOrder::class, 'pos_order_id');
    }

    /** @return BelongsTo<Product, $this> */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
