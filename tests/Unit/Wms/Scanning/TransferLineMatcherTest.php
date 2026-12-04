<?php

declare(strict_types=1);

use Modules\Wms\Scanning\Support\ScanRuleViolation;
use Modules\Wms\Scanning\Support\TransferLineMatcher;

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function matcherLine(string $id, string $quantity, array $overrides = []): array
{
    return [
        'id' => $id, 'stock_item_id' => 'item-1', 'sku' => 'SKU-1', 'lot_id' => null, 'lot_number' => null,
        'quantity' => $quantity, 'quantity_shipped' => '0.0000', 'quantity_received' => '0.0000', 'quantity_damaged' => '0.0000', 'outstanding' => '0.0000',
        ...$overrides,
    ];
}

function matcherRefusal(callable $run): string
{
    try {
        $run();
    } catch (ScanRuleViolation $violation) {
        return $violation->feedback->code;
    }

    return 'accepted';
}

test('a line can take what is not shipped yet when shipping and what is in transit when receiving', function (): void {
    $lines = [matcherLine('l-1', '10', ['quantity_shipped' => '10', 'outstanding' => '6'])];
    $matcher = new TransferLineMatcher;

    expect($matcher->capacity($lines, 'ship'))->toBe(['l-1' => '0.0000'])
        ->and($matcher->capacity($lines, 'receive'))->toBe(['l-1' => '6.0000']);
});

test('a scanned item is spread over the lines of its item in order', function (): void {
    $lines = [matcherLine('l-1', '4'), matcherLine('l-2', '6')];

    $allocations = (new TransferLineMatcher)->allocate($lines, [
        ['stock_item_id' => 'item-1', 'quantity' => '7'],
    ], 'ship');

    expect($allocations)->toBe([
        ['line_id' => 'l-1', 'quantity' => '4.0000', 'damaged_qty' => '0.0000'],
        ['line_id' => 'l-2', 'quantity' => '3.0000', 'damaged_qty' => '0.0000'],
    ]);
});

test('scans of the same item add up across entries and never pass the open quantity', function (): void {
    $lines = [matcherLine('l-1', '5')];
    $matcher = new TransferLineMatcher;
    $scanned = [['stock_item_id' => 'item-1', 'quantity' => '2'], ['stock_item_id' => 'item-1', 'quantity' => '3']];

    expect($matcher->allocate($lines, $scanned, 'ship')[0]['quantity'])->toBe('5.0000')
        ->and(matcherRefusal(fn () => $matcher->allocate($lines, [...$scanned, ['stock_item_id' => 'item-1', 'quantity' => '1']], 'ship')))->toBe('transfer_over_quantity');
});

test('an item that is not on the order is refused', function (): void {
    $matcher = new TransferLineMatcher;

    expect(matcherRefusal(fn () => $matcher->allocate([matcherLine('l-1', '5')], [['stock_item_id' => 'other', 'quantity' => '1']], 'ship')))->toBe('transfer_wrong_item');
});

test('a line that names a lot takes only that lot, a line without a lot takes any', function (): void {
    $matcher = new TransferLineMatcher;
    $named = [matcherLine('l-1', '5', ['lot_id' => 'lot-a', 'lot_number' => 'A'])];
    $open = [matcherLine('l-1', '5')];

    expect(matcherRefusal(fn () => $matcher->allocate($named, [['stock_item_id' => 'item-1', 'lot_id' => 'lot-b', 'quantity' => '1']], 'ship')))->toBe('wrong_lot')
        ->and($matcher->allocate($named, [['stock_item_id' => 'item-1', 'lot_id' => 'lot-a', 'quantity' => '1']], 'ship')[0]['line_id'])->toBe('l-1')
        ->and($matcher->allocate($named, [['stock_item_id' => 'item-1', 'quantity' => '1']], 'ship')[0]['line_id'])->toBe('l-1')
        ->and($matcher->allocate($open, [['stock_item_id' => 'item-1', 'lot_id' => 'lot-z', 'quantity' => '1']], 'ship')[0]['line_id'])->toBe('l-1');
});

test('a receipt counts the damaged units against the line and splits them from the good ones', function (): void {
    $lines = [matcherLine('l-1', '6', ['quantity_shipped' => '6', 'outstanding' => '6'])];
    $matcher = new TransferLineMatcher;

    expect($matcher->allocate($lines, [['stock_item_id' => 'item-1', 'quantity' => '3', 'damaged_qty' => '1']], 'receive'))
        ->toBe([['line_id' => 'l-1', 'quantity' => '3.0000', 'damaged_qty' => '1.0000']])
        ->and(matcherRefusal(fn () => $matcher->allocate($lines, [['stock_item_id' => 'item-1', 'quantity' => '5', 'damaged_qty' => '2']], 'receive')))->toBe('transfer_over_quantity');
});

test('damaged units are ignored on a shipment', function (): void {
    $allocations = (new TransferLineMatcher)->allocate([matcherLine('l-1', '6')], [['stock_item_id' => 'item-1', 'quantity' => '2', 'damaged_qty' => '4']], 'ship');

    expect($allocations)->toBe([['line_id' => 'l-1', 'quantity' => '2.0000', 'damaged_qty' => '0.0000']]);
});

test('progress and open lines follow the allocations', function (): void {
    $lines = [matcherLine('l-1', '4'), matcherLine('l-2', '6', ['stock_item_id' => 'item-2'])];
    $matcher = new TransferLineMatcher;
    $allocations = $matcher->allocate($lines, [['stock_item_id' => 'item-1', 'quantity' => '4']], 'ship');

    expect($matcher->progress($lines, $allocations, 'ship', 'item-1'))->toBe(['scanned' => '4.0000', 'total' => '4.0000'])
        ->and($matcher->progress($lines, $allocations, 'ship', 'item-2'))->toBe(['scanned' => '0.0000', 'total' => '6.0000'])
        ->and($matcher->open($lines, $allocations, 'ship'))->toBe(['l-2'])
        ->and($matcher->open($lines, [], 'ship'))->toBe(['l-1', 'l-2']);
});
