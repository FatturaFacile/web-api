<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\LensType;

/**
 * One sellable SKU of the matrix Model x Colorway x Caliber x Lens, with its barcodes, laser strings and stock.
 *
 * @property string $model_id
 * @property string $colorway_id
 * @property string $caliber_id
 * @property LensType $lens_type
 * @property string $sku
 * @property string|null $ean13
 * @property string|null $udi_di
 * @property string|null $udi_payload
 * @property string|null $hangtag_barcode
 * @property string|null $laser_left
 * @property string|null $laser_right
 * @property string|null $front_image_url
 * @property string|null $three_quarter_image_url
 * @property int $stock_on_hand
 * @property int $outlet_stock
 * @property Carbon|null $next_lot_eta
 * @property string $unit_price
 * @property bool $is_active
 */
final class Variant extends BaseEnterpriseModel
{
    protected $table = 'eyewear_colorway_variants';

    protected function casts(): array
    {
        return [
            'lens_type' => LensType::class,
            'stock_on_hand' => 'integer',
            'outlet_stock' => 'integer',
            'next_lot_eta' => 'date:Y-m-d',
            'unit_price' => 'decimal:2',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<CollectionModel, $this>
     */
    public function model(): BelongsTo
    {
        return $this->belongsTo(CollectionModel::class, 'model_id');
    }

    /**
     * @return BelongsTo<Colorway, $this>
     */
    public function colorway(): BelongsTo
    {
        return $this->belongsTo(Colorway::class, 'colorway_id');
    }

    /**
     * @return BelongsTo<Caliber, $this>
     */
    public function caliber(): BelongsTo
    {
        return $this->belongsTo(Caliber::class, 'caliber_id');
    }
}
