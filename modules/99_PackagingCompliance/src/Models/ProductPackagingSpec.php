<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use App\Models\Product;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One packaging level (primary, secondary, tertiary) of the environmental profile of a product.
 *
 * @property string $product_id
 * @property string $level
 * @property string $material
 * @property int $units_per_package
 * @property string $packaging_unit_weight_kg
 * @property string|null $returnable_container_type_id
 * @property string|null $swico_sens_tariff_code_ch
 * @property string|null $inobat_battery_category_ch
 * @property string|null $vetroswiss_prs_code_ch
 * @property string|null $battery_weight_kg
 * @property int|null $units_subject_to_vrg
 * @property bool $conai_paid_upstream
 */
final class ProductPackagingSpec extends BaseEnterpriseModel
{
    protected $table = 'product_packaging_specs';

    protected function casts(): array
    {
        return [
            'units_per_package' => 'integer',
            'packaging_unit_weight_kg' => 'decimal:6',
            'battery_weight_kg' => 'decimal:6',
            'units_subject_to_vrg' => 'integer',
            'conai_paid_upstream' => 'boolean',
        ];
    }

    /** @return BelongsTo<Product, $this> */
    public function product(): BelongsTo
    {
        return $this->belongsTo(Product::class, 'product_id');
    }

    /** @return BelongsTo<ReturnableContainerType, $this> */
    public function containerType(): BelongsTo
    {
        return $this->belongsTo(ReturnableContainerType::class, 'returnable_container_type_id');
    }
}
