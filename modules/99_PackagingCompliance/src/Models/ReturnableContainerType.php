<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use App\Models\Product;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Master of a returnable container (EPAL pallet, keg, crate, cable drum, custom) with its deposit value and the contractual return window.
 *
 * @property string $code
 * @property string $container_type
 * @property string $name
 * @property string|null $product_id
 * @property string $deposit_unit_value
 * @property string $currency
 * @property int $max_return_days
 * @property bool $is_active
 */
final class ReturnableContainerType extends BaseEnterpriseModel
{
    protected $table = 'returnable_container_types';

    protected function casts(): array
    {
        return [
            'deposit_unit_value' => 'decimal:4',
            'max_return_days' => 'integer',
            'is_active' => 'boolean',
        ];
    }

    /** @return BelongsTo<Product, $this> */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }
}
