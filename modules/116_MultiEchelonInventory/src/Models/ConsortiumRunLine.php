<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * The consolidated quantity of one item (SKU) of a run, with the base and the applied (price break) unit price.
 *
 * @property string $run_id
 * @property string $item_sku
 * @property string|null $item_name
 * @property float $total_quantity
 * @property float $base_unit_price
 * @property float $unit_price
 * @property float|null $price_break_min_quantity
 * @property float $base_amount
 * @property float $total_amount
 */
final class ConsortiumRunLine extends BaseEnterpriseModel
{
    protected $table = 'purchasing_consortium_run_lines';

    protected function casts(): array
    {
        return [
            'total_quantity' => 'float',
            'base_unit_price' => 'float',
            'unit_price' => 'float',
            'price_break_min_quantity' => 'float',
            'base_amount' => 'float',
            'total_amount' => 'float',
        ];
    }

    /**
     * @return HasMany<ConsortiumAllocation, $this>
     */
    public function allocations(): HasMany
    {
        return $this->hasMany(ConsortiumAllocation::class, 'run_line_id');
    }
}
