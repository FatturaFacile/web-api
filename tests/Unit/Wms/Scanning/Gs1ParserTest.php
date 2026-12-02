<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\Wms\Scanning\Gs1\Gs1Catalog;
use Modules\Wms\Scanning\Gs1\Gs1Parser;

/**
 * @return array<string, array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>
 */
function gs1ByAi(string $text): array
{
    $elements = [];

    foreach ((new Gs1Parser)->parse($text)['elements'] as $element) {
        $elements[$element['ai']] = $element;
    }

    return $elements;
}

test('a bracketed element string is split into its application identifiers', function (): void {
    $elements = gs1ByAi('(01)09506000134352(10)LOT-7(17)270630(21)SER9');

    expect($elements['01']['value'])->toBe('09506000134352')
        ->and($elements['10']['value'])->toBe('LOT-7')
        ->and($elements['17']['value'])->toBe('2027-06-30')
        ->and($elements['21']['value'])->toBe('SER9')
        ->and($elements['01']['valid'])->toBeTrue();
});

test('fixed length identifiers run into each other and a variable one ends at the group separator', function (): void {
    $text = '010950600013435210LOTA'.Gs1Catalog::GROUP_SEPARATOR.'17270630'.'21SER'.Gs1Catalog::GROUP_SEPARATOR;
    $result = (new Gs1Parser)->parse($text);

    expect($result['errors'])->toBe([])
        ->and(array_column($result['elements'], 'raw', 'ai'))->toBe(['01' => '09506000134352', '10' => 'LOTA', '17' => '270630', '21' => 'SER']);
});

test('the SSCC is read with its check digit', function (): void {
    $elements = gs1ByAi('00106141412345678908');

    expect($elements['00']['valid'])->toBeTrue()
        ->and($elements['00']['value'])->toBe('106141412345678908');
});

test('a wrong check digit marks the GTIN and the SSCC as invalid', function (): void {
    $result = (new Gs1Parser)->parse('(01)09506000134353');
    $sscc = (new Gs1Parser)->parse('(00)106141412345678909');

    expect($result['errors'])->toBe(['check_digit:01'])
        ->and($sscc['errors'])->toBe(['check_digit:00']);
});

test('day 00 of a date is the last day of the month', function (): void {
    $parser = new Gs1Parser;

    expect($parser->isoDate('270200'))->toBe('2027-02-28')
        ->and($parser->isoDate('280200'))->toBe('2028-02-29')
        ->and($parser->isoDate('270631'))->toBeNull()
        ->and($parser->isoDate('271301'))->toBeNull();
});

test('the century of a two digit year follows the GS1 rule', function (): void {
    CarbonImmutable::setTestNow('2026-12-01');
    $parser = new Gs1Parser;

    expect($parser->isoDate('260101'))->toBe('2026-01-01')
        ->and($parser->isoDate('760101'))->toBe('2076-01-01')
        ->and($parser->isoDate('770101'))->toBe('1977-01-01')
        ->and($parser->isoDate('990101'))->toBe('1999-01-01');

    CarbonImmutable::setTestNow();
});

test('measure identifiers carry the decimal point in their last digit', function (): void {
    $elements = gs1ByAi('(3103)000750(3300)000012(3305)123456(3302)000005');

    expect($elements['3103']['value'])->toBe('0.750')
        ->and($elements['3103']['unit'])->toBe('kg')
        ->and($elements['3300']['value'])->toBe('12')
        ->and($elements['3305']['value'])->toBe('1.23456')
        ->and($elements['3302']['value'])->toBe('0.05');
});

test('count, packaging and best before dates and company internal identifiers are read', function (): void {
    $elements = gs1ByAi('(02)09506000134352(37)24(13)270101(15)271231(91)RACK-A-01(92)INT-SKU-7');

    expect($elements['37']['value'])->toBe('24')
        ->and($elements['13']['value'])->toBe('2027-01-01')
        ->and($elements['15']['value'])->toBe('2027-12-31')
        ->and($elements['91']['key'])->toBe('internal_91')
        ->and($elements['92']['value'])->toBe('INT-SKU-7');
});

test('an unknown identifier and a malformed value are reported', function (): void {
    $unknown = (new Gs1Parser)->parse('(01)09506000134352(77)ABC');
    $malformed = (new Gs1Parser)->parse('(01)0950600013435(10)LOT');
    $letters = (new Gs1Parser)->parse('(17)27AB30');

    expect($unknown['errors'])->toContain('unknown_ai:77')
        ->and($malformed['errors'])->toContain('length:01')
        ->and($letters['errors'])->toContain('format:17');
});

test('a text that is not an element string is not one', function (): void {
    expect((new Gs1Parser)->isElementString('PLAIN-SKU'))->toBeFalse()
        ->and((new Gs1Parser)->isElementString('(01)09506000134352'))->toBeTrue();
});

test('every identifier of the catalogue has a label in the four languages', function (): void {
    foreach (['en', 'it', 'de', 'fr'] as $locale) {
        $labels = require base_path("lang/{$locale}/wms_scanning.php");

        foreach (array_keys(Gs1Catalog::all()) as $ai) {
            $key = substr(Gs1Catalog::labelKey((string) $ai), strlen('wms_scanning.ai.'));
            expect(array_key_exists($key, $labels['ai']))->toBeTrue("AI {$ai} has no label in {$locale}");
        }
    }
});
