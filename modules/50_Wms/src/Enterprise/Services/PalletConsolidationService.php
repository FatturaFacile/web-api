<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\SalesOrder;
use App\Support\Database\TransactionLock;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Models\WmsItemLogisticsProfile;
use Modules\Wms\Models\WmsPalletBuild;
use Modules\Wms\Models\WmsPalletBuildParcel;
use Modules\Wms\Picking\Support\ShippingAddressParser;

/**
 * Multi-order pallet consolidation. The closed parcels of several orders that go to the same destination with the same carrier
 * are loaded on pallets within the weight, height and footprint limits, and parcels that must not be stacked on stay in the
 * top layer. A plan is a pure read; building it creates the pallets as load units (LPN and SSCC) and remembers which parcel
 * sits on which pallet, so a parcel is never palletized twice.
 *
 * @phpstan-type Criteria array{warehouse_id: string, sales_order_ids?: list<string>|null, destination_keys?: list<string>|null, carrier?: string|null, group_by?: string|null, container_type?: string|null, max_weight_kg?: string|float|int|null, max_height_cm?: string|float|int|null}
 */
final class PalletConsolidationService
{
    public const string GroupByPostalCode = 'postal_code';

    public const string GroupByAddress = 'address';

    public function __construct(
        private readonly PalletPlanner $planner,
        private readonly LoadUnitService $loadUnits,
    ) {}

    /**
     * What would be built: the pallets by destination and carrier, with the parcels that cannot be placed.
     *
     * @param  Criteria  $criteria
     * @return array<string, mixed>
     */
    public function plan(string $tenantId, array $criteria): array
    {
        Warehouse::query()->where('tenant_id', $tenantId)->findOrFail($criteria['warehouse_id']);
        $spec = $this->spec($criteria);
        $groupBy = ($criteria['group_by'] ?? null) === self::GroupByAddress ? self::GroupByAddress : self::GroupByPostalCode;
        $parcels = $this->eligibleParcels($tenantId, $criteria);
        $orders = SalesOrder::query()->whereIn('id', $parcels->pluck('sales_order_id')->unique()->all())->get(['id', 'order_number', 'shipping_address', 'shipping_method'])->keyBy('id');
        $stackable = $this->stackability($tenantId, $parcels);
        $buckets = [];

        foreach ($parcels as $parcel) {
            $order = $orders->get((string) $parcel->sales_order_id);

            if ($order === null) {
                continue;
            }

            $carrier = trim((string) $order->shipping_method);

            if (isset($criteria['carrier']) && $criteria['carrier'] !== '' && mb_strtolower($carrier) !== mb_strtolower((string) $criteria['carrier'])) {
                continue;
            }

            $destination = $this->destination((string) $order->shipping_address, $groupBy);

            if (isset($criteria['destination_keys']) && $criteria['destination_keys'] !== [] && ! in_array($destination['key'], $criteria['destination_keys'], true)) {
                continue;
            }

            $key = $destination['key'].'#'.mb_strtolower($carrier);
            $buckets[$key] ??= ['destination' => $destination, 'carrier' => $carrier !== '' ? $carrier : null, 'parcels' => [], 'orders' => []];
            $buckets[$key]['orders'][(string) $order->id] = (string) $order->order_number;
            $buckets[$key]['parcels'][] = [
                'id' => (string) $parcel->id,
                'order_id' => (string) $parcel->sales_order_id,
                'weight_kg' => (string) ($parcel->actual_weight_kg ?? $parcel->theoretical_weight_kg),
                'length_cm' => $parcel->length_cm !== null ? (string) $parcel->length_cm : null,
                'width_cm' => $parcel->width_cm !== null ? (string) $parcel->width_cm : null,
                'height_cm' => $parcel->height_cm !== null ? (string) $parcel->height_cm : null,
                'is_stackable' => $stackable[(string) $parcel->id] ?? true,
            ];
        }

        ksort($buckets);
        $groups = [];

        foreach ($buckets as $bucket) {
            $result = $this->planner->plan($bucket['parcels'], $spec);
            $groups[] = [
                'destination_key' => $bucket['destination']['key'],
                'destination_country' => $bucket['destination']['country'],
                'destination_postal_code' => $bucket['destination']['postal_code'],
                'carrier' => $bucket['carrier'],
                'orders' => array_map(static fn (string $id, string $number): array => ['id' => $id, 'order_number' => $number], array_keys($bucket['orders']), array_values($bucket['orders'])),
                'parcels_count' => count($bucket['parcels']),
                'pallets' => $result['pallets'],
                'unplaced' => $result['unplaced'],
            ];
        }

        $orderIds = [];

        foreach ($groups as $group) {
            foreach ($group['orders'] as $order) {
                $orderIds[$order['id']] = true;
            }
        }

        return [
            'spec' => $spec,
            'group_by' => $groupBy,
            'groups' => $groups,
            'summary' => [
                'groups' => count($groups),
                'pallets' => array_sum(array_map(static fn (array $group): int => count($group['pallets']), $groups)),
                'parcels' => array_sum(array_map(static fn (array $group): int => $group['parcels_count'], $groups)),
                'orders' => count($orderIds),
                'unplaced' => array_sum(array_map(static fn (array $group): int => count($group['unplaced']), $groups)),
            ],
        ];
    }

