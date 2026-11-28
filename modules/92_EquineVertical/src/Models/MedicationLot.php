<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\EquineVertical\Domain\Enums\LotLocation;

/**
 * Medication lot kept in the clinic or on the ambulatory van; the administered dose is deducted in exact milliliters.
 *
 * @property LotLocation $location_type
 * @property string|null $location_label
 * @property string $product_name
 * @property string $substance_code
 * @property string $lot_code
 * @property Carbon|null $expires_on
 * @property string $ml_total
 * @property string $ml_remaining
 * @property string $unit_cost_per_ml
 * @property string|null $stock_lot_id
 */
final class MedicationLot extends BaseEnterpriseModel
{
    protected $table = 'equine_medication_lots';

    protected function casts(): array
    {
        return [
            'location_type' => LotLocation::class,
            'expires_on' => 'date:Y-m-d',
            'ml_total' => 'decimal:3',
            'ml_remaining' => 'decimal:3',
            'unit_cost_per_ml' => 'decimal:4',
        ];
    }
}
