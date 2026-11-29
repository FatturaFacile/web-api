<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A load unit on a shipment, with the weights it was charged at.
 *
 * @property string $id
 * @property string $shipment_id
 * @property string $load_unit_id
 * @property string $weight_kg
 * @property string $volumetric_weight_kg
 */
final class WmsShipmentLoadUnit extends BaseEnterpriseModel
{
    protected $table = 'wms_shipment_load_units';

    protected function casts(): array
    {
        return ['weight_kg' => 'decimal:3', 'volumetric_weight_kg' => 'decimal:3'];
    }

    /**
     * @return BelongsTo<WmsLoadUnit, $this>
     */
    public function loadUnit(): BelongsTo
    {
        return $this->belongsTo(WmsLoadUnit::class, 'load_unit_id');
    }
}
