<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use App\Exceptions\BusinessRuleException;
use App\Support\Database\TransactionLock;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Enums\ShipmentStatus;
use Modules\Wms\Enterprise\Models\WmsCarrierManifest;
use Modules\Wms\Enterprise\Models\WmsCarrierService;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Models\WmsLoadUnitItem;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Enterprise\Models\WmsShipmentLoadUnit;

/**
 * Outbound shipments built from staged load units: weights and price by carrier service, label and tracking number, the
 * carrier manifest of the day and the dispatch that takes the staged stock out and puts the units in the shipped state.
 */
final class ShipmentService
{
    public const string MOVEMENT_TYPE = 'shipment';

    public function __construct(
        private readonly LoadUnitMetrics $metrics,
        private readonly ShipmentRating $rating,
        private readonly DispatchDocumentRenderer $documents,
        private readonly DoubleEntryMovementServiceInterface $movements,
    ) {}

    /**
     * @param  array<string, mixed>  $data  warehouse_id, carrier_service_id, load_unit_ids, recipient, destination_country, rate_zone, dock_door_id, planned_at
     */
    public function create(string $tenantId, array $data): WmsShipment
    {
        return DB::transaction(function () use ($tenantId, $data): WmsShipment {
            $service = WmsCarrierService::query()->with('carrier')->findOrFail($data['carrier_service_id']);

            if (! $service->is_active) {
                throw new BusinessRuleException(__('wms_enterprise.errors.service_inactive'));
            }

            $units = WmsLoadUnit::query()->whereIn('id', $data['load_unit_ids'])->lockForUpdate()->get();

            if ($units->count() !== count(array_unique($data['load_unit_ids']))) {
                throw new BusinessRuleException(__('wms_enterprise.errors.unit_unknown'));
            }

            $busy = WmsShipmentLoadUnit::query()
                ->whereIn('load_unit_id', $units->pluck('id'))
                ->whereIn('shipment_id', WmsShipment::query()->where('status', '!=', ShipmentStatus::Cancelled->value)->select('id'))
                ->exists();

            if ($busy) {
                throw new BusinessRuleException(__('wms_enterprise.errors.unit_already_shipped'));
            }

            $gross = '0';
            $volumetric = '0';
            $pallets = 0;
            $parcels = 0;
            $packages = [];

            foreach ($units as $unit) {
                if ((string) $unit->warehouse_id !== (string) $data['warehouse_id'] || $unit->status !== LoadUnitStatus::Staged->value || $unit->parent_load_unit_id !== null) {
                    throw new BusinessRuleException(__('wms_enterprise.errors.unit_not_staged', ['lpn' => $unit->lpn]));
                }

                $weight = $this->metrics->rollup($unit)['gross_weight_kg'];
                $volume = $this->rating->volumetricWeight($this->metrics->envelopeVolume($unit) ?? $this->metrics->rollup($unit)['volume_m3'], (int) $service->volumetric_divisor);
                $gross = Quantity::add($gross, $weight, 3);
                $volumetric = Quantity::add($volumetric, $volume, 3);
                str_contains((string) $unit->container_type, 'pallet') ? $pallets++ : $parcels++;
                $packages[] = ['load_unit_id' => $unit->id, 'weight_kg' => $weight, 'volumetric_weight_kg' => $volume];
            }

            $chargeable = $this->rating->chargeable($gross, $volumetric);

            if ($service->max_weight_kg !== null && Quantity::compare($chargeable, (string) $service->max_weight_kg) > 0) {
                throw new BusinessRuleException(__('wms_enterprise.errors.service_max_weight', ['max' => (string) $service->max_weight_kg]));
            }

            $warehouse = Warehouse::query()->findOrFail($data['warehouse_id']);
            $shipment = WmsShipment::query()->create([
                'tenant_id' => $tenantId,
                'warehouse_id' => $warehouse->id,
                'carrier_service_id' => $service->id,
                'dock_door_id' => $data['dock_door_id'] ?? null,
                'shipment_number' => $this->nextNumber($tenantId),
                'status' => ShipmentStatus::Draft->value,
                'recipient' => $data['recipient'] ?? null,
                'destination_country' => isset($data['destination_country']) ? strtoupper((string) $data['destination_country']) : null,
                'rate_zone' => $data['rate_zone'] ?? null,
                'parcels_count' => $parcels,
                'pallets_count' => $pallets,
                'gross_weight_kg' => $gross,
                'volumetric_weight_kg' => $volumetric,
                'chargeable_weight_kg' => $chargeable,
                'estimated_cost' => $this->rating->price($service, $data['rate_zone'] ?? null, $chargeable),
                'planned_at' => $data['planned_at'] ?? null,
            ]);

            foreach ($packages as $package) {
                WmsShipmentLoadUnit::query()->create([...$package, 'tenant_id' => $tenantId, 'shipment_id' => $shipment->id]);
            }

            $shipment->update(['waybill_data' => $this->waybill($shipment->refresh(), $warehouse)]);

            return $shipment->refresh();
        });
    }

