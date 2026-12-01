<?php

declare(strict_types=1);

use Illuminate\Support\Str;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingTotalsCalculator;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;

function sbItem(string $net, string $rate, ?string $nature = null): SourceItem
{
    return new SourceItem('RECEIPT_LINE', (string) Str::uuid(), null, 'GRN-1', 'Line', '1.0000', 'PCS', $net, $net, $rate, $nature, '2028-03-10', 'EUR');
}

test('totals by VAT rate are exact decimals: tax is computed once on the taxable amount of each rate', function (): void {
    $totals = (new SelfBillingTotalsCalculator)->compute([
        sbItem('10.10', '22.00'),
        sbItem('20.20', '22.00'),
        sbItem('0.05', '22.00'),
        sbItem('100.00', '10.00'),
        sbItem('50.00', '0.00', 'N2.2'),
    ], 'Art. 1, commi 54-89, L. 190/2014');

    expect($totals['vat_breakdown'])->toHaveCount(3)
        ->and($totals['vat_breakdown'][0])->toMatchArray(['rate' => '0.00', 'nature' => 'N2.2', 'legal_reference' => 'Art. 1, commi 54-89, L. 190/2014', 'taxable' => '50.00', 'tax' => '0.00'])
        ->and($totals['vat_breakdown'][1])->toMatchArray(['rate' => '10.00', 'nature' => null, 'legal_reference' => null, 'taxable' => '100.00', 'tax' => '10.00'])
        // 30.35 * 22% = 6.677 -> 6.68
        ->and($totals['vat_breakdown'][2])->toMatchArray(['rate' => '22.00', 'taxable' => '30.35', 'tax' => '6.68'])
        ->and($totals['total_net'])->toBe('180.35')
        ->and($totals['total_tax'])->toBe('16.68')
        ->and($totals['total_gross'])->toBe('197.03');
});

test('amounts are rounded half away from zero and never drift like floats', function (): void {
    expect(SelfBillingMath::tax('0.05', '10.00'))->toBe('0.01')
        ->and(SelfBillingMath::sum('0.10', '0.20'))->toBe('0.30')
        ->and(SelfBillingMath::lineNet('3.0000', '0.3333'))->toBe('1.00')
        ->and(SelfBillingMath::lineNet('1.2500', '19.9900'))->toBe('24.99')
        ->and(SelfBillingMath::quantity('2'))->toBe('2.0000')
        ->and(SelfBillingMath::rate('8.1'))->toBe('8.10');
});

test('a thousand small lines add up to the cent', function (): void {
    $items = array_map(static fn (int $i): SourceItem => sbItem('0.10', '8.10'), range(1, 1000));
    $totals = (new SelfBillingTotalsCalculator)->compute($items);

    expect($totals['total_net'])->toBe('100.00')
        ->and($totals['total_tax'])->toBe('8.10')
        ->and($totals['total_gross'])->toBe('108.10');
});

test('the zero rate keeps its nature as a separate group of the summary', function (): void {
    $totals = (new SelfBillingTotalsCalculator)->compute([sbItem('10.00', '0.00', 'N2.2'), sbItem('5.00', '0.00', 'N4')]);

    expect(array_column($totals['vat_breakdown'], 'nature'))->toBe(['N2.2', 'N4'])
        ->and($totals['total_tax'])->toBe('0.00')
        ->and($totals['total_gross'])->toBe('15.00');
});
