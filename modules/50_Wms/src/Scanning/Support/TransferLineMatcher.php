<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Support;

use Modules\Inventory\Support\Quantity;
use Modules\Wms\Contracts\TransferScanGateway;

/**
 * Matches the items a terminal scanned against the lines of a transfer order, without touching the database. A scanned entry
 * {stock_item_id, lot_id?, quantity, damaged_qty?} is spread over the lines of its item in the order of the lines: a line that
 * names a lot takes only that lot, a line without a lot takes any. What a line can still take is its open quantity: the part not
 * yet shipped when shipping, the part still in transit when receiving. A scan nobody can take is refused.
 *
 * Order lines are the arrays of {@see TransferScanGateway}.
 */
final class TransferLineMatcher
{
    public const string SHIP = 'ship';

    public const string RECEIVE = 'receive';

    /**
     * What each line can still take.
     *
     * @param  list<array<string, mixed>>  $orderLines
     * @return array<string, string> line id to open quantity
     */
    public function capacity(array $orderLines, string $leg): array
    {
        $capacity = [];

        foreach ($orderLines as $line) {
            $capacity[(string) $line['id']] = $leg === self::SHIP
                ? Quantity::max('0', Quantity::sub((string) $line['quantity'], (string) $line['quantity_shipped']))
                : Quantity::max('0', (string) $line['outstanding']);
        }

        return $capacity;
    }

    /**
     * Spreads the scanned entries over the lines.
     *
     * @param  list<array<string, mixed>>  $orderLines
     * @param  list<array{stock_item_id: string, lot_id?: ?string, quantity: string, damaged_qty?: ?string}>  $scanned
     * @return list<array{line_id: string, quantity: string, damaged_qty: string}> one entry per touched line, in the order of the lines
     *
     * @throws ScanRuleViolation wrong item, wrong lot or more units than the lines can take
     */
    public function allocate(array $orderLines, array $scanned, string $leg): array
    {
        $remaining = $this->capacity($orderLines, $leg);
        $allocations = [];

        foreach ($scanned as $entry) {
            $itemId = (string) $entry['stock_item_id'];
            $lotId = isset($entry['lot_id']) && $entry['lot_id'] !== '' ? (string) $entry['lot_id'] : null;
            $good = Quantity::of($entry['quantity']);
            $damaged = $leg === self::RECEIVE ? Quantity::of($entry['damaged_qty'] ?? '0') : '0';
            $units = Quantity::add($good, $damaged);
            $scannedUnits = $units;

            $sameItem = array_values(array_filter($orderLines, static fn (array $line): bool => (string) $line['stock_item_id'] === $itemId));

            if ($sameItem === []) {
                throw ScanRuleViolation::because('transfer_wrong_item');
            }

            $candidates = array_values(array_filter($sameItem, static fn (array $line): bool => $line['lot_id'] === null || $lotId === null || (string) $line['lot_id'] === $lotId));

            if ($candidates === []) {
                throw ScanRuleViolation::because('wrong_lot', ['lot' => (string) ($sameItem[0]['lot_number'] ?? '')]);
            }

            foreach ($candidates as $line) {
                if (! Quantity::isPositive($units)) {
                    break;
                }

                $lineId = (string) $line['id'];
                $take = Quantity::min($units, $remaining[$lineId]);

                if (! Quantity::isPositive($take)) {
                    continue;
                }

                $takeDamaged = Quantity::min($damaged, $take);
                $takeGood = Quantity::sub($take, $takeDamaged);
                $allocations[$lineId] ??= ['line_id' => $lineId, 'quantity' => '0', 'damaged_qty' => '0'];
                $allocations[$lineId]['quantity'] = Quantity::add($allocations[$lineId]['quantity'], $takeGood);
                $allocations[$lineId]['damaged_qty'] = Quantity::add($allocations[$lineId]['damaged_qty'], $takeDamaged);
                $remaining[$lineId] = Quantity::sub($remaining[$lineId], $take);
                $units = Quantity::sub($units, $take);
                $damaged = Quantity::sub($damaged, $takeDamaged);
            }

            if (Quantity::isPositive($units)) {
                $open = '0';

                foreach ($candidates as $line) {
                    $open = Quantity::add($open, $remaining[(string) $line['id']]);
                }

                throw ScanRuleViolation::because('transfer_over_quantity', ['quantity' => Quantity::of($scannedUnits), 'remaining' => Quantity::of($open)]);
            }
        }

        $ordered = [];

        foreach ($orderLines as $line) {
            if (isset($allocations[(string) $line['id']])) {
                $ordered[] = $allocations[(string) $line['id']];
            }
        }

        return $ordered;
    }

    /**
     * The scanned and the open quantity of the lines of one item.
     *
     * @param  list<array<string, mixed>>  $orderLines
     * @param  list<array{line_id: string, quantity: string, damaged_qty: string}>  $allocations
     * @return array{scanned: string, total: string}
     */
    public function progress(array $orderLines, array $allocations, string $leg, string $itemId): array
    {
        $capacity = $this->capacity($orderLines, $leg);
        $byLine = [];

        foreach ($allocations as $allocation) {
            $byLine[$allocation['line_id']] = Quantity::add($allocation['quantity'], $allocation['damaged_qty']);
        }

        $scanned = '0';
        $total = '0';

        foreach ($orderLines as $line) {
            if ((string) $line['stock_item_id'] !== $itemId) {
                continue;
            }

            $scanned = Quantity::add($scanned, $byLine[(string) $line['id']] ?? '0');
            $total = Quantity::add($total, $capacity[(string) $line['id']]);
        }

        return ['scanned' => Quantity::of($scanned), 'total' => Quantity::of($total)];
    }

    /**
     * The lines that still have units to scan after the allocations.
     *
     * @param  list<array<string, mixed>>  $orderLines
     * @param  list<array{line_id: string, quantity: string, damaged_qty: string}>  $allocations
     * @return list<string> line ids
     */
    public function open(array $orderLines, array $allocations, string $leg): array
    {
        $capacity = $this->capacity($orderLines, $leg);
        $open = [];

        foreach ($allocations as $allocation) {
            $capacity[$allocation['line_id']] = Quantity::sub($capacity[$allocation['line_id']], Quantity::add($allocation['quantity'], $allocation['damaged_qty']));
        }

        foreach ($capacity as $lineId => $quantity) {
            if (Quantity::isPositive($quantity)) {
                $open[] = (string) $lineId;
            }
        }

        return $open;
    }
}
