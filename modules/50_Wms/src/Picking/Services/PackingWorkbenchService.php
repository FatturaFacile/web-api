<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\SalesOrder;
use App\Support\Database\TransactionLock;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Models\PackingSession;
use Modules\Wms\Models\PackingStation;
use Modules\Wms\Models\PickingCartSlot;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingTaskLineAllocation;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveOrder;
use Modules\Wms\Models\ShipmentParcel;
use Modules\Wms\Models\ShipmentParcelItem;
use Modules\Wms\Picking\Contracts\PickingShipmentGateway;
use Modules\Wms\Picking\Enums\PackingSessionStatus;
use Modules\Wms\Picking\Enums\WaveOrderStatus;
use Modules\Wms\Picking\Enums\WaveStatus;
use Modules\Wms\Picking\Enums\WeightSource;
use Modules\Wms\Picking\Support\Gs1;

/**
 * The packing workbench. A scan of a cart compartment, a tote, a wave number or a sales order number opens the packing
 * session of one order; the operator builds its parcels ("collo n of N") from what was picked, weighs them (scale,
 * manual or theoretical) and closes them with a carrier label. Closing the order issues the delivery note (DDT) for
 * the packed quantities, which takes the shipped stock out of the staging bin, builds the packing list, and moves the
 * order and, when it was the last one, the wave to their final state.
 */
final class PackingWorkbenchService
{
    public function __construct(
        private readonly PickingShipmentGateway $shipments,
        private readonly PickingDocumentRenderer $documents,
        private readonly PackagingCatalog $packaging,
        private readonly CartonizationService $cartonization,
    ) {}

    /**
     * Finds the order a barcode stands for and opens (or resumes) its packing session at the station.
     *
     * @return array{session: PackingSession, resolved_via: string}
     */
    public function scan(PackingStation $station, string $barcode, string $userId): array
    {
        return DB::transaction(function () use ($station, $barcode, $userId): array {
            $tenantId = (string) $station->tenant_id;
            [$via, $waveOrder, $order, $wave] = $this->resolve($tenantId, trim($barcode));

            if ($waveOrder !== null) {
                $this->assertPackable($waveOrder);
            }

            $existing = PackingSession::query()
                ->where('tenant_id', $tenantId)
                ->where('sales_order_id', $order->id)
                ->whereIn('status', [PackingSessionStatus::Open->value, PackingSessionStatus::Weighing->value])
                ->lockForUpdate()
                ->first();

            if ($existing !== null) {
                return ['session' => $existing, 'resolved_via' => $via];
            }

            $session = PackingSession::create([
                'tenant_id' => $tenantId,
                'picking_wave_id' => $wave?->id,
                'sales_order_id' => $order->id,
                'packing_station_id' => $station->id,
                'operator_user_id' => $userId,
                'status' => PackingSessionStatus::Open->value,
                'started_at' => Carbon::now(),
            ]);

            if ($wave !== null && in_array($wave->status, [WaveStatus::Picked->value, WaveStatus::PartiallyPicked->value], true)) {
                $wave->update(['status' => WaveStatus::Packing->value]);
            }

            return ['session' => $session, 'resolved_via' => $via];
        });
    }

    /**
     * What there is to pack for the order and what is already in parcels.
     *
     * @return array<string, mixed>
     */
    public function snapshot(PackingSession $session): array
    {
        $session->loadMissing(['salesOrder.contact', 'salesOrder.items', 'parcels.items', 'station']);
        $order = $session->salesOrder;
        $lines = $this->lines($session);
        $waveOrder = $session->picking_wave_id !== null
            ? PickingWaveOrder::query()->where('picking_wave_id', $session->picking_wave_id)->where('sales_order_id', $session->sales_order_id)->first()
            : null;
        $next = $session->picking_wave_id !== null ? $this->nextOrder($session) : null;

        return [
            'session' => $session,
            'order' => [
                'id' => $order->id,
                'order_number' => $order->order_number,
                'customer' => $this->customerName($order),
                'address_lines' => $this->addressLines($order->shipping_address),
                'shipping_method' => $order->shipping_method,
            ],
            'wave_order' => $waveOrder,
            'lines' => array_values($lines),
            'packaging_types' => array_values(array_map(static fn (array $type): array => ['code' => $type['code'], 'name' => $type['name'], 'tare_kg' => $type['tare_kg'], 'length_cm' => (float) $type['length_cm'], 'width_cm' => (float) $type['width_cm'], 'height_cm' => (float) $type['height_cm'], 'max_weight_kg' => $type['max_weight_kg'], 'source' => $type['source']], $this->packaging->all((string) $session->tenant_id))),
            'next_order' => $next,
        ];
    }

