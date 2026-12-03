<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Models\WarehouseBin;

final class ComplianceStatusGuard
{
    public function assertLotUsable(StockLot $lot, ?WarehouseBin $destinationBin = null, string $operation = 'pick'): void
    {
        $effectiveStatus = $lot->effectiveComplianceStatus();

        if (! $lot->is_quarantined && ! in_array($effectiveStatus, LotComplianceStatus::restrictedValues(), true)) {
            return;
        }

        if ($operation === 'internal_transfer' && $this->isQuarantineDestination($destinationBin)) {
            return;
        }

        $key = $effectiveStatus === LotComplianceStatus::Expired->value
            ? 'inventory_errors.lot_expired'
            : 'inventory_errors.lot_restricted_status';

        $translated = __($key, [
            'lot' => $lot->lot_number,
            'status' => $effectiveStatus,
        ]);

        throw new StockRuleViolation(is_string($translated) ? $translated : "Lot {$lot->lot_number} is {$effectiveStatus} and cannot be used for {$operation}.");
    }

    public function assertSerialUsable(StockSerialNumber $serial, ?WarehouseBin $destinationBin = null, string $operation = 'pick'): void
    {
        $status = (string) ($serial->compliance_status ?: LotComplianceStatus::Released->value);

        $isRestricted = in_array($status, LotComplianceStatus::restrictedValues(), true)
            || $serial->status === 'scrapped';

        if ($isRestricted) {
            if ($operation === 'internal_transfer' && $this->isQuarantineDestination($destinationBin)) {
                return;
            }

            $translated = __('inventory_errors.serial_restricted_status', [
                'serial' => $serial->serial_number,
                'status' => $serial->status === 'scrapped' ? 'scrapped' : $status,
            ]);

            throw new StockRuleViolation(is_string($translated) ? $translated : "Serial {$serial->serial_number} is {$status} and cannot be used for {$operation}.");
        }

        if ($serial->lot_id !== null) {
            $lot = $serial->relationLoaded('lot') ? $serial->lot : StockLot::query()->find($serial->lot_id);
            if ($lot instanceof StockLot) {
                $this->assertLotUsable($lot, $destinationBin, $operation);
            }
        }
    }

    public function assertTrackingProvided(
        StockItem $item,
        ?string $lotId,
        ?string $serialId = null,
        ?string $serialNumber = null,
    ): void {
        $trackingType = (string) ($item->tracking_type ?? 'none');
        $requiresLot = (bool) ($item->lot_tracking ?? false) || $trackingType === 'lot';
        $requiresSerial = (bool) ($item->serial_tracking ?? false) || $trackingType === 'serial';

        if ($requiresLot && ($lotId === null || trim($lotId) === '')) {
            $translated = __('inventory_errors.lot_tracking_required', [
                'sku' => $item->sku ?? $item->name,
            ]);
            throw new StockRuleViolation(is_string($translated) ? $translated : "Lot number is required for tracked item {$item->sku}.");
        }

        if ($requiresSerial && ($serialId === null || trim($serialId) === '') && ($serialNumber === null || trim($serialNumber) === '')) {
            $translated = __('inventory_errors.serial_tracking_required', [
                'sku' => $item->sku ?? $item->name,
            ]);
            throw new StockRuleViolation(is_string($translated) ? $translated : "Serial number is required for serialized item {$item->sku}.");
        }
    }

    private function isQuarantineDestination(?WarehouseBin $destinationBin): bool
    {
        if ($destinationBin === null) {
            return false;
        }

        $destinationBin->loadMissing('rack.aisle.zone');
        $zone = $destinationBin->rack?->aisle?->zone;
        $zoneType = $zone !== null ? (string) $zone->zone_type : '';

        return in_array($zoneType, ['quarantine', 'scrap_expired'], true) || in_array((string) $destinationBin->bin_type, ['quarantine', 'scrap_expired'], true);
    }
}
