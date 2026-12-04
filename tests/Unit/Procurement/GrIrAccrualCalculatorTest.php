<?php

declare(strict_types=1);

use Modules\Procurement\DTOs\GrIrOpenItem;
use Modules\Procurement\Services\GrIrAccrualCalculator;

/**
 * @param  array<string, string>  $overrides
 */
function grirItem(array $overrides = []): GrIrOpenItem
{
    $values = $overrides + [
        'line' => 'line-1',
        'currency' => 'EUR',
        'rate' => '1',
        'ordered' => '10',
        'received' => '10',
        'returned' => '0',
        'invoiced' => '0',
        'price' => '100',
    ];

    return new GrIrOpenItem('po-1', $values['line'], 'supplier-1', $values['currency'], $values['rate'], $values['ordered'], $values['received'], $values['returned'], $values['invoiced'], $values['price']);
}

it('accrues everything received when nothing was invoiced', function (): void {
    $lines = (new GrIrAccrualCalculator)->calculate([grirItem()]);

    expect($lines)->toHaveCount(1)
        ->and($lines[0]->openQuantity)->toBe('10.0000')
        ->and($lines[0]->amount)->toBe('1000.00')
        ->and($lines[0]->amountBase)->toBe('1000.00')
        ->and($lines[0]->overInvoicedQuantity)->toBe('0.0000');
});

it('accrues only the received quantity of a partial receipt, not the ordered one', function (): void {
    $lines = (new GrIrAccrualCalculator)->calculate([grirItem(['ordered' => '10', 'received' => '4'])]);

    expect($lines[0]->openQuantity)->toBe('4.0000')
        ->and($lines[0]->amount)->toBe('400.00');
});

it('subtracts the invoiced quantity of a partial invoice', function (): void {
    $lines = (new GrIrAccrualCalculator)->calculate([grirItem(['received' => '10', 'invoiced' => '6'])]);

    expect($lines[0]->openQuantity)->toBe('4.0000')
        ->and($lines[0]->amount)->toBe('400.00');
});

it('accrues nothing for a line invoiced in full and leaves it out of the result', function (): void {
    $calculator = new GrIrAccrualCalculator;

    expect($calculator->calculate([grirItem(['invoiced' => '10'])]))->toBe([])
        ->and($calculator->calculate([grirItem(['received' => '0'])]))->toBe([]);
});

it('reports an over-invoice without accruing a negative amount or netting it against another line', function (): void {
    $calculator = new GrIrAccrualCalculator;

    $over = $calculator->calculate([grirItem(['received' => '5', 'invoiced' => '8']), grirItem(['line' => 'line-2', 'received' => '3'])]);

    expect($over)->toHaveCount(1)
        ->and($over[0]->purchaseOrderLineId)->toBe('line-2')
        ->and($calculator->total($over))->toBe('300.00');

    // The excess of the first line is visible when it is the only item reviewed.
    $item = (new ReflectionMethod($calculator, 'line'))->invoke($calculator, grirItem(['received' => '5', 'invoiced' => '8']));
    expect($item->overInvoicedQuantity)->toBe('3.0000')
        ->and($item->openQuantity)->toBe('0.0000')
        ->and($item->amount)->toBe('0.00');
});

it('nets what went back to the supplier out of the goods received', function (): void {
    $lines = (new GrIrAccrualCalculator)->calculate([grirItem(['received' => '10', 'returned' => '3', 'invoiced' => '2'])]);

    expect($lines[0]->openQuantity)->toBe('5.0000')
        ->and($lines[0]->returnedQuantity)->toBe('3.0000')
        ->and($lines[0]->amount)->toBe('500.00');
});

it('values a foreign currency order at the exchange rate of the order in the accounting currency', function (): void {
    $lines = (new GrIrAccrualCalculator)->calculate([grirItem(['currency' => 'CHF', 'rate' => '1.050000', 'received' => '10', 'price' => '33.3333'])]);

    // 10 x 33.3333 = 333.333 in CHF (333.33), x 1.05 = 350.00 in the accounting currency.
    expect($lines[0]->amount)->toBe('333.33')
        ->and($lines[0]->amountBase)->toBe('350.00')
        ->and($lines[0]->currency)->toBe('CHF')
        ->and($lines[0]->exchangeRate)->toBe('1.050000');
});

it('treats a missing exchange rate as one and sums the base amounts of all lines', function (): void {
    $calculator = new GrIrAccrualCalculator;
    $lines = $calculator->calculate([
        grirItem(['rate' => '0', 'received' => '2', 'price' => '10.255']),
        grirItem(['line' => 'line-2', 'currency' => 'USD', 'rate' => '0.920000', 'received' => '5', 'price' => '20']),
    ]);

    expect($lines[0]->exchangeRate)->toBe('1.000000')
        ->and($lines[0]->amountBase)->toBe('20.51')
        ->and($lines[1]->amountBase)->toBe('92.00')
        ->and($calculator->total($lines))->toBe('112.51');
});