    /**
     * Which orders of the wave the scanned product belongs to and how many units each still needs, for the put-wall.
     *
     * @return array<string, mixed>
     */
    public function ventilation(string $tenantId, string $waveId, string $barcode): array
    {
        $code = mb_strtolower(trim($barcode));
        $item = StockItem::query()
            ->where(static fn ($query) => $query->whereRaw('LOWER(COALESCE(barcode_ean13, \'\')) = ?', [$code])->orWhereRaw('LOWER(COALESCE(barcode_custom, \'\')) = ?', [$code])->orWhereRaw('LOWER(sku) = ?', [$code]))
            ->first();

        if ($item === null) {
            throw new BusinessRuleException(__('wms_picking.errors.item_unknown'));
        }

        $wave = PickingWave::query()->where('tenant_id', $tenantId)->findOrFail($waveId);
        $targets = [];

        foreach (PickingWaveOrder::query()->where('picking_wave_id', $wave->id)->with('salesOrder.items')->orderBy('sequence_no')->get() as $waveOrder) {
            $order = $waveOrder->salesOrder;

            if ($order === null || $waveOrder->status === WaveOrderStatus::Packed->value) {
                continue;
            }

            $session = new PackingSession(['picking_wave_id' => $wave->id, 'sales_order_id' => $order->id]);
            $session->setRelation('salesOrder', $order);

            foreach ($this->lines($session) as $line) {
                if ($line['stock_item_id'] === (string) $item->id && Quantity::isPositive($line['remaining'])) {
                    $targets[] = [
                        'sales_order_id' => (string) $order->id,
                        'order_number' => (string) $order->order_number,
                        'tote_barcode' => $waveOrder->tote_barcode,
                        'cart_slot_code' => $waveOrder->cart_slot_code,
                        'sales_order_line_id' => $line['sales_order_line_id'],
                        'remaining' => $line['remaining'],
                    ];
                }
            }
        }

        return ['stock_item_id' => $item->id, 'sku' => $item->sku, 'name' => $item->name, 'targets' => $targets];
    }

    public function addParcel(PackingSession $session, ?string $packagingType = null): ShipmentParcel
    {
        return DB::transaction(function () use ($session, $packagingType): ShipmentParcel {
            $locked = $this->lockOpen($session);
            $type = $packagingType !== null ? $this->packaging->find((string) $locked->tenant_id, $packagingType) : [];

            if ($packagingType !== null && $type === null) {
                throw new BusinessRuleException(__('wms_picking.errors.packaging_unknown'));
            }

            $type ??= [];
            $number = (int) ShipmentParcel::withTrashed()->where('packing_session_id', $locked->id)->max('parcel_number') + 1;

            return ShipmentParcel::create([
                'tenant_id' => $locked->tenant_id,
                'packing_session_id' => $locked->id,
                'sales_order_id' => $locked->sales_order_id,
                'parcel_number' => $number,
                'packaging_type_code' => $packagingType,
                'length_cm' => $type['length_cm'] ?? null,
                'width_cm' => $type['width_cm'] ?? null,
                'height_cm' => $type['height_cm'] ?? null,
                'theoretical_weight_kg' => Quantity::of((string) ($type['tare_kg'] ?? 0), 3),
                'weight_source' => WeightSource::Theoretical->value,
                'status' => ShipmentParcel::Open,
            ])->refresh();
        });
    }

    /**
     * Automatic cartonization of what is left to pack: proposes the parcels (carton type and content of each) and, when
     * asked, opens them with that content. With `$replaceOpen` the open parcels are first taken apart, so their content is
     * packed again; closed parcels are never touched.
     *
     * @param  list<string>|null  $cartonCodes  Restricts the carton types of the proposal.
     * @return array{plan: array<string, mixed>, parcels: list<ShipmentParcel>, applied: bool}
     */
    public function cartonize(PackingSession $session, bool $apply, bool $replaceOpen = false, ?array $cartonCodes = null): array
    {
        return DB::transaction(function () use ($session, $apply, $replaceOpen, $cartonCodes): array {
            $locked = $this->lockOpen($session);
            $freed = $replaceOpen ? $this->openParcelQuantities($locked) : [];
            $lines = array_map(static function (array $line) use ($freed): array {
                $line['remaining'] = Quantity::min(Quantity::add($line['remaining'], $freed[$line['sales_order_line_id']] ?? '0'), $line['picked']);

                return $line;
            }, array_values($this->lines($locked)));

            $plan = $this->cartonization->propose((string) $locked->tenant_id, $lines, $cartonCodes);

            if (! $apply) {
                return ['plan' => $plan, 'parcels' => [], 'applied' => false];
            }

            if ($replaceOpen) {
                foreach (ShipmentParcel::query()->where('packing_session_id', $locked->id)->where('status', ShipmentParcel::Open)->get() as $open) {
                    ShipmentParcelItem::query()->where('shipment_parcel_id', $open->id)->forceDelete();
                    $open->forceDelete();
                }
            }

            $parcels = [];

            foreach ($plan['parcels'] as $proposed) {
                $parcel = $this->addParcel($locked, (string) $proposed['carton_code']);
                $parcels[] = $this->updateParcel($parcel, ['items' => array_map(static fn (array $item): array => ['sales_order_line_id' => $item['sales_order_line_id'], 'quantity' => $item['quantity']], $proposed['items'])]);
            }

            return ['plan' => $plan, 'parcels' => $parcels, 'applied' => true];
        });
    }

