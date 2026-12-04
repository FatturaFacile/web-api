<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\Contracts\StockReservationServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockReservation;
use Modules\Inventory\Models\StockReservationAllocation;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Support\Decimal;

/**
 * Moves the stock of lots past their governing date out of the pickable stock: every unpicked hold on the lot is
 * released (reservations and pending pick stops), the remaining quantity goes to the warehouse's scrap / quarantine bin
 * with an `expired_auto_quarantine` movement, and the lot is marked expired and quarantined. Running it again finds
 * nothing left to do.
 */
final class ExpiredLotQuarantineService
{
    public const string MOVEMENT_TYPE = 'expired_auto_quarantine';

    /** Zones whose stock is already segregated from picking. */
    private const array SEGREGATED_ZONES = ['quarantine', 'scrap_expired', 'transit'];

    public function __construct(
        private readonly ShelfLifeCalculatorService $calculator,
        private readonly QuarantineLocationResolver $locations,
        private readonly DoubleEntryMovementServiceInterface $movements,
        private readonly StockReservationServiceInterface $reservations,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Sweeps one tenant, or every active tenant when none is given.
     *
     * @return array{lots: int, quantity_moved: string, reservations_released: int, pick_lines_released: int}
     */
    public function sweep(?string $tenantId = null, ?CarbonImmutable $asOf = null): array
    {
        $summary = ['lots' => 0, 'quantity_moved' => '0', 'reservations_released' => 0, 'pick_lines_released' => 0];

        $tenants = Tenant::query()
            ->when($tenantId !== null, static fn ($query) => $query->whereKey($tenantId))
            ->where('status', 'active')
            ->get();

        foreach ($tenants as $tenant) {
            $result = $this->tenantContext->runWithTenant($tenant, fn (): array => $this->sweepCurrentTenant($asOf ?? CarbonImmutable::today()));

            $summary['lots'] += $result['lots'];
            $summary['quantity_moved'] = Decimal::add($summary['quantity_moved'], $result['quantity_moved']);
            $summary['reservations_released'] += $result['reservations_released'];
            $summary['pick_lines_released'] += $result['pick_lines_released'];
        }

        $summary['quantity_moved'] = bcadd($summary['quantity_moved'], '0', 4);

        return $summary;
    }

    /**
     * @return array{lots: int, quantity_moved: string, reservations_released: int, pick_lines_released: int}
     */
    public function sweepCurrentTenant(CarbonImmutable $asOf): array
    {
        $summary = ['lots' => 0, 'quantity_moved' => '0', 'reservations_released' => 0, 'pick_lines_released' => 0];
        $today = $asOf->toDateString();

        StockLot::query()
            ->whereNotIn('compliance_status', [LotComplianceStatus::Blocked->value, LotComplianceStatus::Recalled->value])
            ->where(function ($dates) use ($today): void {
                $dates->whereDate('expiration_date', '<', $today)->orWhereDate('best_before_date', '<', $today);
            })
            ->orderBy('id')
            ->chunkById(100, function ($lots) use ($asOf, &$summary): void {
                foreach ($lots as $lot) {
                    $item = StockItem::query()->find($lot->stock_item_id);
                    $governing = $this->calculator->governingDate($lot, $item);

                    if ($governing === null || $governing->gte($asOf)) {
                        continue;
                    }

                    $result = $this->quarantineLot($lot);

                    if ($result === null) {
                        continue;
                    }

                    $summary['lots']++;
                    $summary['quantity_moved'] = Decimal::add($summary['quantity_moved'], $result['quantity_moved']);
                    $summary['reservations_released'] += $result['reservations_released'];
                    $summary['pick_lines_released'] += $result['pick_lines_released'];
                }
            });

        $summary['quantity_moved'] = bcadd($summary['quantity_moved'], '0', 4);

        return $summary;
    }

    /**
     * Quarantines one expired lot. Returns null when there was nothing left to do for it.
     *
     * @return array{quantity_moved: string, reservations_released: int, pick_lines_released: int}|null
     */
    public function quarantineLot(StockLot $lot, string $reason = 'Lot expired: moved automatically to the scrap area'): ?array
    {
        return $this->process($lot, $reason, QuarantineLocationResolver::SCRAP_EXPIRED, LotComplianceStatus::Expired->value, self::MOVEMENT_TYPE);
    }

    /**
     * Manual quarantine: moves the lot's stock to the quarantine area of its warehouse and keeps the status the lot has
     * (quarantine, blocked or recalled), or sets it to quarantine.
     *
     * @return array{quantity_moved: string, reservations_released: int, pick_lines_released: int}|null
     */
    public function moveToQuarantine(StockLot $lot, string $reason): ?array
    {
        $status = LotComplianceStatus::tryFrom((string) $lot->compliance_status);
        $target = $status !== null && $status->isRestricted() ? $status->value : LotComplianceStatus::Quarantine->value;

        return $this->process($lot, $reason, QuarantineLocationResolver::QUARANTINE, $target, 'manual_quarantine');
    }

    /**
     * @return array{quantity_moved: string, reservations_released: int, pick_lines_released: int}|null
     */
    private function process(StockLot $lot, string $reason, string $zoneType, string $targetStatus, string $movementType): ?array
    {
        return DB::transaction(function () use ($lot, $reason, $zoneType, $targetStatus, $movementType): ?array {
            $quants = StockQuant::query()
                ->select('stock_quants.*')
                ->addSelect(['z.warehouse_id as sweep_warehouse_id'])
                ->join('warehouse_bins as b', 'b.id', '=', 'stock_quants.warehouse_bin_id')
                ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
                ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
                ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
                ->where('stock_quants.lot_id', $lot->id)
                ->where('stock_quants.quantity_on_hand', '>', 0)
                ->whereNotIn('z.zone_type', self::SEGREGATED_ZONES)
                ->orderBy('stock_quants.id')
                ->lockForUpdate()
                ->get();

            $done = $lot->compliance_status === $targetStatus && $lot->quarantined_at !== null;

            if ($quants->isEmpty() && $done) {
                return null;
            }

            $released = $this->releaseHolds($lot);
            $moved = '0';
            $destinationId = $lot->quarantine_location_id;

            foreach ($quants as $quant) {
                $warehouse = Warehouse::query()->findOrFail($quant->getAttribute('sweep_warehouse_id'));
                $destination = $this->locations->binFor($warehouse, $zoneType);
                $destinationId = (string) $destination->id;

                // The holds are gone; whatever marker the expiry listener left on the quant must not block the move.
                $quant->quantity_reserved = '0.0000';
                $quant->save();

                $quantity = bcadd((string) $quant->quantity_on_hand, '0', 4);

                $this->movements->executeTransfer(new StockTransferDTO(
                    stockItemId: (string) $quant->stock_item_id,
                    sourceBinId: (string) $quant->warehouse_bin_id,
                    destinationBinId: $destinationId,
                    quantity: (float) $quantity,
                    movementType: $movementType,
                    lotId: (string) $lot->id,
                    originDocumentType: 'stock_lot',
                    originDocumentId: (string) $lot->id,
                    notes: $reason,
                ));

                $moved = Decimal::add($moved, $quantity);
            }

            $lot->forceFill([
                'compliance_status' => $targetStatus,
                'is_quarantined' => true,
                'quarantined_at' => $lot->quarantined_at ?? now(),
                'quarantine_reason' => $lot->quarantine_reason ?? $reason,
                'quarantine_location_id' => $destinationId,
            ])->save();

            Log::info('inventory.lot.expired_auto_quarantine', [
                'lot_id' => (string) $lot->id,
                'lot_number' => $lot->lot_number,
                'quantity_moved' => $moved,
                'reservations_released' => $released['reservations'],
                'pick_lines_released' => $released['pick_lines'],
            ]);

            return ['quantity_moved' => $moved, 'reservations_released' => $released['reservations'], 'pick_lines_released' => $released['pick_lines']];
        });
    }

    /**
     * Frees the reservations and the pending pick stops that hold stock of the lot.
     *
     * @return array{reservations: int, pick_lines: int}
     */
    private function releaseHolds(StockLot $lot): array
    {
        $reservationIds = StockReservationAllocation::query()->where('lot_id', $lot->id)->pluck('stock_reservation_id')->unique()->all();
        $reservations = 0;

        foreach (StockReservation::query()->whereIn('id', $reservationIds)->where('status', 'active')->orderBy('id')->get() as $reservation) {
            $this->reservations->release($reservation);
            $reservations++;
        }

        $pickLines = 0;

        foreach (StockPickLine::query()->where('lot_id', $lot->id)->where('status', 'pending')->orderBy('id')->lockForUpdate()->get() as $line) {
            $quant = StockQuant::query()
                ->where('warehouse_bin_id', $line->warehouse_bin_id)
                ->where('stock_item_id', $line->stock_item_id)
                ->where('lot_id', $lot->id)
                ->lockForUpdate()
                ->first();

            if ($quant !== null) {
                $left = bcsub((string) $quant->quantity_reserved, (string) $line->quantity_to_pick, 4);
                $quant->quantity_reserved = bccomp($left, '0', 4) < 0 ? '0.0000' : $left;
                $quant->save();
            }

            $line->update(['status' => 'cancelled']);
            $pickLines++;
        }

        return ['reservations' => $reservations, 'pick_lines' => $pickLines];
    }
}