    /**
     * Allocates the tracking number and renders the carrier label.
     */
    public function label(WmsShipment $shipment, string $format): string
    {
        return DB::transaction(function () use ($shipment, $format): string {
            $shipment = WmsShipment::query()->whereKey($shipment->id)->lockForUpdate()->firstOrFail();

            if (! in_array($shipment->status, [ShipmentStatus::Draft->value, ShipmentStatus::Labelled->value, ShipmentStatus::Manifested->value], true)) {
                throw new BusinessRuleException(__('wms_enterprise.errors.shipment_status', ['status' => $shipment->status]));
            }

            if ($shipment->tracking_number === null) {
                $shipment->tracking_number = $this->nextTracking((string) $shipment->tenant_id);
                $shipment->status = ShipmentStatus::Labelled->value;
            }

            $format = strtolower($format);
            $body = $format === 'pdf' ? $this->documents->pdf($this->documents->labelHtml($shipment), true) : $this->documents->labelZpl($shipment);

            if ($format !== 'pdf') {
                $shipment->label_content = $body;
            }

            $shipment->save();

            return $body;
        });
    }

    public function cancel(WmsShipment $shipment): WmsShipment
    {
        $shipment = WmsShipment::query()->whereKey($shipment->id)->lockForUpdate()->firstOrFail();

        if ($shipment->status === ShipmentStatus::Dispatched->value || $shipment->status === ShipmentStatus::Cancelled->value || $shipment->manifest_id !== null) {
            throw new BusinessRuleException(__('wms_enterprise.errors.shipment_status', ['status' => $shipment->status]));
        }

        $shipment->update(['status' => ShipmentStatus::Cancelled->value]);

        return $shipment->refresh();
    }

    /**
     * Closes the manifest of a carrier for a warehouse and day: every labelled shipment of that carrier that is not on a
     * manifest yet goes on it.
     */
    public function closeManifest(string $tenantId, string $warehouseId, string $carrierId, ?string $date, ?string $userId): WmsCarrierManifest
    {
        return DB::transaction(function () use ($tenantId, $warehouseId, $carrierId, $date, $userId): WmsCarrierManifest {
            $day = $date !== null ? Carbon::parse($date) : Carbon::today();
            $shipments = WmsShipment::query()
                ->where('warehouse_id', $warehouseId)
                ->where('status', ShipmentStatus::Labelled->value)
                ->whereNull('manifest_id')
                ->whereIn('carrier_service_id', WmsCarrierService::query()->where('shipping_carrier_id', $carrierId)->select('id'))
                ->lockForUpdate()
                ->get();

            if ($shipments->isEmpty()) {
                throw new BusinessRuleException(__('wms_enterprise.errors.manifest_empty'));
            }

            $manifest = WmsCarrierManifest::query()->create([
                'tenant_id' => $tenantId,
                'warehouse_id' => $warehouseId,
                'shipping_carrier_id' => $carrierId,
                'manifest_number' => $this->nextManifestNumber($tenantId, $day),
                'manifest_date' => $day->toDateString(),
                'status' => 'closed',
                'shipments_count' => $shipments->count(),
                'parcels_count' => (int) $shipments->sum(static fn (WmsShipment $shipment): int => $shipment->parcels_count + $shipment->pallets_count),
                'total_weight_kg' => Quantity::of((string) $shipments->sum('gross_weight_kg'), 3),
                'closed_at' => Carbon::now(),
                'closed_by' => $userId,
            ]);

            WmsShipment::query()->whereIn('id', $shipments->pluck('id'))->update(['manifest_id' => $manifest->id, 'status' => ShipmentStatus::Manifested->value]);

            return $manifest->refresh();
        });
    }

