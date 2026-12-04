<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use App\Models\Product;
use Carbon\CarbonImmutable;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\StockAllocationPlanner;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Scanning\Gs1\AicCode;
use Modules\Wms\Scanning\Gs1\DecodedScan;

/**
 * Finds the records a decoded scan points at, in one pass: the item (by GTIN in any of its stored forms, SKU, internal or
 * product barcode), its lot (or whether the lot can be created on receipt), serial number, bin, load unit (SSCC / LPN), the
 * expiry status and the stock behind it. Everything is read inside the active company.
 */
final class ScanResolver
{
    /**
     * @return array<string, mixed>
     */
    public function resolve(DecodedScan $scan, ?string $warehouseId = null): array
    {
        $matchedBy = [];
        $item = $this->findItem($scan, $matchedBy);
        $bin = $this->findBin($scan, $matchedBy);
        $loadUnit = $this->findLoadUnit($scan, $matchedBy);
        $lot = $this->findLot($scan, $item, $matchedBy);
        $serial = $this->findSerial($scan, $item, $matchedBy);

        // A lot or serial number scanned alone reveals its item.
        $item ??= $lot->item ?? $serial->item ?? null;

        $expiry = $this->expiry($scan->expiry() ?? $lot?->expiration_date?->toDateString());
        $lotNumber = $scan->attribute('lot');
        $entity = match (true) {
            $loadUnit !== null => 'load_unit',
            $bin !== null && $item === null => 'bin',
            $serial !== null => 'serial',
            $item !== null && $lot !== null => 'lot',
            $item !== null => 'item',
            $lot !== null => 'lot',
            default => 'unknown',
        };

        return [
            'resolved' => $entity !== 'unknown',
            'entity_type' => $entity,
            'matched_by' => array_values(array_unique($matchedBy)),
            'item' => $item !== null ? $this->itemPayload($item) : null,
            'lot' => $this->lotPayload($lot, $lotNumber, $item),
            'serial' => $serial !== null ? $this->serialPayload($serial) : null,
            'bin' => $bin !== null ? $this->binPayload($bin) : null,
            'load_unit' => $loadUnit !== null ? $this->loadUnitPayload($loadUnit) : null,
            'expiry' => $expiry,
            'scanned_quantity' => $scan->count(),
            'weights' => array_filter([
                'net_weight_kg' => $scan->attribute('net_weight_kg'),
                'gross_weight_kg' => $scan->attribute('gross_weight_kg'),
            ], static fn (?string $value): bool => $value !== null),
            'stock' => $item !== null ? $this->stock($item, $lot, $warehouseId) : null,
        ];
    }

    /**
     * The expiry of a date: valid, near expiry (within the configured days) or expired.
     *
     * @return array{date: ?string, status: string, days_left: ?int}
     */
    public function expiry(?string $date): array
    {
        if ($date === null) {
            return ['date' => null, 'status' => 'none', 'days_left' => null];
        }

        $today = CarbonImmutable::today();
        $daysLeft = (int) $today->diffInDays(CarbonImmutable::parse($date)->startOfDay(), false);
        $status = match (true) {
            $daysLeft < 0 => 'expired',
            $daysLeft <= (int) config('wms_scanning.near_expiry_days', 30) => 'near_expiry',
            default => 'valid',
        };

        return ['date' => $date, 'status' => $status, 'days_left' => $daysLeft];
    }

    /**
     * A GTIN in its usual stored forms: as scanned, GTIN-14 without its leading zero, EAN-13, UPC-A and EAN-8.
     *
     * @return list<string>
     */
    public static function gtinVariants(string $gtin): array
    {
        $trimmed = ltrim($gtin, '0');

        return array_values(array_unique(array_filter([
            $gtin,
            strlen($gtin) === 14 ? substr($gtin, 1) : null,
            $trimmed === '' ? null : str_pad($trimmed, 13, '0', STR_PAD_LEFT),
            $trimmed === '' ? null : str_pad($trimmed, 12, '0', STR_PAD_LEFT),
            $trimmed === '' ? null : str_pad($trimmed, 8, '0', STR_PAD_LEFT),
        ], static fn (?string $value): bool => $value !== null && $value !== '')));
    }

