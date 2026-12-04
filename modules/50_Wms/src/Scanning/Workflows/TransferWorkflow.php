<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use Illuminate\Support\Str;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\StockAllocationPlanner;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Contracts\TransferScanGateway;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;
use Modules\Wms\Scanning\Support\TransferLineMatcher;

/**
 * Transfer: three legs, one flow.
 *
 *  - move: scan the source bin, the item (with lot / serial) and its quantity, then the destination bin. Stock moves between two
 *    bins of the same or another warehouse at once.
 *  - ship: scan the transfer order, the source bin, every item of its lines, then the in-transit bin of the destination
 *    warehouse. Posting ships the order (the goods leave the source and wait in transit) once every line is fully scanned.
 *  - receive: scan the transfer order, the items that arrived (and the damaged units) and the destination bin. Posting receives
 *    them from transit; `final` turns whatever did not arrive into a shortage for a manager to resolve.
 *
 * The orders and the stock are reached through {@see TransferScanGateway}. Every check of `verify` is repeated by `commit`.
 */
final class TransferWorkflow extends AbstractWorkflow
{
    public const array LEGS = ['move', 'ship', 'receive'];

    public function __construct(
        ScanDecoder $decoder,
        ScanResolver $resolver,
        private readonly TransferScanGateway $transfers,
        private readonly TransferLineMatcher $matcher,
    ) {
        parent::__construct($decoder, $resolver);
    }

    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        return $this->verified(function () use ($payload, $scan, $resolution): ScanOutcome {
            $leg = $this->leg($payload);

            return match ((string) ($payload['step'] ?? ($leg === 'move' ? 'source' : 'order'))) {
                'order' => $this->verifyOrder($leg, $scan),
                'source' => $this->verifySource($leg, $payload, $scan),
                'destination' => $this->verifyDestination($leg, $payload, $scan),
                default => $this->verifyItem($leg, $payload, $scan, $resolution),
            };
        });
    }

    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        return match ($this->leg($payload)) {
            'move' => $this->commitMove($payload, $userId),
            'ship' => $this->commitShip($payload, $userId),
            default => $this->commitReceive($payload, $userId),
        };
    }

    /**
     * @param  array<string, mixed>  $payload
     *
     * @throws ScanRuleViolation
     */
    private function leg(array $payload): string
    {
        $leg = (string) ($payload['leg'] ?? (empty($payload['transfer_order_id']) ? 'move' : ''));

        if (! in_array($leg, self::LEGS, true)) {
            throw ScanRuleViolation::because('transfer_leg_invalid');
        }

        return $leg;
    }

    private function verifyOrder(string $leg, DecodedScan $scan): ScanOutcome
    {
        if ($leg === 'move') {
            throw ScanRuleViolation::because('transfer_leg_invalid');
        }

        $order = $this->transfers->findOrder($scan->normalized);

        if ($order === null) {
            throw ScanRuleViolation::because('transfer_order_not_found', ['code' => $scan->normalized]);
        }

        $this->assertLeg($leg, $order);

        return new ScanOutcome(
            ScanFeedback::success('transfer_order_ok', $leg === 'ship' ? 'source' : 'item', ['number' => (string) $order['transfer_number'], 'status' => (string) $order['status']]),
            ['order' => $order, 'leg' => $leg],
        );
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function verifySource(string $leg, array $payload, DecodedScan $scan): ScanOutcome
    {
        if ($leg === 'receive') {
            throw ScanRuleViolation::because('transfer_leg_invalid');
        }

        $bin = $this->bin($scan->attribute('location') ?? $scan->normalized);

        if ($leg === 'ship') {
            $order = $this->order($payload);
            $this->assertLeg($leg, $order);

            if ($this->warehouseOf($bin) !== (string) $order['source_warehouse_id']) {
                throw ScanRuleViolation::because('transfer_wrong_source_warehouse', ['code' => (string) $bin->code]);
            }
        }

        return new ScanOutcome(ScanFeedback::success('transfer_source_ok', 'item', ['code' => (string) $bin->code]), ['bin' => $this->binPayload($bin)]);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    private function verifyItem(string $leg, array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        $warnings = $this->warnings($leg, $resolution);

        if ($leg === 'ship' && in_array('lot_quarantined', $warnings, true)) {
            throw ScanRuleViolation::because('lot_quarantined', [], ['expiry' => $resolution['expiry']]);
        }

        $entry = $this->entry($leg, $payload, $scan, $resolution);
        $sku = (string) $resolution['item']['sku'];

        if ($leg === 'move') {
            $source = $this->bin((string) ($payload['source_bin_code'] ?? ''), 'source_incomplete');
            $this->assertStock($source, $entry, $resolution);

            return $this->passed('transfer_item_ok', $warnings, 'destination', ['sku' => $sku, 'scanned' => $entry['quantity'], 'total' => $entry['quantity']], ['item' => $resolution['item'], 'entry' => $entry, 'complete' => true]);
        }

        $order = $this->order($payload);
        $this->assertLeg($leg, $order);

        // The order's own rules come first (wrong item, wrong lot, too many units), then the stock of the source bin.
        $allocations = $this->matcher->allocate($order['lines'], [...$this->scannedLines($payload), $entry], $leg);

        if ($leg === 'ship' && ! empty($payload['source_bin_code'])) {
            $this->assertStock($this->bin((string) $payload['source_bin_code']), $entry, $resolution);
        }

        $progress = $this->matcher->progress($order['lines'], $allocations, $leg, $entry['stock_item_id']);
        $complete = $this->matcher->open($order['lines'], $allocations, $leg) === [];

        return $this->passed('transfer_item_ok', $warnings, $complete || $leg === 'receive' ? 'destination' : 'item', ['sku' => $sku] + $progress, [
            'item' => $resolution['item'],
            'entry' => $entry,
            'allocations' => $allocations,
            'progress' => $progress,
            'complete' => $complete,
        ]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function verifyDestination(string $leg, array $payload, DecodedScan $scan): ScanOutcome
    {
        $bin = $this->bin($scan->attribute('location') ?? $scan->normalized);
        $this->assertDestination($leg, $payload, $bin);

        return new ScanOutcome(ScanFeedback::success('destination_ok', null, ['code' => (string) $bin->code]), ['bin' => $this->binPayload($bin)]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function commitMove(array $payload, string $userId): ScanOutcome
    {
        [$scan, $resolution] = $this->read((string) ($payload['scan'] ?? ''));
        $warnings = $this->warnings('move', $resolution);
        $entry = $this->entry('move', $payload, $scan, $resolution);
        $source = $this->bin((string) ($payload['source_bin_code'] ?? ''), 'source_incomplete');
        $destination = $this->bin((string) ($payload['destination_bin_code'] ?? ''), 'source_incomplete');
        $this->assertDestination('move', $payload, $destination);
        $this->assertStock($source, $entry, $resolution);

        $movementId = $this->transfers->move(
            (string) ($payload['client_event_uuid'] ?? Str::uuid7()),
            $entry['stock_item_id'],
            $entry['lot_id'],
            $resolution['serial']['id'] ?? null,
            (string) $source->id,
            (string) $destination->id,
            $entry['quantity'],
            $userId,
        );

        return $this->passed('transfer_moved', $warnings, null, ['quantity' => $entry['quantity'], 'sku' => (string) $resolution['item']['sku'], 'code' => (string) $destination->code], [
            'movement_id' => $movementId,
            'destination_bin_id' => (string) $destination->id,
        ]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function commitShip(array $payload, string $userId): ScanOutcome
    {
        $order = $this->order($payload);
        $this->assertLeg('ship', $order);

        if (! empty($payload['destination_bin_code'])) {
            $this->assertDestination('ship', $payload, $this->bin((string) $payload['destination_bin_code']));
        }

        $scanned = $this->scannedLines($payload);

        if ($scanned === []) {
            throw ScanRuleViolation::because('transfer_lines_required');
        }

        $allocations = $this->matcher->allocate($order['lines'], $scanned, 'ship');
        $open = $this->matcher->open($order['lines'], $allocations, 'ship');

        if ($open !== [] && empty($payload['allow_override'])) {
            throw ScanRuleViolation::because('transfer_incomplete', ['missing' => (string) count($open)], ['open_line_ids' => $open]);
        }

        $shipped = $this->transfers->ship((string) $order['id'], $userId);

        return new ScanOutcome(ScanFeedback::success('transfer_shipped', null, ['number' => (string) $shipped['transfer_number']]), ['order' => $shipped]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function commitReceive(array $payload, string $userId): ScanOutcome
    {
        $order = $this->order($payload);
        $this->assertLeg('receive', $order);
        $destination = $this->bin((string) ($payload['destination_bin_code'] ?? ''), 'source_incomplete');
        $this->assertDestination('receive', $payload, $destination);
        $scanned = $this->scannedLines($payload);

        if ($scanned === []) {
            throw ScanRuleViolation::because('transfer_lines_required');
        }

        $receipts = array_map(static fn (array $allocation): array => $allocation + ['destination_bin_id' => (string) $destination->id], $this->matcher->allocate($order['lines'], $scanned, 'receive'));
        $received = $this->transfers->receive((string) $order['id'], $receipts, $userId, ! empty($payload['final']));
        $outstanding = '0';

        foreach ($received['lines'] as $line) {
            $outstanding = Quantity::add($outstanding, Quantity::max('0', (string) $line['outstanding']));
        }

        $number = (string) $received['transfer_number'];

        return match (true) {
            $received['status'] === 'discrepancy_pending' => new ScanOutcome(ScanFeedback::warning('transfer_discrepancy', null, ['number' => $number]), ['order' => $received]),
            $received['status'] === 'partially_received' => new ScanOutcome(ScanFeedback::success('transfer_received_partial', 'item', ['number' => $number, 'outstanding' => Quantity::of($outstanding)]), ['order' => $received]),
            default => new ScanOutcome(ScanFeedback::success('transfer_received', null, ['number' => $number]), ['order' => $received]),
        };
    }

    /**
     * The warnings of a scanned item. A move may carry expired or quarantined goods (to a scrap or quarantine bin), so it only
     * needs a known item; the order legs apply the usual expiry and lot rules.
     *
     * @param  array<string, mixed>  $resolution
     * @return list<string>
     *
     * @throws ScanRuleViolation
     */
    private function warnings(string $leg, array $resolution): array
    {
        if ($leg !== 'move') {
            return $this->assertItemUsable($resolution);
        }

        if ($resolution['item'] === null) {
            throw ScanRuleViolation::because('unknown_item');
        }

        return $resolution['expiry']['status'] === 'near_expiry' ? ['near_expiry'] : [];
    }

    /**
     * The order of the flow, refused when the terminal has not scanned one or it is gone.
     *
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     *
     * @throws ScanRuleViolation
     */
    private function order(array $payload): array
    {
        $order = empty($payload['transfer_order_id']) ? null : $this->transfers->order((string) $payload['transfer_order_id']);

        if ($order === null) {
            throw ScanRuleViolation::because('transfer_order_required');
        }

        return $order;
    }

    /**
     * @param  array<string, mixed>  $order
     *
     * @throws ScanRuleViolation
     */
    private function assertLeg(string $leg, array $order): void
    {
        if ($leg === 'ship' && $order['status'] !== 'approved') {
            throw ScanRuleViolation::because('transfer_not_shippable', ['number' => (string) $order['transfer_number'], 'status' => (string) $order['status']]);
        }

        if ($leg === 'receive' && ! in_array($order['status'], ['in_transit', 'partially_received'], true)) {
            throw ScanRuleViolation::because('transfer_not_receivable', ['number' => (string) $order['transfer_number'], 'status' => (string) $order['status']]);
        }
    }

    /**
     * The destination bin must suit the leg: another bin for a move, the in-transit bin of the destination warehouse for a
     * shipment, a receiving bin (not transit, quarantine or scrap) of the destination warehouse for a receipt.
     *
     * @param  array<string, mixed>  $payload
     *
     * @throws ScanRuleViolation
     */
    private function assertDestination(string $leg, array $payload, WarehouseBin $bin): void
    {
        if ($leg === 'move') {
            $source = $this->bin((string) ($payload['source_bin_code'] ?? ''), 'source_incomplete');

            if ((string) $source->id === (string) $bin->id) {
                throw ScanRuleViolation::because('same_bin');
            }

            return;
        }

        $order = $this->order($payload);
        $zoneType = (string) $bin->rack?->aisle?->zone?->zone_type;

        if ($leg === 'ship') {
            $isTransit = $bin->bin_type === 'transit' || $zoneType === 'transit';

            if (! $isTransit || $this->warehouseOf($bin) !== (string) $order['destination_warehouse_id']) {
                throw ScanRuleViolation::because('transfer_not_transit_bin', ['code' => (string) $bin->code]);
            }

            return;
        }

        if ($this->warehouseOf($bin) !== (string) $order['destination_warehouse_id'] || in_array($zoneType, StockAllocationPlanner::BLOCKED_ZONE_TYPES, true)) {
            throw ScanRuleViolation::because('transfer_wrong_destination', ['code' => (string) $bin->code]);
        }
    }

    /**
     * The scanned item as a line entry, after the quantity, lot and serial rules.
     *
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     * @return array{stock_item_id: string, lot_id: ?string, quantity: string, damaged_qty: string}
     *
     * @throws ScanRuleViolation
     */
    private function entry(string $leg, array $payload, DecodedScan $scan, array $resolution): array
    {
        $item = $resolution['item'];
        $quantity = $this->quantity($payload, $scan);
        $damaged = $leg === 'receive' ? Quantity::of((string) ($payload['damaged_qty'] ?? '0')) : '0';

        if (! Quantity::isPositive(Quantity::add($quantity, $damaged)) || Quantity::isNegative($damaged)) {
            throw ScanRuleViolation::because('quantity_invalid');
        }

        $lotId = $payload['lot_id'] ?? $resolution['lot']['id'] ?? null;

        if ($item['tracking_type'] === 'lot' && $leg === 'move' && $lotId === null) {
            throw ScanRuleViolation::because('lot_required', ['sku' => (string) $item['sku']]);
        }

        if ($item['tracking_type'] === 'serial') {
            if ($leg === 'move' && $resolution['serial'] === null) {
                throw ScanRuleViolation::because('serial_required', ['sku' => (string) $item['sku']]);
            }

            if (Quantity::compare(Quantity::add($quantity, $damaged), '1') > 0) {
                throw ScanRuleViolation::because('serial_quantity', ['sku' => (string) $item['sku']]);
            }
        }

        return [
            'stock_item_id' => (string) $item['id'],
            'lot_id' => $lotId !== null ? (string) $lotId : null,
            'quantity' => Quantity::of($quantity),
            'damaged_qty' => $damaged,
        ];
    }

    /**
     * The source bin must hold the quantity (of the lot, when the scan names one), and a scanned serial number must be in it.
     *
     * @param  array{stock_item_id: string, lot_id: ?string, quantity: string, damaged_qty: string}  $entry
     * @param  array<string, mixed>  $resolution
     *
     * @throws ScanRuleViolation
     */
    private function assertStock(WarehouseBin $source, array $entry, array $resolution): void
    {
        $serial = $resolution['serial'] ?? null;

        if ($serial !== null && (string) ($serial['warehouse_bin_id'] ?? '') !== (string) $source->id) {
            throw ScanRuleViolation::because('serial_unavailable', ['serial' => (string) $serial['serial_number']]);
        }

        $onHand = (string) StockQuant::query()
            ->where('warehouse_bin_id', $source->id)
            ->where('stock_item_id', $entry['stock_item_id'])
            ->when($entry['lot_id'] !== null, static fn ($query) => $query->where('lot_id', $entry['lot_id']))
            ->sum('quantity_on_hand');

        if (Quantity::compare($onHand, $entry['quantity']) < 0) {
            throw ScanRuleViolation::because('not_enough_stock', ['available' => Quantity::of($onHand), 'quantity' => $entry['quantity']]);
        }
    }

    /**
     * The items scanned so far in the order flows, as line entries.
     *
     * @param  array<string, mixed>  $payload
     * @return list<array{stock_item_id: string, lot_id: ?string, quantity: string, damaged_qty: string}>
     */
    private function scannedLines(array $payload): array
    {
        $entries = [];

        foreach ((array) ($payload['lines'] ?? []) as $line) {
            if (! is_array($line) || empty($line['stock_item_id'])) {
                continue;
            }

            $entries[] = [
                'stock_item_id' => (string) $line['stock_item_id'],
                'lot_id' => isset($line['lot_id']) && $line['lot_id'] !== '' ? (string) $line['lot_id'] : null,
                'quantity' => Quantity::of((string) ($line['quantity'] ?? '0')),
                'damaged_qty' => Quantity::of((string) ($line['damaged_qty'] ?? '0')),
            ];
        }

        return $entries;
    }

    /**
     * A bin by scanned code; a missing code of a step the terminal skipped answers with the given feedback code.
     *
     * @throws ScanRuleViolation
     */
    protected function bin(string $code, string $missing = 'unknown_bin'): WarehouseBin
    {
        if (trim($code) === '' && $missing !== 'unknown_bin') {
            throw ScanRuleViolation::because($missing);
        }

        return parent::bin($code);
    }

    private function warehouseOf(WarehouseBin $bin): string
    {
        return (string) $bin->rack?->aisle?->zone?->warehouse_id;
    }

    /**
     * @return array<string, mixed>
     */
    private function binPayload(WarehouseBin $bin): array
    {
        return [
            'id' => (string) $bin->id,
            'code' => $bin->code,
            'warehouse_id' => $this->warehouseOf($bin),
            'zone_type' => $bin->rack?->aisle?->zone?->zone_type,
            'bin_type' => $bin->bin_type,
        ];
    }
}
