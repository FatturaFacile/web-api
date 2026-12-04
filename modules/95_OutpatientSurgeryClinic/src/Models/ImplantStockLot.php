<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Stock lot of an implantable device (own or consignment), identified by the UDI.
 *
 * @property string $gtin
 * @property string $lot_number
 * @property string|null $serial_number
 * @property CarbonInterface|null $expiry_date
 * @property string $device_name
 * @property string $manufacturer
 * @property string|null $supplier
 * @property bool $is_consignment
 * @property int $quantity_on_hand
 * @property string $unit_cost
 */
final class ImplantStockLot extends BaseEnterpriseModel
{
    protected $table = 'implant_stock_lots';

    protected function casts(): array
    {
        return [
            'expiry_date' => 'date',
            'is_consignment' => 'boolean',
            'quantity_on_hand' => 'integer',
            'unit_cost' => 'decimal:2',
        ];
    }
}
