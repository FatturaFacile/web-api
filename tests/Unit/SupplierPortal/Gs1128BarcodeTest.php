<?php

declare(strict_types=1);

use Modules\SupplierPortal\Support\Gs1128Barcode;

function gsSscc(string $body = '30614141000000001'): string
{
    $sum = 0;

    foreach (array_reverse(str_split($body)) as $i => $digit) {
        $sum += (int) $digit * ($i % 2 === 0 ? 3 : 1);
    }

    return $body.((10 - $sum % 10) % 10);
}

test('the payload is FNC1, the application identifier 00 and the 18 digits', function (): void {
    $sscc = gsSscc();

    expect(Gs1128Barcode::payload($sscc))->toBe("\xF1".'00'.$sscc)
        ->and(Gs1128Barcode::payload('(00) '.$sscc))->toBe("\xF1".'00'.$sscc);
});

test('an invalid SSCC cannot be encoded', function (): void {
    expect(fn () => Gs1128Barcode::payload('123'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => Gs1128Barcode::payload(substr(gsSscc(), 0, 17).'0'.'1'))->toThrow(InvalidArgumentException::class);
});

test('the human readable line groups the digits under the application identifier', function (): void {
    $sscc = gsSscc();

    expect(Gs1128Barcode::humanReadable($sscc))->toBe('(00) 3 0614141 000000001 '.substr($sscc, 17, 1));
});

test('the symbol is an SVG, and a data URI of it is produced for the PDF renderer', function (): void {
    $sscc = gsSscc();

    expect(Gs1128Barcode::svg($sscc))->toContain('<svg')->toContain('<rect')
        ->and(Gs1128Barcode::dataUri($sscc))->toStartWith('data:image/svg+xml;base64,');
});