    /**
     * Units of each order line that sit in the open parcels of the session.
     *
     * @return array<string, string>
     */
    private function openParcelQuantities(PackingSession $session): array
    {
        return ShipmentParcelItem::query()
            ->whereIn('shipment_parcel_id', ShipmentParcel::query()->where('packing_session_id', $session->id)->where('status', ShipmentParcel::Open)->select('id'))
            ->selectRaw('sales_order_line_id, SUM(quantity) as packed')->groupBy('sales_order_line_id')->pluck('packed', 'sales_order_line_id')
            ->map(static fn (mixed $packed): string => Quantity::of((string) $packed))->all();
    }

    /**
     * Sets the packaging, the dimensions and the content of an open parcel.
     *
     * @param  array{packaging_type_code?: string|null, length_cm?: string|float|null, width_cm?: string|float|null, height_cm?: string|float|null, items?: list<array{sales_order_line_id: string, quantity: string|float|int, lot_id?: string|null}>}  $data
     */
    public function updateParcel(ShipmentParcel $parcel, array $data): ShipmentParcel
    {
        return DB::transaction(function () use ($parcel, $data): ShipmentParcel {
            $locked = $this->lockOpenParcel($parcel);
            $session = PackingSession::query()->findOrFail($locked->packing_session_id);

            if (array_key_exists('packaging_type_code', $data)) {
                $code = $data['packaging_type_code'];

                $type = $code !== null ? $this->packaging->find((string) $locked->tenant_id, (string) $code) : [];

                if ($type === null) {
                    throw new BusinessRuleException(__('wms_picking.errors.packaging_unknown'));
                }

                $locked->packaging_type_code = $code;

                foreach (['length_cm', 'width_cm', 'height_cm'] as $dimension) {
                    if (! array_key_exists($dimension, $data)) {
                        $locked->{$dimension} = $type[$dimension] ?? null;
                    }
                }
            }

            foreach (['length_cm', 'width_cm', 'height_cm'] as $dimension) {
                if (array_key_exists($dimension, $data)) {
                    $locked->{$dimension} = $data[$dimension];
                }
            }

            $locked->save();

            if (array_key_exists('items', $data)) {
                $this->replaceItems($locked, $session, $data['items']);
            }

            $this->refreshTheoreticalWeight($locked);

            return $locked->refresh()->load('items');
        });
    }

    /**
     * Records the weight of a parcel: the scale or manual reading, or the theoretical weight.
     */
    public function recordWeight(ShipmentParcel $parcel, ?string $weightKg, string $source): ShipmentParcel
    {
        $weightSource = WeightSource::tryFrom($source);

        if ($weightSource === null) {
            throw new BusinessRuleException(__('wms_picking.errors.weight_source_invalid'));
        }

        return DB::transaction(function () use ($parcel, $weightKg, $weightSource): ShipmentParcel {
            $locked = $this->lockOpenParcel($parcel);

            if ($weightSource === WeightSource::Theoretical) {
                $this->refreshTheoreticalWeight($locked);
                $locked->refresh();
                $locked->update(['actual_weight_kg' => $locked->theoretical_weight_kg, 'weight_source' => WeightSource::Theoretical->value]);
            } else {
                if ($weightKg === null || ! Quantity::isPositive($weightKg)) {
                    throw new BusinessRuleException(__('wms_picking.errors.weight_required'));
                }

                $locked->update(['actual_weight_kg' => Quantity::of($weightKg, 3), 'weight_source' => $weightSource->value]);
            }

            PackingSession::query()->whereKey($locked->packing_session_id)->where('status', PackingSessionStatus::Open->value)->update(['status' => PackingSessionStatus::Weighing->value]);

            return $locked->refresh();
        });
    }

    public function deleteParcel(ShipmentParcel $parcel): void
    {
        DB::transaction(function () use ($parcel): void {
            $locked = $this->lockOpenParcel($parcel);
            ShipmentParcelItem::query()->where('shipment_parcel_id', $locked->id)->forceDelete();
            $locked->forceDelete();
        });
    }

    /**
     * Closes a parcel: it needs content and a weight (the theoretical one when nobody weighed it), and gets its SSCC and
     * its carrier label in the requested format.
     */
    public function closeParcel(ShipmentParcel $parcel, string $labelFormat = 'ZPL'): ShipmentParcel
    {
        return DB::transaction(function () use ($parcel, $labelFormat): ShipmentParcel {
            $locked = $this->lockOpenParcel($parcel);

            if (! ShipmentParcelItem::query()->where('shipment_parcel_id', $locked->id)->exists()) {
                throw new BusinessRuleException(__('wms_picking.errors.parcel_empty'));
            }

            $this->refreshTheoreticalWeight($locked);
            $locked->refresh();

            if ($locked->actual_weight_kg === null) {
                $locked->actual_weight_kg = $locked->theoretical_weight_kg;
                $locked->weight_source = WeightSource::Theoretical->value;
            }

            $locked->sscc_code ??= $this->nextSscc((string) $locked->tenant_id);
            $locked->carrier_label_format = strtoupper($labelFormat) === 'PDF' ? 'PDF' : 'ZPL';
            $locked->status = ShipmentParcel::Closed;
            $locked->packed_at = Carbon::now();
            $locked->save();
            $this->renderLabel($locked);

            PackingSession::query()->whereKey($locked->packing_session_id)->where('status', PackingSessionStatus::Weighing->value)->update(['status' => PackingSessionStatus::Open->value]);

            return $locked->refresh();
        });
    }