    /**
     * @param  list<string>  $matchedBy
     */
    private function findItem(DecodedScan $scan, array &$matchedBy): ?StockItem
    {
        $gtin = $scan->attribute('gtin') ?? $scan->attribute('content_gtin');
        $aic = $scan->attribute('aic');

        if ($gtin !== null || $aic !== null) {
            // An Italian pharmaceutical code is stored as its nine digits, with the Code 39 "A", or as one of its GTINs.
            $aicCodes = $aic !== null ? AicCode::variants($aic) : [];
            $codes = array_values(array_unique([...($gtin !== null ? self::gtinVariants($gtin) : []), ...$aicCodes]));
            $productIds = Product::query()->whereIn('barcode', $codes)->pluck('id');
            $item = StockItem::query()
                ->where(static function ($query) use ($codes, $productIds, $aicCodes): void {
                    $query->whereIn('barcode_ean13', $codes)->orWhereIn('barcode_custom', $codes)->orWhereIn('product_id', $productIds);

                    if ($aicCodes !== []) {
                        $query->orWhereIn('sku', $aicCodes);
                    }
                })
                ->orderBy('sku')
                ->first();

            if ($item !== null) {
                $matchedBy[] = $aic !== null ? 'aic' : 'gtin';

                return $item;
            }
        }

        $sku = $scan->attribute('internal_sku') ?? $scan->attribute('sku');

        if ($sku !== null) {
            $item = StockItem::query()->where(static fn ($query) => $query->where('sku', $sku)->orWhere('barcode_custom', $sku))->first();

            if ($item !== null) {
                $matchedBy[] = 'sku';

                return $item;
            }
        }

        if ($scan->kind === 'code' && $scan->normalized !== '') {
            $item = StockItem::query()->where(static fn ($query) => $query->where('sku', $scan->normalized)->orWhere('barcode_custom', $scan->normalized)->orWhere('barcode_ean13', $scan->normalized))->first();

            if ($item !== null) {
                $matchedBy[] = 'sku';

                return $item;
            }
        }

        return null;
    }

    /**
     * @param  list<string>  $matchedBy
     */
    private function findBin(DecodedScan $scan, array &$matchedBy): ?WarehouseBin
    {
        $codes = array_values(array_filter([$scan->attribute('location'), $scan->kind === 'code' ? $scan->normalized : null]));

        if ($codes === []) {
            return null;
        }

        $bin = WarehouseBin::query()
            ->with('rack.aisle.zone')
            ->where(static fn ($query) => $query->whereIn('barcode', $codes)->orWhereIn('code', $codes))
            ->first();

        if ($bin !== null) {
            $matchedBy[] = 'bin';
        }

        return $bin;
    }

    /**
     * @param  list<string>  $matchedBy
     */
    private function findLoadUnit(DecodedScan $scan, array &$matchedBy): ?WmsLoadUnit
    {
        $sscc = $scan->attribute('sscc');
        $lpn = $scan->kind === 'code' ? $scan->normalized : null;

        if ($sscc === null && $lpn === null) {
            return null;
        }

        $unit = WmsLoadUnit::query()
            ->where(static function ($query) use ($sscc, $lpn): void {
                if ($sscc !== null) {
                    $query->orWhere('sscc', $sscc);
                }

                if ($lpn !== null) {
                    $query->orWhere('lpn', $lpn);
                }
            })
            ->first();

        if ($unit !== null) {
            $matchedBy[] = $sscc !== null ? 'sscc' : 'lpn';
        }

        return $unit;
    }

    /**
     * @param  list<string>  $matchedBy
     */
    private function findLot(DecodedScan $scan, ?StockItem $item, array &$matchedBy): ?StockLot
    {
        $number = $scan->attribute('lot');

        if ($number === null && $scan->kind === 'code' && $item === null && $scan->normalized !== '') {
            $number = $scan->normalized;
        }

        if ($number === null) {
            return null;
        }

        $lot = StockLot::query()
            ->with('item')
            ->when($item !== null, static fn ($query) => $query->where('stock_item_id', $item?->id))
            ->where(static fn ($query) => $query->where('lot_number', $number)->orWhere('supplier_lot_number', $number))
            ->first();

        if ($lot !== null) {
            $matchedBy[] = 'lot';
        }

        return $lot;
    }

    /**
     * @param  list<string>  $matchedBy
     */
    private function findSerial(DecodedScan $scan, ?StockItem $item, array &$matchedBy): ?StockSerialNumber
    {
        $number = $scan->attribute('serial');

        if ($number === null && $scan->kind === 'code' && $item === null && $scan->normalized !== '') {
            $number = $scan->normalized;
        }

        if ($number === null) {
            return null;
        }

        $serial = StockSerialNumber::query()
            ->with('item')
            ->where('serial_number', $number)
            ->when($item !== null, static fn ($query) => $query->where('stock_item_id', $item?->id))
            ->first();

        if ($serial !== null) {
            $matchedBy[] = 'serial';
        }

        return $serial;
    }

