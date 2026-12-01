<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Illuminate\Support\Str;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;

/**
 * Finds the virtual bin of a warehouse that holds stock which must not be picked: a `quarantine` zone for suspect or
 * manually blocked goods, a `scrap_expired` zone for expired goods awaiting disposal. A missing zone is created with one
 * aisle, rack and bin, so a warehouse never needs to be configured before the nightly sweep can run.
 */
final class QuarantineLocationResolver
{
    public const string QUARANTINE = 'quarantine';

    public const string SCRAP_EXPIRED = 'scrap_expired';

    public function __construct(private readonly WarehouseLocationService $locations) {}

    public function binFor(Warehouse $warehouse, string $zoneType): WarehouseBin
    {
        $preference = $zoneType === self::SCRAP_EXPIRED ? [self::SCRAP_EXPIRED, self::QUARANTINE] : [self::QUARANTINE, self::SCRAP_EXPIRED];

        foreach ($preference as $type) {
            $bin = WarehouseBin::query()
                ->select('warehouse_bins.*')
                ->join('warehouse_racks as r', 'r.id', '=', 'warehouse_bins.warehouse_rack_id')
                ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
                ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
                ->where('z.warehouse_id', $warehouse->id)
                ->where('z.zone_type', $type)
                ->orderBy('warehouse_bins.created_at')
                ->orderBy('warehouse_bins.id')
                ->first();

            if ($bin !== null) {
                return $bin;
            }
        }

        $code = $zoneType === self::SCRAP_EXPIRED ? 'SCRAP' : 'QRN';

        return $this->locations->addBin($warehouse, [
            'zone_code' => $code,
            'zone_name' => $zoneType === self::SCRAP_EXPIRED ? 'Scrap / expired goods' : 'Quarantine',
            'zone_type' => $zoneType,
            'aisle_code' => 'V1',
            'rack_code' => 'V1',
            'bin_code' => $code.'-VIRTUAL',
            'barcode' => $code.'-'.Str::upper(Str::random(10)),
        ]);
    }
}
