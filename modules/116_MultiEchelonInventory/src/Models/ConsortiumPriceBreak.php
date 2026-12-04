<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A quantity break of the consortium agreement: from min_quantity the unit price is unit_price (for one item SKU or, with a null SKU, for every item).
 *
 * @property string $consortium_id
 * @property string|null $item_sku
 * @property float $min_quantity
 * @property float $unit_price
 */
final class ConsortiumPriceBreak extends BaseEnterpriseModel
{
    protected $table = 'purchasing_consortium_price_breaks';

    protected function casts(): array
    {
        return ['min_quantity' => 'float', 'unit_price' => 'float'];
    }
}