    /**
     * Confirms the departure of a shipment: the stock of its staged units leaves the warehouse (one movement per content
     * line, no destination bin) and the units are shipped.
     */
    public function dispatch(WmsShipment $shipment, ?string $userId): WmsShipment
    {
        return DB::transaction(function () use ($shipment, $userId): WmsShipment {
            $shipment = WmsShipment::query()->whereKey($shipment->id)->lockForUpdate()->firstOrFail();

            if (! in_array($shipment->status, [ShipmentStatus::Labelled->value, ShipmentStatus::Manifested->value], true)) {
                throw new BusinessRuleException(__('wms_enterprise.errors.shipment_status', ['status' => $shipment->status]));
            }

            foreach (WmsShipmentLoadUnit::query()->where('shipment_id', $shipment->id)->get() as $package) {
                $unit = WmsLoadUnit::query()->whereKey($package->load_unit_id)->lockForUpdate()->firstOrFail();

                if ($unit->status !== LoadUnitStatus::Staged->value || $unit->bin_id === null) {
                    throw new BusinessRuleException(__('wms_enterprise.errors.unit_not_staged', ['lpn' => $unit->lpn]));
                }

                $family = $this->metrics->family($unit);

                foreach (WmsLoadUnitItem::query()->whereIn('load_unit_id', $family)->get() as $line) {
                    $this->movements->executeTransfer(new StockTransferDTO(
                        stockItemId: (string) $line->stock_item_id,
                        sourceBinId: (string) $unit->bin_id,
                        destinationBinId: null,
                        quantity: (float) $line->quantity,
                        movementType: self::MOVEMENT_TYPE,
                        lotId: $line->lot_id !== null ? (string) $line->lot_id : null,
                        originDocumentType: 'wms_shipment',
                        originDocumentId: (string) $shipment->id,
                        userId: $userId,
                    ));
                }

                WmsLoadUnit::query()->whereIn('id', $family)->update(['status' => LoadUnitStatus::Shipped->value, 'shipped_at' => Carbon::now(), 'bin_id' => null]);
            }

            $shipment->update(['status' => ShipmentStatus::Dispatched->value, 'dispatched_at' => Carbon::now()]);

            return $shipment->refresh();
        });
    }

    /**
     * Dispatches every shipment of a manifest.
     */
    public function dispatchManifest(WmsCarrierManifest $manifest, ?string $userId): WmsCarrierManifest
    {
        return DB::transaction(function () use ($manifest, $userId): WmsCarrierManifest {
            foreach (WmsShipment::query()->where('manifest_id', $manifest->id)->where('status', ShipmentStatus::Manifested->value)->get() as $shipment) {
                $this->dispatch($shipment, $userId);
            }

            return $manifest->refresh();
        });
    }

    /**
     * CMR / customs transport waybill data: sender, recipient, goods per load unit, totals; the customs flag is raised when
     * the goods cross a border.
     *
     * @return array<string, mixed>
     */
    private function waybill(WmsShipment $shipment, Warehouse $warehouse): array
    {
        $goods = [];

        foreach (WmsShipmentLoadUnit::query()->with('loadUnit')->where('shipment_id', $shipment->id)->get() as $package) {
            $unit = $package->loadUnit;

            if ($unit === null) {
                continue;
            }

            $lines = WmsLoadUnitItem::query()->with('item:id,sku,name')->whereIn('load_unit_id', $this->metrics->family($unit))->get();
            $goods[] = [
                'sscc' => $unit->sscc,
                'lpn' => $unit->lpn,
                'container_type' => $unit->container_type,
                'gross_weight_kg' => (string) $package->weight_kg,
                'items' => $lines->map(static fn (WmsLoadUnitItem $line): array => ['sku' => $line->item?->sku, 'name' => $line->item?->name, 'quantity' => (string) $line->quantity])->all(),
            ];
        }

        $origin = strtoupper((string) $warehouse->country);

        return [
            'sender' => ['name' => $warehouse->name, 'city' => $warehouse->city, 'postal_code' => $warehouse->postal_code, 'country' => $origin !== '' ? $origin : null],
            'recipient' => $shipment->recipient,
            'goods' => $goods,
            'total_packages' => $shipment->parcels_count + $shipment->pallets_count,
            'gross_weight_kg' => (string) $shipment->gross_weight_kg,
            'cross_border' => $origin !== '' && $shipment->destination_country !== null && $origin !== $shipment->destination_country,
            'container_types' => array_values(array_unique(array_map(static fn (array $good): string => ContainerType::from((string) $good['container_type'])->value, $goods))),
        ];
    }

    private function nextNumber(string $tenantId): string
    {
        TransactionLock::acquire("wms:shipment-number:{$tenantId}");
        $serial = WmsShipment::withTrashed()->where('tenant_id', $tenantId)->count() + 1;

        return 'SHP-'.Carbon::now()->format('Y').'-'.str_pad((string) $serial, 6, '0', STR_PAD_LEFT);
    }

    private function nextTracking(string $tenantId): string
    {
        TransactionLock::acquire("wms:shipment-tracking:{$tenantId}");
        $serial = WmsShipment::withTrashed()->where('tenant_id', $tenantId)->whereNotNull('tracking_number')->count() + 1;

        return Carbon::now()->format('ymd').str_pad((string) $serial, 8, '0', STR_PAD_LEFT);
    }

    private function nextManifestNumber(string $tenantId, Carbon $day): string
    {
        TransactionLock::acquire("wms:manifest-number:{$tenantId}");
        $serial = WmsCarrierManifest::withTrashed()->where('tenant_id', $tenantId)->whereDate('manifest_date', $day->toDateString())->count() + 1;

        return 'MAN-'.$day->format('Ymd').'-'.str_pad((string) $serial, 3, '0', STR_PAD_LEFT);
    }
}