    /**
     * One click: closes the open parcels, issues the delivery note for what was packed, builds the packing list and
     * finishes the order (and the wave when it was the last one).
     *
     * @return array{session: PackingSession, delivery_note: array{id: string, number: string}, packing_list: array<string, mixed>, next_order: array<string, mixed>|null}
     */
    public function closeOrder(PackingSession $session, string $userId, string $labelFormat = 'ZPL'): array
    {
        return DB::transaction(function () use ($session, $userId, $labelFormat): array {
            $locked = $this->lockOpen($session);
            TransactionLock::acquire("wms:pack:{$locked->sales_order_id}");

            foreach (ShipmentParcel::query()->where('packing_session_id', $locked->id)->where('status', ShipmentParcel::Open)->orderBy('parcel_number')->get() as $open) {
                if (ShipmentParcelItem::query()->where('shipment_parcel_id', $open->id)->exists()) {
                    $this->closeParcel($open, $labelFormat);
                } else {
                    $open->forceDelete();
                }
            }

            $parcels = ShipmentParcel::query()->where('packing_session_id', $locked->id)->with('items')->orderBy('parcel_number')->get();

            if ($parcels->isEmpty()) {
                throw new BusinessRuleException(__('wms_picking.errors.no_parcels'));
            }

            $lines = $this->lines($locked);
            $unpacked = array_filter($lines, static fn (array $line): bool => Quantity::isPositive($line['remaining']));

            if ($unpacked !== []) {
                throw new BusinessRuleException(__('wms_picking.errors.items_unpacked', ['items' => implode(', ', array_map(static fn (array $line): string => $line['sku'].' ×'.$line['remaining'], $unpacked))]));
            }

            $perLine = [];

            foreach ($parcels as $parcel) {
                foreach ($parcel->items as $item) {
                    $perLine[(string) $item->sales_order_line_id] = Quantity::add($perLine[(string) $item->sales_order_line_id] ?? '0', (string) $item->quantity);
                }
            }

            $order = SalesOrder::query()->findOrFail($locked->sales_order_id);
            $wave = $locked->picking_wave_id !== null ? PickingWave::query()->find($locked->picking_wave_id) : null;
            $warehouseId = $wave !== null ? (string) $wave->warehouse_id : (string) PackingStation::query()->whereKey($locked->packing_station_id)->value('warehouse_id');
            $totalWeight = $parcels->reduce(static fn (string $sum, ShipmentParcel $parcel): string => Quantity::add($sum, (string) ($parcel->actual_weight_kg ?? $parcel->theoretical_weight_kg), 3), '0');

            $note = $this->shipments->issue(
                (string) $order->id,
                $warehouseId,
                $perLine,
                $wave?->staging_bin_id !== null ? [(string) $wave->staging_bin_id] : [],
                ['packages_count' => $parcels->count(), 'gross_weight_kg' => (float) $totalWeight, 'courier' => $order->shipping_method],
                $userId,
            );

            $tracking = DB::table('delivery_notes')->where('id', $note['id'])->value('tracking_number');

            foreach ($parcels as $parcel) {
                $parcel->update(['delivery_note_id' => $note['id'], 'tracking_number' => $parcel->tracking_number ?? ($tracking !== null ? (string) $tracking : null)]);
                $this->renderLabel($parcel->refresh());
            }

            $locked->update(['status' => PackingSessionStatus::Closed->value, 'closed_at' => Carbon::now(), 'delivery_note_id' => $note['id'], 'delivery_note_number' => $note['number']]);
            $packingList = $this->packingListData($locked->refresh());
            $locked->update(['packing_list_payload' => json_encode($packingList, JSON_THROW_ON_ERROR)]);

            if ($locked->picking_wave_id !== null) {
                PickingWaveOrder::query()->where('picking_wave_id', $locked->picking_wave_id)->where('sales_order_id', $locked->sales_order_id)->update(['status' => WaveOrderStatus::Packed->value]);
                $this->finishWaveIfDone((string) $locked->picking_wave_id);
            }

            return ['session' => $locked->refresh(), 'delivery_note' => $note, 'packing_list' => $packingList, 'next_order' => $locked->picking_wave_id !== null ? $this->nextOrder($locked) : null];
        });
    }

