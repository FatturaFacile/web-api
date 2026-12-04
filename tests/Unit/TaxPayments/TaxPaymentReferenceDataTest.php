<?php

declare(strict_types=1);

use Database\Seeders\Data\TaxPaymentReferenceData;
use Database\Seeders\Translations\TaxPaymentTranslations;
use Database\Seeders\Translations\TaxPaymentUiTranslations;

test('every text exists in the four locales and is not empty', function (): void {
    foreach (TaxPaymentTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' locale '.$index);
        }
    }
});

test('the placeholders are the same in all four locales', function (): void {
    foreach (TaxPaymentTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect($sets[1])->toBe($sets[0], $key)->and($sets[2])->toBe($sets[0], $key)->and($sets[3])->toBe($sets[0], $key);
    }
});

test('an unsupported locale is refused', function (): void {
    expect(fn () => TaxPaymentTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the screen labels are merged into the dictionary the frontend reads', function (): void {
    $all = TaxPaymentTranslations::all('en');

    foreach (array_keys(TaxPaymentUiTranslations::definitions()) as $key) {
        expect($all)->toHaveKey($key);
    }

    expect($all)->toHaveKeys(['NAV.TAXPAY', 'PAGE_TITLE.TAXPAY_F24', 'TAXPAY.UI.compile_from_erp', 'TAXPAY.MSG.f24_saved']);
});

test('every error, message and issue code that the module raises has a text', function (): void {
    $defined = TaxPaymentTranslations::all('en');
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/100_TaxPaymentCompliance/src'), FilesystemIterator::SKIP_DOTS));
    $missing = [];

    foreach ($iterator as $file) {
        if ($file->getExtension() !== 'php') {
            continue;
        }

        $source = (string) file_get_contents($file->getPathname());

        foreach ([["/because\('([A-Z0-9_]+)'/", 'TAXPAY.ERR.'], ["/'code' => '([A-Z0-9_]+)'/", 'TAXPAY.ISSUE.'], ["/message\('([a-z0-9_]+)'\)/", 'TAXPAY.MSG.']] as [$pattern, $prefix]) {
            preg_match_all($pattern, $source, $matches);

            foreach ($matches[1] as $code) {
                if (! isset($defined[$prefix.$code])) {
                    $missing[] = $prefix.$code;
                }
            }
        }
    }

    expect($missing)->toBe([]);
});

test('every codice tributo has a description in the four locales and a consistent penalty and interest code', function (): void {
    $codes = TaxPaymentReferenceData::taxCodes();
    $byCode = array_column($codes, null, 'code');
    $definitions = TaxPaymentTranslations::definitions();

    expect(count($codes))->toBe(count($byCode));

    foreach ($codes as $row) {
        expect($definitions)->toHaveKey('TAXPAY.CODE.'.$row['code']);

        foreach (['penalty', 'interest'] as $side) {
            if ($row[$side] !== null) {
                expect($byCode)->toHaveKey($row[$side])
                    ->and($byCode[$row[$side]]['ravvedimento'] || $row[$side] === $row['code'])->toBeTrue($row['code'].' '.$side);
            }
        }

        expect(array_diff(str_split(preg_replace('/[^A-Z]/', '', $row['flags'])), ['R', 'M', 'A', 'E', 'X', 'D', 'C']))->toBe([]);
    }
});

test('the catalogue covers the VAT, withholding, payroll and ravvedimento codes of the periodic F24', function (): void {
    $codes = array_column(TaxPaymentReferenceData::taxCodes(), 'code');

    expect($codes)->toContain(...['6001', '6012', '6013', '6031', '6034', '6099', '1001', '1038', '1040', '3802', '3848', 'DM10', 'C10', '8901', '8904', '8906', '8911', '1989', '1991']);
});

test('the legal interest rates cover every day from 2015 without gap or overlap', function (): void {
    $rates = TaxPaymentReferenceData::legalInterestRates();

    expect($rates[0]['from'])->toBe('2015-01-01')->and(end($rates)['to'])->toBeNull();

    foreach ($rates as $index => $rate) {
        if ($index > 0) {
            expect(date('Y-m-d', strtotime($rates[$index - 1]['to'].' +1 day')))->toBe($rate['from']);
        }
    }
});

test('the sanction bands of both regimes are contiguous and the regimes split on 1 September 2024', function (): void {
    foreach (['legacy_472_1997', 'dlgs_87_2024'] as $regime) {
        $bands = array_values(array_filter(TaxPaymentReferenceData::ravvedimentoTiers(), static fn (array $row): bool => $row['regime'] === $regime));

        expect($bands[0]['min'])->toBe(1)->and(end($bands)['max'])->toBeNull();

        foreach ($bands as $index => $band) {
            expect($band['per_day'] === null xor $band['fixed'] === null)->toBeTrue($regime.' '.$band['code']);

            if ($index > 0) {
                expect($band['min'])->toBe($bands[$index - 1]['max'] + 1);
            }
        }
    }

    $legacy = array_values(array_filter(TaxPaymentReferenceData::ravvedimentoTiers(), static fn (array $row): bool => $row['regime'] === 'legacy_472_1997'))[0];
    $reform = array_values(array_filter(TaxPaymentReferenceData::ravvedimentoTiers(), static fn (array $row): bool => $row['regime'] === 'dlgs_87_2024'))[0];

    expect($legacy['to'])->toBe('2024-08-31')->and($reform['from'])->toBe('2024-09-01')
        ->and($legacy['base'])->toBe(30.0)->and($reform['base'])->toBe(25.0);
});

test('the Swiss rules give a due date and interest rates for every authority level', function (): void {
    $rules = TaxPaymentReferenceData::swissRules();
    $levels = array_unique(array_column($rules, 'authority'));

    expect($levels)->toContain('federal_direct_tax_ifd', 'cantonal_and_municipal_tax', 'estv_mwst', 'withholding_tax_verrechnungssteuer_35');

    foreach ($rules as $rule) {
        expect($rule['due_dates'])->toHaveCount($rule['installments']);

        foreach ($rule['due_dates'] as $spec) {
            expect($spec)->toMatch('/^\+[01]:(0[1-9]|1[0-2])-(0[1-9]|[12]\d|3[01])$/');
        }

        expect($rule['default'])->toBeGreaterThan(0)->and(in_array($rule['basis'], [360, 365], true))->toBeTrue();
    }

    $methods = array_filter(array_column($rules, 'vat_method'));

    expect($methods)->toContain('effective_quarterly', 'saldo_net_tax_rate_semi_annual');
});
