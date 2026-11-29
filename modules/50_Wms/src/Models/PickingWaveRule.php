<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Inventory\Models\Warehouse;

/**
 * A saved preset that selects and groups the open sales orders of a warehouse into picking waves: carriers, cut-off,
 * delivery priority, destination, single-line orders, wave size caps and the default picking strategy.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $name
 * @property string $code
 * @property bool $is_active
 * @property int $priority
 * @property list<string>|null $carrier_ids
 * @property string|null $cutoff_time
 * @property string $delivery_priority
 * @property string|null $shipping_zone
 * @property list<string>|null $country_codes
 * @property list<string>|null $postal_code_prefixes
 * @property bool $single_line_only
 * @property int|null $max_orders_per_wave
 * @property int|null $max_lines_per_wave
 * @property string|null $max_total_weight_kg
 * @property string $default_picking_strategy
 * @property bool $auto_release
 * @property string|null $notes
 */
final class PickingWaveRule extends BaseEnterpriseModel
{
    protected $table = 'picking_wave_rules';

    protected function casts(): array
    {
        return [
            'is_active' => 'boolean',
            'priority' => 'integer',
            'carrier_ids' => 'array',
            'country_codes' => 'array',
            'postal_code_prefixes' => 'array',
            'single_line_only' => 'boolean',
            'max_orders_per_wave' => 'integer',
            'max_lines_per_wave' => 'integer',
            'max_total_weight_kg' => 'decimal:3',
            'auto_release' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }
}