    public function cancelSession(PackingSession $session): PackingSession
    {
        return DB::transaction(function () use ($session): PackingSession {
            $locked = $this->lockOpen($session);
            $parcelIds = ShipmentParcel::query()->where('packing_session_id', $locked->id)->pluck('id');
            ShipmentParcelItem::query()->whereIn('shipment_parcel_id', $parcelIds)->forceDelete();
            ShipmentParcel::query()->where('packing_session_id', $locked->id)->forceDelete();
            $locked->update(['status' => PackingSessionStatus::Cancelled->value, 'closed_at' => Carbon::now()]);

            return $locked->refresh();
        });
    }

    /**
     * The structured packing list of a session (also what the printable document is made from).
     *
     * @return array<string, mixed>
     */
    public function packingListData(PackingSession $session): array
    {
        $order = SalesOrder::query()->with('contact')->findOrFail($session->sales_order_id);
        $parcels = ShipmentParcel::query()->where('packing_session_id', $session->id)->with('items')->orderBy('parcel_number')->get();
        $items = StockItem::query()->whereIn('product_id', $parcels->flatMap(static fn (ShipmentParcel $parcel) => $parcel->items->pluck('product_id'))->filter()->unique()->all())->get()->keyBy('product_id');
        $lots = StockLot::query()->whereIn('id', $parcels->flatMap(static fn (ShipmentParcel $parcel) => $parcel->items->pluck('lot_id'))->filter()->unique()->all())->get()->keyBy('id');
        $descriptions = DB::table('sales_order_items')->whereIn('id', $parcels->flatMap(static fn (ShipmentParcel $parcel) => $parcel->items->pluck('sales_order_line_id'))->unique()->all())->pluck('description', 'id');
        $total = '0';
        $payload = [];

        foreach ($parcels as $parcel) {
            $weight = (string) ($parcel->actual_weight_kg ?? $parcel->theoretical_weight_kg);
            $total = Quantity::add($total, $weight, 3);
            $payload[] = [
                'parcel_id' => $parcel->id,
                'parcel_number' => $parcel->parcel_number,
                'sscc_code' => $parcel->sscc_code,
                'tracking_number' => $parcel->tracking_number,
                'packaging_type_code' => $parcel->packaging_type_code,
                'weight_kg' => $weight,
                'items' => $parcel->items->map(static fn (ShipmentParcelItem $item): array => [
                    'sales_order_line_id' => $item->sales_order_line_id,
                    'sku' => $items->get((string) $item->product_id)?->sku,
                    'description' => $descriptions->get((string) $item->sales_order_line_id) ?? $items->get((string) $item->product_id)?->name,
                    'lot_number' => $item->lot_id !== null ? $lots->get((string) $item->lot_id)?->lot_number : null,
                    'quantity' => (string) $item->quantity,
                ])->values()->all(),
            ];
        }

        return [
            'order_number' => $order->order_number,
            'customer' => $this->customerName($order),
            'address_lines' => $this->addressLines($order->shipping_address),
            'delivery_note_number' => $session->delivery_note_number,
            'parcel_count' => $parcels->count(),
            'total_weight_kg' => $total,
            'parcels' => $payload,
        ];
    }

    /**
     * The data one carrier label is printed from.
     *
     * @return array<string, mixed>
     */
    public function labelData(ShipmentParcel $parcel): array
    {
        $session = PackingSession::query()->findOrFail($parcel->packing_session_id);
        $order = SalesOrder::query()->with('contact')->findOrFail($parcel->sales_order_id);
        $wave = $session->picking_wave_id !== null ? PickingWave::query()->find($session->picking_wave_id) : null;

        return [
            'sender' => (string) config('app.name'),
            'recipient' => $this->customerName($order),
            'address_lines' => $this->addressLines($order->shipping_address),
            'order_number' => (string) $order->order_number,
            'wave_number' => $wave?->wave_number,
            'parcel_number' => $parcel->parcel_number,
            'parcel_count' => ShipmentParcel::query()->where('packing_session_id', $session->id)->count(),
            'weight_kg' => (string) ($parcel->actual_weight_kg ?? $parcel->theoretical_weight_kg),
            'sscc' => (string) $parcel->sscc_code,
            'tracking' => $parcel->tracking_number,
        ];
    }

    /**
     * The label of a parcel in a format: raw ZPL text, or the PDF bytes.
     */
    public function label(ShipmentParcel $parcel, string $format): string
    {
        if ($parcel->sscc_code === null) {
            throw new BusinessRuleException(__('wms_picking.errors.parcel_not_closed'));
        }

        $data = $this->labelData($parcel);

        return strtoupper($format) === 'PDF'
            ? $this->documents->pdf($this->documents->labelHtml($data), true)
            : $this->documents->labelZpl($data);
    }

    /**
     * Stores the label payload of the parcel in its format (ZPL text, or the PDF in base64).
     */
    private function renderLabel(ShipmentParcel $parcel): void
    {
        $format = $parcel->carrier_label_format ?? 'ZPL';
        $payload = $this->label($parcel, $format);
        $parcel->update(['carrier_label_payload' => $format === 'PDF' ? base64_encode($payload) : $payload]);
    }