    /**
     * @return array<string, mixed>
     */
    private function itemPayload(StockItem $item): array
    {
        return [
            'id' => (string) $item->id,
            'sku' => $item->sku,
            'name' => $item->name,
            'uom' => $item->uom,
            'tracking_type' => $item->tracking_type,
            'gtin' => $item->barcode_ean13,
            'product_id' => $item->product_id,
        ];
    }

    /**
     * An existing lot, or the lot number the code carries when no such lot exists yet (it can be created on receipt of a
     * lot-tracked item).
     *
     * @return array<string, mixed>|null
     */
    private function lotPayload(?StockLot $lot, ?string $scannedNumber, ?StockItem $item): ?array
    {
        if ($lot !== null) {
            return [
                'id' => (string) $lot->id,
                'lot_number' => $lot->lot_number,
                'exists' => true,
                'expiration_date' => $lot->expiration_date?->toDateString(),
                'is_quarantined' => (bool) $lot->is_quarantined,
                'auto_create_eligible' => false,
            ];
        }

        if ($scannedNumber === null) {
            return null;
        }

        return [
            'id' => null,
            'lot_number' => $scannedNumber,
            'exists' => false,
            'expiration_date' => null,
            'is_quarantined' => false,
            'auto_create_eligible' => $item !== null && in_array($item->tracking_type, ['lot', 'serial'], true),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function serialPayload(StockSerialNumber $serial): array
    {
        return [
            'id' => (string) $serial->id,
            'serial_number' => $serial->serial_number,
            'status' => $serial->status,
            'warehouse_bin_id' => $serial->current_warehouse_bin_id,
            'lot_id' => $serial->lot_id,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function binPayload(WarehouseBin $bin): array
    {
        return [
            'id' => (string) $bin->id,
            'code' => $bin->code,
            'barcode' => $bin->barcode,
            'bin_type' => $bin->bin_type,
            'warehouse_id' => $bin->rack?->aisle?->zone?->warehouse_id,
            'zone_id' => $bin->rack?->aisle?->zone?->id,
            'zone_type' => $bin->rack?->aisle?->zone?->zone_type,
            'is_locked' => (bool) $bin->is_locked,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function loadUnitPayload(WmsLoadUnit $unit): array
    {
        return [
            'id' => (string) $unit->id,
            'lpn' => $unit->lpn,
            'sscc' => $unit->sscc,
            'status' => $unit->status,
            'container_type' => $unit->container_type,
            'warehouse_id' => $unit->warehouse_id,
            'bin_id' => $unit->bin_id,
        ];
    }

    /**
     * Stock of the item (narrowed to the lot when one was scanned) in the warehouse, with the bins that hold it.
     *
     * @return array{on_hand: string, reserved: string, available: string, bins: list<array{bin_id: string, barcode: ?string, lot_id: ?string, on_hand: string, available: string}>}
     */
    private function stock(StockItem $item, ?StockLot $lot, ?string $warehouseId): array
    {
        $quants = StockQuant::query()
            ->with('bin.rack.aisle.zone')
            ->where('stock_item_id', $item->id)
            ->when($lot !== null, static fn ($query) => $query->where('lot_id', $lot?->id))
            ->when($warehouseId !== null, static fn ($query) => $query->whereHas('bin.rack.aisle.zone', static fn ($zone) => $zone->where('warehouse_id', $warehouseId)))
            ->where('quantity_on_hand', '>', 0)
            ->orderByDesc('quantity_on_hand')
            ->get();

        $onHand = '0';
        $reserved = '0';
        $bins = [];

        foreach ($quants as $quant) {
            $onHand = Quantity::add($onHand, (string) $quant->quantity_on_hand);
            $reserved = Quantity::add($reserved, (string) $quant->quantity_reserved);
            $bins[] = [
                'bin_id' => (string) $quant->warehouse_bin_id,
                'barcode' => $quant->bin?->barcode,
                'lot_id' => $quant->lot_id !== null ? (string) $quant->lot_id : null,
                'on_hand' => Quantity::of((string) $quant->quantity_on_hand),
                'available' => Quantity::of(StockAllocationPlanner::available($quant)),
            ];
        }

        return [
            'on_hand' => Quantity::of($onHand),
            'reserved' => Quantity::of($reserved),
            'available' => Quantity::of(Quantity::sub($onHand, $reserved)),
            'bins' => array_slice($bins, 0, 10),
        ];
    }
}
