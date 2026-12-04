<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A carton (box, envelope, tote) of the packing workbench catalogue: inner dimensions, tare and the weight it carries at most.
 * The cartonization proposes parcels from these types; a type in this master wins over the configured default of the same code.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $code
 * @property string $name
 * @property string $length_cm
 * @property string $width_cm
 * @property string $height_cm
 * @property string $tare_weight_kg
 * @property string|null $max_weight_kg
 * @property string|null $unit_cost
 * @property bool $is_active
 */
final class WmsCartonType extends BaseEnterpriseModel
{
    protected $table = 'wms_carton_types';

    protected function casts(): array
    {
        return [
            'length_cm' => 'decimal:2',
            'width_cm' => 'decimal:2',
            'height_cm' => 'decimal:2',
            'tare_weight_kg' => 'decimal:3',
            'max_weight_kg' => 'decimal:3',
            'unit_cost' => 'decimal:4',
            'is_active' => 'boolean',
        ];
    }
}