    /**
     * Resolves a barcode to the wave order (when the order is in a wave) and the sales order.
     *
     * @return array{0: string, 1: PickingWaveOrder|null, 2: SalesOrder, 3: PickingWave|null}
     */
    private function resolve(string $tenantId, string $barcode): array
    {
        $code = mb_strtolower($barcode);

        if ($code === '') {
            throw new BusinessRuleException(__('wms_picking.errors.barcode_unknown'));
        }

        $slot = PickingCartSlot::query()->where('tenant_id', $tenantId)->where(static fn ($query) => $query->whereRaw('LOWER(barcode) = ?', [$code])->orWhereRaw('LOWER(slot_code) = ?', [$code]))->whereNotNull('current_wave_order_id')->first();

        if ($slot !== null) {
            return $this->fromWaveOrder('slot', PickingWaveOrder::query()->findOrFail($slot->current_wave_order_id));
        }

        $tote = PickingWaveOrder::query()->where('tenant_id', $tenantId)->whereRaw('LOWER(tote_barcode) = ?', [$code])->whereHas('wave', static fn ($wave) => $wave->whereIn('status', WaveConsolidationService::ActiveWaveStatuses))->first();

        if ($tote !== null) {
            return $this->fromWaveOrder('tote', $tote);
        }

        $wave = PickingWave::query()->where('tenant_id', $tenantId)->whereRaw('LOWER(wave_number) = ?', [$code])->first();

        if ($wave !== null) {
            $next = PickingWaveOrder::query()->where('picking_wave_id', $wave->id)->whereIn('status', [WaveOrderStatus::Picked->value, WaveOrderStatus::Staged->value, WaveOrderStatus::ShortPicked->value])->orderBy('sequence_no')->get()->first(fn (PickingWaveOrder $waveOrder): bool => $this->pickedUnits($waveOrder) !== '0.0000');

            if ($next === null) {
                throw new BusinessRuleException(__('wms_picking.errors.wave_nothing_to_pack'));
            }

            return $this->fromWaveOrder('wave', $next);
        }

        $order = SalesOrder::query()->where('tenant_id', $tenantId)->whereRaw('LOWER(order_number) = ?', [$code])->first();

        if ($order === null) {
            throw new BusinessRuleException(__('wms_picking.errors.barcode_unknown'));
        }

        $inWave = PickingWaveOrder::query()->where('tenant_id', $tenantId)->where('sales_order_id', $order->id)->whereHas('wave', static fn ($query) => $query->whereIn('status', WaveConsolidationService::ActiveWaveStatuses))->latest('created_at')->first();

        return $inWave !== null ? $this->fromWaveOrder('order', $inWave) : ['order', null, $order, null];
    }

    /**
     * @return array{0: string, 1: PickingWaveOrder, 2: SalesOrder, 3: PickingWave}
     */
    private function fromWaveOrder(string $via, PickingWaveOrder $waveOrder): array
    {
        return [$via, $waveOrder, SalesOrder::query()->findOrFail($waveOrder->sales_order_id), PickingWave::query()->findOrFail($waveOrder->picking_wave_id)];
    }

    private function assertPackable(PickingWaveOrder $waveOrder): void
    {
        if ($waveOrder->status === WaveOrderStatus::Packed->value) {
            throw new BusinessRuleException(__('wms_picking.errors.order_already_packed'));
        }

        if (! in_array($waveOrder->status, [WaveOrderStatus::Picked->value, WaveOrderStatus::Staged->value, WaveOrderStatus::ShortPicked->value], true)) {
            throw new BusinessRuleException(__('wms_picking.errors.order_not_picked'));
        }

        if ($this->pickedUnits($waveOrder) === '0.0000') {
            throw new BusinessRuleException(__('wms_picking.errors.nothing_picked'));
        }
    }

    private function pickedUnits(PickingWaveOrder $waveOrder): string
    {
        $direct = (string) PickingTaskLine::query()->where('picking_wave_id', $waveOrder->picking_wave_id)->where('sales_order_id', $waveOrder->sales_order_id)->sum('quantity_picked');
        $shared = (string) PickingTaskLineAllocation::query()->where('picking_wave_order_id', $waveOrder->id)->sum('quantity_picked');

        return Quantity::add($direct, $shared);
    }

