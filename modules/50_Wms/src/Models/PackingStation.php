<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;

/**
 * A packing workbench of a warehouse: how its scale reports weights and which printers print labels and documents.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string $code
 * @property string $name
 * @property string $scale_mode
 * @property string|null $scale_endpoint
 * @property string|null $last_scale_weight_kg
 * @property Carbon|null $last_scale_at
 * @property string|null $label_printer_name
 * @property string|null $doc_printer_name
 * @property bool $is_active
 */
final class PackingStation extends BaseEnterpriseModel
{
    protected $table = 'packing_stations';

    protected function casts(): array
    {
        return [
            'last_scale_weight_kg' => 'decimal:3',
            'last_scale_at' => 'datetime',
            'is_active' => 'boolean',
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
