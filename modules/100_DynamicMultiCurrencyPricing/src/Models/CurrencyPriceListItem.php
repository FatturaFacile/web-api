<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Models;

use App\Models\Product;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Price of a product in a currency price list: the commercial price, the unrounded calculated price it comes from, and the manual override that
 * keeps it out of the automatic repricing.
 *
 * @property string $currency_price_list_id
 * @property string $product_id
 * @property string $unit_price
 * @property string|null $calculated_raw_price
 * @property bool $is_manual_override
 * @property string|null $min_margin_override_pct
 * @property string|null $last_synced_fx_rate
 * @property CarbonInterface|null $last_synced_at
 */
final class CurrencyPriceListItem extends BaseEnterpriseModel
{
    protected $table = 'currency_price_list_items';

    protected function casts(): array
    {
        return [
            'unit_price' => 'decimal:4',
            'calculated_raw_price' => 'decimal:4',
            'is_manual_override' => 'boolean',
            'min_margin_override_pct' => 'decimal:4',
            'last_synced_fx_rate' => 'decimal:6',
            'last_synced_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<CurrencyPriceList, $this> */
    public function priceList(): BelongsTo
    {
        return $this->belongsTo(CurrencyPriceList::class, 'currency_price_list_id');
    }

    /** @return BelongsTo<Product, $this> */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class);
    }
}