    /**
     * The order lines with what was picked, packed and what is left to pack.
     *
     * @return array<string, array<string, mixed>>
     */
    private function lines(PackingSession $session): array
    {
        $order = $session->relationLoaded('salesOrder') ? $session->salesOrder : SalesOrder::query()->findOrFail($session->sales_order_id);
        $items = $order->items ?? $order->items()->get();
        $stockItems = StockItem::query()->whereIn('product_id', $items->pluck('product_id')->filter()->all())->get()->keyBy('product_id');
        $picked = $this->pickedByLine($session);
        $packed = $session->exists
            ? ShipmentParcelItem::query()->whereIn('shipment_parcel_id', ShipmentParcel::query()->where('packing_session_id', $session->id)->select('id'))->selectRaw('sales_order_line_id, SUM(quantity) as packed')->groupBy('sales_order_line_id')->pluck('packed', 'sales_order_line_id')->all()
            : [];
        $lines = [];

        foreach ($items as $item) {
            $stockItem = $stockItems->get((string) $item->product_id);
            $open = Quantity::max('0', Quantity::sub(Quantity::sub((string) $item->quantity, (string) $item->quantity_delivered), (string) $item->quantity_cancelled));
            $available = $session->picking_wave_id !== null ? Quantity::of($picked[(string) $item->id] ?? '0') : $open;

            if (! Quantity::isPositive($available) || $stockItem === null) {
                continue;
            }

            $lines[(string) $item->id] = [
                'sales_order_line_id' => (string) $item->id,
                'product_id' => (string) $item->product_id,
                'stock_item_id' => (string) $stockItem->id,
                'sku' => (string) $stockItem->sku,
                'description' => (string) $item->description,
                'barcode' => $stockItem->barcode_ean13 ?? $stockItem->barcode_custom,
                'ordered' => Quantity::of((string) $item->quantity),
                'picked' => $available,
                'packed' => Quantity::of((string) ($packed[(string) $item->id] ?? '0')),
                'remaining' => Quantity::max('0', Quantity::sub($available, (string) ($packed[(string) $item->id] ?? '0'))),
                'unit_weight_kg' => Quantity::of((string) ($stockItem->weight_kg ?? $stockItem->net_weight_kg ?? 0), 3),
            ];
        }

        return $lines;
    }

    /**
     * Units picked for the order in its wave, by sales order line.
     *
     * @return array<string, string>
     */
    private function pickedByLine(PackingSession $session): array
    {
        if ($session->picking_wave_id === null) {
            return [];
        }

        $picked = [];

        foreach (PickingTaskLine::query()->where('picking_wave_id', $session->picking_wave_id)->where('sales_order_id', $session->sales_order_id)->get(['sales_order_item_id', 'quantity_picked']) as $line) {
            $picked[(string) $line->sales_order_item_id] = Quantity::add($picked[(string) $line->sales_order_item_id] ?? '0', (string) $line->quantity_picked);
        }

        foreach (PickingTaskLineAllocation::query()->where('sales_order_id', $session->sales_order_id)->whereIn('picking_task_line_id', PickingTaskLine::query()->where('picking_wave_id', $session->picking_wave_id)->select('id'))->get(['sales_order_line_id', 'quantity_picked']) as $allocation) {
            $picked[(string) $allocation->sales_order_line_id] = Quantity::add($picked[(string) $allocation->sales_order_line_id] ?? '0', (string) $allocation->quantity_picked);
        }

        return $picked;
    }

    /**
     * @param  list<array{sales_order_line_id: string, quantity: string|float|int, lot_id?: string|null}>  $items
     */
    private function replaceItems(ShipmentParcel $parcel, PackingSession $session, array $items): void
    {
        $lines = $this->lines($session);
        $others = ShipmentParcelItem::query()
            ->whereIn('shipment_parcel_id', ShipmentParcel::query()->where('packing_session_id', $session->id)->where('id', '!=', $parcel->id)->select('id'))
            ->selectRaw('sales_order_line_id, SUM(quantity) as packed')->groupBy('sales_order_line_id')->pluck('packed', 'sales_order_line_id')->all();
        $requested = [];

        foreach ($items as $item) {
            $lineId = (string) $item['sales_order_line_id'];
            $quantity = Quantity::of((string) $item['quantity']);

            if (! isset($lines[$lineId])) {
                throw new BusinessRuleException(__('wms_picking.errors.line_not_packable'));
            }

            if (! Quantity::isPositive($quantity)) {
                throw new BusinessRuleException(__('wms_picking.errors.quantity_positive'));
            }

            $requested[$lineId] = Quantity::add($requested[$lineId] ?? '0', $quantity);
        }

        foreach ($requested as $lineId => $quantity) {
            $room = Quantity::sub($lines[$lineId]['picked'], (string) ($others[$lineId] ?? '0'));

            if (Quantity::compare($quantity, $room) > 0) {
                throw new BusinessRuleException(__('wms_picking.errors.over_packed', ['sku' => $lines[$lineId]['sku'], 'available' => $room]));
            }
        }

        ShipmentParcelItem::query()->where('shipment_parcel_id', $parcel->id)->forceDelete();

        foreach ($items as $item) {
            ShipmentParcelItem::create([
                'tenant_id' => $parcel->tenant_id,
                'shipment_parcel_id' => $parcel->id,
                'sales_order_line_id' => $item['sales_order_line_id'],
                'product_id' => $lines[(string) $item['sales_order_line_id']]['product_id'],
                'lot_id' => $item['lot_id'] ?? null,
                'quantity' => Quantity::of((string) $item['quantity']),
            ]);
        }
    }

