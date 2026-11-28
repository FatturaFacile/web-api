<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\EyewearManufacturing\Domain\Enums\BomComponentType;

/**
 * Rule of the parametric bill of materials: a neutral component or a colorway / caliber mapping with sheet thickness and nesting yield.
 *
 * @property string $model_id
 * @property string|null $colorway_id
 * @property string|null $caliber_id
 * @property BomComponentType $component_type
 * @property string $component_code
 * @property string|null $description
 * @property string|null $product_id
 * @property string|null $thickness_mm
 * @property string $quantity_per_unit
 * @property string $yield_factor
 * @property string $unit
 * @property string|null $galvanic_finish
 * @property string|null $surface_treatment_ref
 * @property int|null $stock_on_hand
 */
final class BomRule extends BaseEnterpriseModel
{
    protected $table = 'eyewear_parametric_bom_rules';

    protected function casts(): array
    {
        return [
            'component_type' => BomComponentType::class,
            'thickness_mm' => 'decimal:2',
            'quantity_per_unit' => 'decimal:4',
            'yield_factor' => 'decimal:4',
            'stock_on_hand' => 'integer',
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
