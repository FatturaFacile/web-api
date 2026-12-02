<?php

declare(strict_types=1);

use Database\Seeders\Data\PackagingTariffData;
use Database\Seeders\Translations\PackagingComplianceTranslations;
use Database\Seeders\Translations\PackagingComplianceUiFrontendTranslations;
use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\ContainerKind;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\DeclarationStatus;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Enums\PartnerRole;
use Modules\PackagingCompliance\Domain\Enums\PeriodType;
use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;

test('every text of the module exists in the four locales with the same placeholders', function (): void {
    $locales = ['it', 'en', 'de', 'fr'];
    $placeholders = static function (string $text): array {
        preg_match_all('/\{([a-z_]+)\}/', $text, $matches);
        sort($matches[1]);

        return $matches[1];
    };

    $reference = PackagingComplianceTranslations::all('it');

    expect($reference)->not->toBeEmpty();

    foreach ($locales as $locale) {
        $texts = PackagingComplianceTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale} {$key} is empty")
                ->and($placeholders($text))->toBe($placeholders($reference[$key]), "{$locale} {$key} has other placeholders than the Italian text");
        }
    }
});

test('the module keys stay in the PKG namespace and never repeat the UI labels of the frontend file', function (): void {
    foreach (array_keys(PackagingComplianceTranslations::all('en')) as $key) {
        expect($key)->toStartWith('PKG.')->and($key)->not->toStartWith('PKG.UI.');
    }
});

test('every enumeration value has a label in every locale', function (): void {
    $kinds = [
        'MATERIAL' => PackagingMaterial::values(), 'LEVEL' => PackagingLevel::values(), 'SCHEME' => TariffScheme::values(), 'BASIS' => TariffBasis::values(),
        'CONAI_STATUS' => ConaiStatus::values(), 'DISPLAY' => DisplayMode::values(), 'CONTAINER' => ContainerKind::values(), 'ROLE' => PartnerRole::values(),
        'MOVEMENT' => MovementType::values(), 'BILLING' => BillingStatus::values(), 'REGIME' => DepositRegime::values(), 'PERIOD' => PeriodType::values(),
        'FORM' => DeclarationForm::values(), 'DECL_STATUS' => DeclarationStatus::values(),
    ];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = PackagingComplianceTranslations::all($locale);

        foreach ($kinds as $kind => $values) {
            foreach ($values as $value) {
                expect($texts)->toHaveKey("PKG.V.{$kind}.{$value}");
            }
        }
    }
});

test('every seeded tariff has a label and every notice, print line and error the code can emit is translated', function (): void {
    $texts = PackagingComplianceTranslations::all('en');

    foreach (PackagingTariffData::rows() as $row) {
        expect($texts)->toHaveKey((string) $row['label_key']);
    }

    foreach ([
        'PKG.NOTICE.CONAI_PAID', 'PKG.NOTICE.CONAI_EXEMPT', 'PKG.NOTICE.CONAI_EXPORT_EXEMPT', 'PKG.NOTICE.CONAI_MOD_6_5_EXEMPTION', 'PKG.NOTICE.VRG_INCLUDED', 'PKG.NOTICE.VRG_EXEMPT',
        'PKG.NOTICE.VRG_EXPORT_EXEMPT', 'PKG.NOTICE.DEPOSIT_IT_ART15_N1', 'PKG.NOTICE.DEPOSIT_CH_ART18_LIVA', 'PKG.PRINT.CONTRIBUTION_LINE', 'PKG.PRINT.DEPOSIT_LINE',
        'PKG.PRINT.UNRETURNED_LINE', 'PKG.PRINT.UNRETURNED_NOTE', 'PKG.ERR.missing_tariff', 'PKG.ERR.invoice_not_editable', 'PKG.ERR.container_in_use', 'PKG.ERR.tariff_overlap',
        'PKG.MSG.listed', 'PKG.MSG.containers_billed', 'PKG.MSG.recalculated',
    ] as $key) {
        expect($texts)->toHaveKey($key);
    }
});

test('the legal legend of the issue is served in Italian as written by CONAI', function (): void {
    expect(PackagingComplianceTranslations::all('it')['PKG.NOTICE.CONAI_PAID'])->toBe('Contributo Ambientale CONAI assolto')
        ->and(PackagingComplianceTranslations::all('it')['PKG.NOTICE.DEPOSIT_IT_ART15_N1'])->toContain('art. 15')->toContain('N1')
        ->and(PackagingComplianceTranslations::all('it')['PKG.NOTICE.DEPOSIT_CH_ART18_LIVA'])->toContain('art. 18 LIVA')->toContain('Info IVA 04 AFC');
});

test('the reference tariffs cover every CONAI material, the Swiss schemes and a currency per country', function (): void {
    $rows = PackagingTariffData::rows();
    $conai = array_values(array_filter($rows, static fn (array $row): bool => $row['scheme'] === 'CONAI'));
    $materials = array_map(static fn (array $row): string => $row['tariff_code'], $conai);

    foreach (PackagingMaterial::values() as $material) {
        if ($material !== 'NONE') {
            expect($materials)->toContain($material);
        }
    }

    expect(array_unique(array_column($conai, 'currency')))->toBe(['EUR'])
        ->and(array_unique(array_column(array_filter($rows, static fn (array $row): bool => $row['country_iso'] === 'CH'), 'currency')))->toBe(['CHF'])
        ->and(array_values(array_unique(array_column($rows, 'scheme'))))->toBe(['CONAI', 'SWICO', 'SENS', 'VETROSWISS', 'INOBAT']);

    foreach ($rows as $row) {
        expect($row['basis'] === 'UNIT' ? $row['rate_per_unit'] : $row['rate_per_ton'])->not->toBeNull();
    }
});

test('the labels of the Angular screens exist in the four locales with the same placeholders and never repeat a backend key', function (): void {
    $reference = PackagingComplianceUiFrontendTranslations::all('it');
    $backend = PackagingComplianceTranslations::all('it');

    expect($reference)->not->toBeEmpty();

    foreach (['en', 'de', 'fr'] as $locale) {
        $texts = PackagingComplianceUiFrontendTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $key => $text) {
            preg_match_all('/\{([a-z_]+)\}/', $text, $own);
            preg_match_all('/\{([a-z_]+)\}/', $reference[$key], $italian);
            sort($own[1]);
            sort($italian[1]);

            expect(trim($text))->not->toBe('')
                ->and($own[1])->toBe($italian[1]);
        }
    }

    foreach (array_keys($reference) as $key) {
        expect($backend)->not->toHaveKey($key);
        expect(str_starts_with($key, 'NAV.') || str_starts_with($key, 'PAGE_TITLE.') || str_starts_with($key, 'PKG.UI.'))->toBeTrue("{$key} is outside the UI namespaces");
    }
});
