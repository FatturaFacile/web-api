<?php

declare(strict_types=1);

use Modules\Wms\Picking\Services\PackingScaleService;
use Modules\Wms\Picking\Support\Code128;
use Modules\Wms\Picking\Support\Gs1;
use Modules\Wms\Picking\Support\ShippingAddressParser;

test('the GS1 check digit follows the mod 10 rule', function (): void {
    // Weights 3 and 1 from the right: 6x1 + 2x3 + 9x1 + 1x3 + 0x1 + 4x3 + 1x1 + 5x3 + 0x1 + 0x3 + 2x1 + 1x3 = 57 -> 3.
    expect(Gs1::checkDigit('629104150021'))->toBe(3)->and(Gs1::checkDigit('00000000'))->toBe(0);
});

test('an SSCC has 18 digits, a valid check digit and the serial where it belongs', function (): void {
    $sscc = Gs1::sscc('0614141', 123456789);

    expect($sscc)->toHaveLength(18)
        ->and(str_starts_with($sscc, '00614141123456789'))->toBeTrue()
        ->and(Gs1::isValidSscc($sscc))->toBeTrue()
        ->and(Gs1::isValidSscc(substr($sscc, 0, 17).(((int) $sscc[17] + 1) % 10)))->toBeFalse()
        ->and(Gs1::isValidSscc('123'))->toBeFalse();
});

test('an SSCC refuses a bad company prefix or a serial that does not fit', function (): void {
    expect(fn () => Gs1::sscc('12', 1))->toThrow(InvalidArgumentException::class)
        ->and(fn () => Gs1::sscc('abcdefg', 1))->toThrow(InvalidArgumentException::class)
        ->and(fn () => Gs1::sscc('0614141', 1_000_000_000))->toThrow(InvalidArgumentException::class);
});

test('code 128 subset C encodes digit pairs with start, checksum and stop', function (): void {
    // 105 (start C) + 12*1 + 34*2 + 56*3 = 353; 353 mod 103 = 44.
    expect(Code128::symbols('123456'))->toBe([105, 12, 34, 56, 44, 106]);
});

test('code 128 draws eleven modules per symbol and thirteen for the stop', function (): void {
    $modules = Code128::modules('00123456789012345675');

    expect($modules)->toHaveCount((1 + 10 + 1) * 11 + 13)
        ->and($modules[0])->toBe(1)
        ->and(end($modules))->toBe(1);
});

test('code 128 refuses odd or non numeric data and renders an svg', function (): void {
    expect(fn () => Code128::symbols('123'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => Code128::symbols('12a4'))->toThrow(InvalidArgumentException::class)
        ->and(Code128::svg('1234'))->toStartWith('<svg')->toContain('<rect');
});

test('a shipping address is read from json or from text', function (): void {
    expect(ShippingAddressParser::parse('{"country":"ch","postal_code":"6900","zone":"South"}'))->toBe(['country' => 'CH', 'postal_code' => '6900', 'zone' => 'South'])
        ->and(ShippingAddressParser::parse("Via Roma 1\n20100 Milano IT"))->toBe(['country' => 'IT', 'postal_code' => '20100', 'zone' => null])
        ->and(ShippingAddressParser::parse(null))->toBe(['country' => null, 'postal_code' => null, 'zone' => null]);
});

test('the destination criteria of a rule filter by country, postal prefix and zone', function (): void {
    $address = '{"country":"CH","postal_code":"6900"}';

    expect(ShippingAddressParser::matches($address, [], [], null))->toBeTrue()
        ->and(ShippingAddressParser::matches($address, ['CH', 'IT'], [], null))->toBeTrue()
        ->and(ShippingAddressParser::matches($address, ['IT'], [], null))->toBeFalse()
        ->and(ShippingAddressParser::matches($address, [], ['69'], null))->toBeTrue()
        ->and(ShippingAddressParser::matches($address, [], ['80', '81'], null))->toBeFalse()
        ->and(ShippingAddressParser::matches($address, [], [], 'ch'))->toBeTrue()
        ->and(ShippingAddressParser::matches($address, [], [], 'IT'))->toBeFalse();
});

test('a scale line is read in kilograms or grams', function (): void {
    expect(PackingScaleService::parseWeight('ST,GS,  1.250 kg'))->toBe('1.250')
        ->and(PackingScaleService::parseWeight('820 g'))->toBe('0.820')
        ->and(PackingScaleService::parseWeight('0,5'))->toBe('0.500')
        ->and(PackingScaleService::parseWeight('no weight here'))->toBeNull();
});

test('the language files of the picking module have the same keys in the four languages', function (): void {
    $flatten = static function (array $lines, string $prefix = '') use (&$flatten): array {
        $flat = [];

        foreach ($lines as $key => $value) {
            is_array($value) ? $flat += $flatten($value, $prefix.$key.'.') : $flat[$prefix.$key] = $value;
        }

        return $flat;
    };
    $reference = array_keys($flatten(require lang_path('en/wms_picking.php')));
    sort($reference);

    foreach (['it', 'de', 'fr'] as $locale) {
        $keys = array_keys($flatten(require lang_path($locale.'/wms_picking.php')));
        sort($keys);

        expect($keys)->toBe($reference, "Keys of {$locale} differ from en");
    }
});