    /**
     * Builds the planned pallets: one load unit and one build record each, the parcels pinned to their pallet.
     *
     * @param  Criteria  $criteria
     * @return list<WmsPalletBuild>
     */
    public function build(string $tenantId, array $criteria, ?string $binId = null): array
    {
        return DB::transaction(function () use ($tenantId, $criteria, $binId): array {
            TransactionLock::acquire("wms:pallet-build:{$tenantId}");
            $plan = $this->plan($tenantId, $criteria);

            if ($plan['summary']['pallets'] === 0) {
                throw new BusinessRuleException(__('wms_picking.errors.pallet_nothing_to_build'));
            }

            $built = [];

            foreach ($plan['groups'] as $group) {
                foreach ($group['pallets'] as $pallet) {
                    $unit = $this->loadUnits->create($tenantId, [
                        'warehouse_id' => $criteria['warehouse_id'],
                        'bin_id' => $binId,
                        'container_type' => $plan['spec']['container_type'],
                        'max_weight_kg' => $plan['spec']['max_weight_kg'],
                        'height_cm' => $pallet['stack_height_cm'],
                        'notes' => __('wms_picking.pallet.unit_note', ['parcels' => $pallet['parcels_count'], 'orders' => $pallet['orders_count'], 'destination' => $group['destination_key']]),
                    ]);
                    $unit->update(['status' => LoadUnitStatus::Open->value]);

                    $build = WmsPalletBuild::create([
                        'tenant_id' => $tenantId,
                        'warehouse_id' => $criteria['warehouse_id'],
                        'load_unit_id' => $unit->id,
                        'destination_key' => $group['destination_key'],
                        'destination_country' => $group['destination_country'],
                        'destination_postal_code' => $group['destination_postal_code'],
                        'carrier' => $group['carrier'],
                        'parcels_count' => $pallet['parcels_count'],
                        'orders_count' => $pallet['orders_count'],
                        'parcels_weight_kg' => $pallet['parcels_weight_kg'],
                        'gross_weight_kg' => $pallet['gross_weight_kg'],
                        'volume_m3' => $pallet['volume_m3'],
                        'stack_height_cm' => $pallet['stack_height_cm'],
                        'status' => WmsPalletBuild::Built,
                    ]);

                    foreach ($pallet['parcels'] as $row) {
                        WmsPalletBuildParcel::create([...$row, 'tenant_id' => $tenantId, 'pallet_build_id' => $build->id]);
                    }

                    $built[] = $build->refresh()->load(self::Relations);
                }
            }

            return $built;
        });
    }

    /**
     * Takes a built pallet apart: its parcels are free for another pallet and its (still empty) load unit is deleted.
     */
    public function dissolve(WmsPalletBuild $build): WmsPalletBuild
    {
        return DB::transaction(function () use ($build): WmsPalletBuild {
            $locked = WmsPalletBuild::query()->whereKey($build->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== WmsPalletBuild::Built) {
                throw new BusinessRuleException(__('wms_picking.errors.pallet_not_built'));
            }

            $unit = $locked->loadUnit;

            if ($unit !== null) {
                if (! in_array($unit->status, LoadUnitStatus::editable(), true)) {
                    throw new BusinessRuleException(__('wms_picking.errors.pallet_already_moving', ['status' => $unit->status]));
                }

                $this->loadUnits->delete($unit);
            }

            WmsPalletBuildParcel::query()->where('pallet_build_id', $locked->id)->delete();
            $locked->update(['status' => WmsPalletBuild::Dissolved]);

            return $locked->refresh()->load(self::Relations);
        });
    }

    /**
     * Relations a presented build carries.
     *
     * @var list<string>
     */
    public const array Relations = ['loadUnit:id,lpn,sscc,container_type,status,bin_id', 'parcels.parcel:id,parcel_number,sscc_code', 'parcels.salesOrder:id,order_number'];