    /**
     * Theoretical weight: the unit weights of the content plus the tare of the packaging.
     */
    private function refreshTheoreticalWeight(ShipmentParcel $parcel): void
    {
        $session = PackingSession::query()->findOrFail($parcel->packing_session_id);
        $lines = $this->lines($session);
        $type = $parcel->packaging_type_code !== null ? $this->packaging->find((string) $parcel->tenant_id, (string) $parcel->packaging_type_code) : null;
        $weight = Quantity::of((string) ($type['tare_kg'] ?? 0), 3);

        foreach (ShipmentParcelItem::query()->where('shipment_parcel_id', $parcel->id)->get() as $item) {
            $unit = $lines[(string) $item->sales_order_line_id]['unit_weight_kg'] ?? '0';
            $weight = Quantity::add($weight, Quantity::mul((string) $item->quantity, $unit, 3), 3);
        }

        $parcel->update(['theoretical_weight_kg' => $weight]);

        if ($parcel->weight_source === WeightSource::Theoretical->value && $parcel->status === ShipmentParcel::Open) {
            $parcel->update(['actual_weight_kg' => null]);
        }
    }

    private function nextSscc(string $tenantId): string
    {
        TransactionLock::acquire("wms:sscc:{$tenantId}");
        $serial = ShipmentParcel::withTrashed()->where('tenant_id', $tenantId)->whereNotNull('sscc_code')->count() + 1;

        return Gs1::sscc((string) config('wms_picking.sscc_company_prefix', '0000000'), $serial);
    }

    private function finishWaveIfDone(string $waveId): void
    {
        $wave = PickingWave::query()->whereKey($waveId)->lockForUpdate()->firstOrFail();
        $pending = PickingWaveOrder::query()->where('picking_wave_id', $waveId)->where('status', '!=', WaveOrderStatus::Packed->value)->get()
            ->filter(fn (PickingWaveOrder $order): bool => $order->status !== WaveOrderStatus::ShortPicked->value || $this->pickedUnits($order) !== '0.0000');

        if ($pending->isEmpty()) {
            $wave->update(['status' => WaveStatus::Completed->value, 'completed_at' => Carbon::now()]);

            if ($wave->cart_id !== null) {
                PickingCartSlot::query()->where('picking_cart_id', $wave->cart_id)->update(['current_wave_order_id' => null]);
                DB::table('picking_carts')->where('id', $wave->cart_id)->where('status', 'in_use')->update(['status' => 'available']);
            }

            return;
        }

        if (in_array($wave->status, [WaveStatus::Picked->value, WaveStatus::PartiallyPicked->value], true)) {
            $wave->update(['status' => WaveStatus::Packing->value]);
        }
    }

    /**
     * The next order of the wave waiting to be packed.
     *
     * @return array<string, mixed>|null
     */
    private function nextOrder(PackingSession $session): ?array
    {
        $next = PickingWaveOrder::query()
            ->where('picking_wave_id', $session->picking_wave_id)
            ->where('sales_order_id', '!=', $session->sales_order_id)
            ->whereIn('status', [WaveOrderStatus::Picked->value, WaveOrderStatus::Staged->value, WaveOrderStatus::ShortPicked->value])
            ->with('salesOrder:id,order_number')
            ->orderBy('sequence_no')
            ->get()
            ->first(fn (PickingWaveOrder $order): bool => $this->pickedUnits($order) !== '0.0000');

        return $next === null ? null : [
            'wave_order_id' => (string) $next->id,
            'sales_order_id' => (string) $next->sales_order_id,
            'order_number' => (string) $next->salesOrder?->order_number,
            'tote_barcode' => $next->tote_barcode,
            'cart_slot_code' => $next->cart_slot_code,
        ];
    }

    private function lockOpen(PackingSession $session): PackingSession
    {
        /** @var PackingSession $locked */
        $locked = PackingSession::query()->whereKey($session->id)->lockForUpdate()->firstOrFail();

        if (! in_array($locked->status, [PackingSessionStatus::Open->value, PackingSessionStatus::Weighing->value], true)) {
            throw new BusinessRuleException(__('wms_picking.errors.session_closed'));
        }

        return $locked;
    }

    private function lockOpenParcel(ShipmentParcel $parcel): ShipmentParcel
    {
        /** @var ShipmentParcel $locked */
        $locked = ShipmentParcel::query()->whereKey($parcel->id)->lockForUpdate()->firstOrFail();
        $this->lockOpen(PackingSession::query()->findOrFail($locked->packing_session_id));

        if ($locked->status !== ShipmentParcel::Open) {
            throw new BusinessRuleException(__('wms_picking.errors.parcel_closed'));
        }

        return $locked;
    }

    private function customerName(SalesOrder $order): string
    {
        $contact = $order->contact;

        return $contact === null ? '' : (string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name));
    }

    /**
     * @return list<string>
     */
    private function addressLines(?string $address): array
    {
        if ($address === null || trim($address) === '') {
            return [];
        }

        $decoded = json_decode($address, true);
        $values = is_array($decoded) ? array_values(array_filter(array_map(static fn (mixed $value): string => is_scalar($value) ? trim((string) $value) : '', $decoded))) : preg_split('/\R/', $address);

        return array_values(array_filter(array_map('trim', (array) $values), static fn (string $line): bool => $line !== ''));
    }
}
