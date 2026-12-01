<?php

declare(strict_types=1);

use Database\Seeders\TaxEngine\DecisionMatrixData;
use Database\Seeders\TaxEngine\LegalWordingData;
use Database\Seeders\TaxEngine\VatRateCatalogData;
use Database\Seeders\Translations\TaxEngineUiFrontendTranslations;
use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\Enums\RateResolution;
use Modules\InternationalTaxEngine\Domain\Enums\ReturnStatus;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;
use Modules\InternationalTaxEngine\Domain\Enums\TaxRegime;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;

test('every EU Member State other than Italy has a standard rate history that is contiguous and open ended', function (): void {
    $rates = VatRateCatalogData::euRates();

    expect(array_keys($rates))->toEqualCanonicalizing(array_values(array_diff(EuCountries::MEMBERS, ['IT'])));

    foreach ($rates as $country => $kinds) {
        expect($kinds)->toHaveKey('std');

        foreach ($kinds as $kind => $intervals) {
            foreach ($intervals as $index => $interval) {
                if ($index > 0) {
                    expect($intervals[$index - 1][1])->not->toBeNull("{$country} {$kind}: an interval before another one must end")
                        ->and(date('Y-m-d', (int) strtotime($intervals[$index - 1][1].' +1 day')))->toBe($interval[0], "{$country} {$kind}: gap or overlap");
                }
            }

            expect($intervals[count($intervals) - 1][1])->toBeNull("{$country} {$kind}: the current interval is open");
        }
    }
});

test('the Swiss rates change on 2024-01-01 with the AFC form ciphers', function (): void {
    $codes = VatRateCatalogData::swissCodes();
    $standard = $codes['CH-STD'][2];
    $reduced = $codes['CH-RED'][2];
    $hotel = $codes['CH-HTL'][2];

    expect($standard[1])->toMatchArray(['2018-01-01', '2023-12-31', '7.700', '302'])
        ->and($standard[2])->toMatchArray(['2024-01-01', null, '8.100', '303'])
        ->and($reduced[1][2].'/'.$reduced[1][3])->toBe('2.500/312')
        ->and($reduced[2][2].'/'.$reduced[2][3])->toBe('2.600/313')
        ->and($hotel[1][2].'/'.$hotel[1][3])->toBe('3.700/342')
        ->and($hotel[2][2].'/'.$hotel[2][3])->toBe('3.800/343');
});

test('the Italian rates and the FatturaPA Natura subcodes are complete', function (): void {
    $rates = VatRateCatalogData::italianRates();

    expect(array_keys($rates))->toBe(['IT-22', 'IT-10', 'IT-5', 'IT-4'])
        ->and(array_keys(VatRateCatalogData::naturaCodes()))->toBe(TaxEngineDictionary::NATURA_CODES)
        ->and(VatRateCatalogData::naturaCodes()['N7'][0])->toBe('IT-N7-OSS');

    foreach (array_keys(VatRateCatalogData::naturaCodes()) as $natura) {
        expect(LegalWordingData::naturaNames())->toHaveKey($natura);
    }
});

test('every rule of the matrix has a unique key, a known family and an existing code, and the priorities ascend', function (): void {
    $codes = [];

    foreach (VatRateCatalogData::swissCodes() as $code => $_) {
        $codes[$code] = true;
    }

    foreach (VatRateCatalogData::naturaCodes() as [$code]) {
        $codes[$code] = true;
    }

    $families = DecisionMatrixData::families();
    $keys = [];
    $previous = 0;

    foreach (DecisionMatrixData::rules() as $rule) {
        expect($keys)->not->toHaveKey($rule['key'])
            ->and($families)->toHaveKey($rule['family'])
            ->and($rule['priority'])->toBeGreaterThan($previous)
            ->and(RateResolution::tryFrom($rule['resolution']))->not->toBeNull();

        if ($rule['code'] !== null) {
            expect($codes)->toHaveKey($rule['code']);
        }

        if ($rule['buyer'] !== null) {
            expect(BuyerType::tryFrom($rule['buyer']))->not->toBeNull();
        }

        if ($rule['group'] !== null) {
            expect(ProductTaxGroup::tryFrom($rule['group']))->not->toBeNull();
        }

        if ($rule['regime'] !== null) {
            expect(TaxRegime::tryFrom($rule['regime']))->not->toBeNull();
        }

        $keys[$rule['key']] = true;
        $previous = $rule['priority'];
    }
});

