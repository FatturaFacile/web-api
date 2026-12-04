<?php

declare(strict_types=1);

use Modules\SupplierPortal\Support\Sscc;

/**
 * GS1 mod-10 check digit computed here independently of the code under test.
 */
function ssccDigitFor(string $body): int
{
    $sum = 0;

    foreach (array_reverse(str_split($body)) as $index => $digit) {
        $sum += (int) $digit * ($index % 2 === 0 ? 3 : 1);
    }

    return (10 - $sum % 10) % 10;
}

it('accepts an SSCC-18 with the correct GS1 check digit', function (string $body): void {
    $sscc = $body.ssccDigitFor($body);

    expect(Sscc::isValid($sscc))->toBeTrue()
        ->and(Sscc::fromString($sscc)->value)->toBe($sscc)
        ->and((string) Sscc::fromString($sscc))->toBe($sscc);
})->with([
    'extension 0' => ['00614141123456789'],
    'extension 3' => ['30614141000000001'],
    'all zeros but the extension' => ['10000000000000000'],
    'company prefix of 9 digits' => ['39501101530000042'],
]);

it('computes the known GS1 check digits', function (): void {
    // EAN-13 9501101530003 and GTIN-14 10614141000019 use the same algorithm.
    expect(Sscc::checkDigitOf('00000000000000000'))->toBe(0)
        ->and(Sscc::checkDigitOf('00614141123456789'))->toBe(ssccDigitFor('00614141123456789'))
        ->and(ssccDigitFor('950110153000'))->toBe(3)
        ->and(ssccDigitFor('1061414100001'))->toBe(9);
});

it('rejects a wrong check digit', function (): void {
    $body = '30614141000000001';
    $digit = ssccDigitFor($body);

    foreach ([0, 1, 2, 3, 4, 5, 6, 7, 8, 9] as $candidate) {
        expect(Sscc::isValid($body.$candidate))->toBe($candidate === $digit);
    }
});

it('rejects a code of the wrong length', function (string $code): void {
    expect(Sscc::isValid($code))->toBeFalse();
})->with([
    'empty' => [''],
    '17 digits' => ['30614141000000001'],
    '19 digits' => ['3061414100000000'.'12'.'3'],
    '20 digits' => ['01234567890123456789'],
]);

it('rejects a code that is not numeric', function (string $code): void {
    expect(Sscc::isValid($code))->toBeFalse();
})->with([
    'letters' => ['ABCDEFGHIJKLMNOPQR'],
    'a letter inside' => ['3061414100000000A1'],
    'spaces' => ['3061 4141 0000 0000 1'],
    'sign' => ['-30614141000000001'],
    'decimal point' => ['3061414100000000.1'],
]);

it('throws when built from an invalid code', function (): void {
    expect(static fn () => Sscc::fromString('123'))->toThrow(InvalidArgumentException::class)
        ->and(static fn () => Sscc::fromString('306141410000000019'))->toThrow(InvalidArgumentException::class);
});

it('reads an SSCC as printed or scanned from a GS1-128 label', function (): void {
    $sscc = '30614141000000001'.ssccDigitFor('30614141000000001');

    expect(Sscc::normalize('(00) '.$sscc))->toBe($sscc)
        ->and(Sscc::normalize('00'.$sscc))->toBe($sscc)
        ->and(Sscc::normalize('3 0614141 000000001 '.$sscc[17]))->toBe($sscc)
        ->and(Sscc::normalize('3-0614141-000000001-'.$sscc[17]))->toBe($sscc)
        ->and(Sscc::fromString('(00)'.$sscc)->value)->toBe($sscc);
});

it('only computes a check digit for the 17 digit body of an SSCC', function (): void {
    expect(static fn () => Sscc::checkDigitOf('123'))->toThrow(InvalidArgumentException::class)
        ->and(static fn () => Sscc::checkDigitOf('3061414100000000A'))->toThrow(InvalidArgumentException::class)
        ->and(static fn () => Sscc::checkDigitOf('306141410000000011'))->toThrow(InvalidArgumentException::class);
});
