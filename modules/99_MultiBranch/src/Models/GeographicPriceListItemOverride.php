<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A specific price of a product in a geographic price list, from a minimum quantity.
 *
 * @property string $geo_price_list_id
 * @property string $product_id
 * @property float $override_unit_price
 * @property float $min_quantity
 */
final class GeographicPriceListItemOverride extends BaseEnterpriseModel
{
    protected $table = 'geographic_price_list_item_overrides';

    protected function casts(): array
    {
        return [
            'override_unit_price' => 'float',
            'min_quantity' => 'float',
        ];
    }

    /**
     * @return BelongsTo<GeographicRegionalPriceList, $this>
     */
    public function priceList(): BelongsTo
    {
        return $this->belongsTo(GeographicRegionalPriceList::class, 'geo_price_list_id');
    }
}