test('every rule family and every code wording is written in all four languages', function (): void {
    foreach (DecisionMatrixData::families() as $family => [$names, $explanations]) {
        expect($names)->toHaveCount(4, $family)
            ->and($explanations)->toHaveCount(4, $family);

        foreach ([...$names, ...$explanations] as $text) {
            expect(trim($text))->not->toBe('');
        }
    }

    foreach (LegalWordingData::naturaNames() as $names) {
        expect($names)->toHaveCount(4);
    }

    foreach (LegalWordingData::swissNames() as [$names, $wording]) {
        expect($names)->toHaveCount(4)->and($wording)->toHaveCount(4);
    }
});

test('the dictionary has the same keys in it, en, de and fr and every enumeration value has a label', function (): void {
    $keys = array_keys(TaxEngineUiFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(TaxEngineUiFrontendTranslations::all($locale)))->toBe($keys);
    }

    $texts = TaxEngineUiFrontendTranslations::all('en');
    $families = [
        'tax_category' => TaxCategory::values(), 'buyer_type' => BuyerType::values(), 'product_group' => ProductTaxGroup::values(), 'regime' => TaxRegime::values(),
        'oss_regime' => OssRegimeType::values(), 'return_status' => ReturnStatus::values(), 'allocation_method' => AllocationMethod::values(), 'rate_resolution' => RateResolution::values(),
    ];

    foreach ($families as $family => $values) {
        foreach ($values as $value) {
            expect($texts)->toHaveKey("TAXENG.V.{$family}.{$value}");
        }
    }

    foreach (['CH', ...EuCountries::MEMBERS] as $country) {
        expect($texts)->toHaveKey("TAXENG.COUNTRY.{$country}");
    }

    foreach (TaxEngineDictionary::NATURA_CODES as $code) {
        expect($texts)->toHaveKey("TAXENG.NATURA.{$code}");
    }

    foreach (TaxEngineDictionary::ESTV_CODES as $code) {
        expect($texts)->toHaveKey("TAXENG.ESTV.{$code}");
    }
});

test('every error and warning code of the engine has a text', function (): void {
    $texts = TaxEngineUiFrontendTranslations::all('en');
    $errors = array_keys(require dirname(__DIR__, 3).'/lang/en/tax_engine.php');
    $codes = array_keys((require dirname(__DIR__, 3).'/lang/en/tax_engine.php')['errors']);

    expect($errors)->toBe(['messages', 'errors']);

    // Codes the screens need to translate (the ones a user can cause); the rest is API-only.
    foreach (['no_rule_matched', 'no_rate_for_date', 'exchange_rate_missing', 'return_not_ready', 'return_locked', 'interval_overlap', 'oss_xml_invalid', 'global_reference_read_only', 'identification_number_missing'] as $code) {
        expect($codes)->toContain($code)
            ->and($texts)->toHaveKey("TAXENG.ERR.{$code}");
    }

    foreach (['rate_by_invoice_date_differs', 'ch_mail_order_registration_required', 'vies_not_validated', 'oss_threshold_near', 'oss_by_option'] as $code) {
        expect($texts)->toHaveKey("TAXENG.WARN.{$code}");
    }

    foreach (['pro_rata_split', 'category_fallback_standard'] as $code) {
        expect($texts)->toHaveKey("TAXENG.NOTE.{$code}");
    }
});

test('the quarter helper gives the first and last day of a calendar quarter', function (): void {
    expect(EuCountries::quarter('2026-Q1'))->toMatchArray(['start' => '2026-01-01', 'end' => '2026-03-31'])
        ->and(EuCountries::quarter('2024-Q1')['end'])->toBe('2024-03-31')
        ->and(EuCountries::quarter('2026-Q4'))->toMatchArray(['start' => '2026-10-01', 'end' => '2026-12-31'])
        ->and(EuCountries::quarter('2026-Q5')['year'])->toBe(0);
});