    /**
     * Pallet specification: the footprint and tare of the container type, the limits of the request or of the configuration.
     *
     * @param  Criteria  $criteria
     * @return array{container_type: string, length_cm: string, width_cm: string, tare_kg: string, max_weight_kg: string, max_height_cm: string, layer_fill_percent: string}
     */
    private function spec(array $criteria): array
    {
        $type = ContainerType::tryFrom((string) ($criteria['container_type'] ?? config('wms_logistics.pallets.container_type')));
        $footprint = $type?->footprint();

        if ($type === null || $footprint === null || ! $type->isCarrier()) {
            throw new BusinessRuleException(__('wms_picking.errors.pallet_container_invalid'));
        }

        return [
            'container_type' => $type->value,
            'length_cm' => $footprint['length_cm'],
            'width_cm' => $footprint['width_cm'],
            'tare_kg' => $type->tareKg(),
            'max_weight_kg' => bcadd((string) ($criteria['max_weight_kg'] ?? config('wms_logistics.pallets.max_weight_kg')), '0', 3),
            'max_height_cm' => bcadd((string) ($criteria['max_height_cm'] ?? config('wms_logistics.pallets.max_height_cm')), '0', 2),
            'layer_fill_percent' => bcadd((string) config('wms_logistics.pallets.layer_fill_percent'), '0', 2),
        ];
    }

    /**
     * Closed parcels (their order has a delivery note) of the warehouse that sit on no pallet.
     *
     * @param  Criteria  $criteria
     * @return Collection<int, ShipmentParcel>
     */
    private function eligibleParcels(string $tenantId, array $criteria): Collection
    {
        return ShipmentParcel::query()
            ->where('tenant_id', $tenantId)
            ->where('status', ShipmentParcel::Closed)
            ->whereNotNull('delivery_note_id')
            ->whereIn('packing_session_id', PackingSession::query()->whereIn('packing_station_id', PackingStation::query()->where('warehouse_id', $criteria['warehouse_id'])->select('id'))->select('id'))
            ->whereNotIn('id', WmsPalletBuildParcel::query()->whereIn('pallet_build_id', WmsPalletBuild::query()->where('status', WmsPalletBuild::Built)->select('id'))->select('shipment_parcel_id'))
            ->when(isset($criteria['sales_order_ids']) && $criteria['sales_order_ids'] !== [], static fn ($query) => $query->whereIn('sales_order_id', $criteria['sales_order_ids']))
            ->orderBy('sales_order_id')
            ->orderBy('parcel_number')
            ->get();
    }

    /**
     * Whether other goods may be stacked on each parcel: not when it holds an item whose profile forbids it.
     *
     * @param  Collection<int, ShipmentParcel>  $parcels
     * @return array<string, bool>
     */
    private function stackability(string $tenantId, Collection $parcels): array
    {
        $parcels->load('items:id,shipment_parcel_id,product_id');
        $productIds = $parcels->flatMap(static fn (ShipmentParcel $parcel) => $parcel->items->pluck('product_id'))->filter()->unique()->all();
        $blockedProducts = StockItem::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('product_id', $productIds)
            ->whereIn('id', WmsItemLogisticsProfile::query()->where('tenant_id', $tenantId)->where('is_stackable', false)->select('stock_item_id'))
            ->pluck('product_id')
            ->map(static fn (mixed $id): string => (string) $id)
            ->all();
        $result = [];

        foreach ($parcels as $parcel) {
            $result[(string) $parcel->id] = $parcel->items->every(static fn ($item): bool => ! in_array((string) $item->product_id, $blockedProducts, true));
        }

        return $result;
    }

    /**
     * Country, postal code and the key of the destination: country and postal code, or the whole normalized address.
     *
     * @return array{key: string, country: string|null, postal_code: string|null}
     */
    private function destination(string $address, string $groupBy): array
    {
        $parsed = ShippingAddressParser::parse($address);
        $postal = $parsed['postal_code'] !== null ? strtoupper((string) preg_replace('/\s+/', '', $parsed['postal_code'])) : null;
        $key = ($parsed['country'] ?? '??').'-'.($postal ?? '?');

        if ($groupBy === self::GroupByAddress) {
            $key .= '-'.substr(hash('sha256', mb_strtolower((string) preg_replace('/\s+/', ' ', trim($address)))), 0, 10);
        }

        return ['key' => $key, 'country' => $parsed['country'], 'postal_code' => $postal];
    }
}
