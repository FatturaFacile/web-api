<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A line of an NSO order: the quantities and prices of the buyer, the codes that identify the product (AIC, Repertorio dei dispositivi medici, CPV, GTIN, codes
 * of the supplier and of the buyer), its own CIG / CUP and the internal product it is matched to.
 *
 * @property string $nso_order_id
 * @property string $line_id
 * @property int $position
 * @property string|null $description
 * @property string|null $item_name
 * @property string $quantity
 * @property string|null $unit_code
 * @property string $unit_price
 * @property string $line_total
 * @property string $vat_rate
 * @property string|null $aic_code
 * @property string|null $dm_code
 * @property string|null $cpv_code
 * @property string|null $gtin
 * @property string|null $supplier_item_code
 * @property string|null $buyer_item_code
 * @property string|null $cig
 * @property string|null $cup
 * @property string|null $product_id
 * @property string $match_status
 * @property string|null $matched_by
 * @property string|null $sales_order_item_id
 */
final class NsoOrderLine extends BaseEnterpriseModel
{
    protected $table = 'nso_order_lines';

    protected function casts(): array
    {
        return [
            'quantity' => 'decimal:4',
            'unit_price' => 'decimal:4',
            'line_total' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'position' => 'integer',
        ];
    }

    /** @return BelongsTo<NsoOrder, $this> */
    public function order(): BelongsTo
    {
        return $this->belongsTo(NsoOrder::class, 'nso_order_id');
    }
}
