<?php

declare(strict_types=1);

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Exceptions\MissingTariffException;
use Modules\PackagingCompliance\Domain\Services\ItConaiContributoAmbientaleArt15CauzioniStrategy;
use Modules\PackagingCompliance\Domain\Services\PackagingWeightCalculator;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ContextLine;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionLine;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingLevelSpec;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;

require_once __DIR__.'/PackagingUnitSupport.php';

function pkgItStrategy(): ItConaiContributoAmbientaleArt15CauzioniStrategy
{
    return new ItConaiContributoAmbientaleArt15CauzioniStrategy(new PackagingWeightCalculator, '22');
}

/**
 * @param  list<ContributionLine>  $lines
 * @return array<string, ContributionLine>
 */
function pkgByCode(array $lines): array
{
    $indexed = [];

    foreach ($lines as $line) {
        $indexed[$line->tariffCode] = $line;
    }

    return $indexed;
}

test('a standard user is charged one itemized line per material at the tariff of the document date', function (): void {
    $result = pkgItStrategy()->compute(pkgContext());
    $lines = pkgByCode($result->contributions);

    expect($result->country)->toBe('IT')
        ->and($result->displayMode)->toBe(DisplayMode::Itemized)
        ->and(array_keys($lines))->toBe(['GLASS', 'PAPER', 'WOOD'])
        // 42 kg of glass at 24 EUR/t = 1.008 -> 1.01; 4 kg of paper at 20 EUR/t = 0.08; 25 kg of wood at 8 EUR/t = 0.20.
        ->and($lines['GLASS']->netAmount)->toBe('1.01')
        ->and($lines['PAPER']->netAmount)->toBe('0.08')
        ->and($lines['WOOD']->netAmount)->toBe('0.20')
        ->and($lines['GLASS']->taxRate)->toBe('22')
        ->and($result->totalNet())->toBe('1.2900000000')
        ->and($result->chargedLines())->toHaveCount(3)
        ->and($result->notices)->toBe([]);
});

test('the plastic bands are priced by their own tariff', function (): void {
    $profile = new PackagingProfile([
        new PackagingLevelSpec(PackagingLevel::Primary, PackagingMaterial::PlasticA1, 1, '0.5'),
        new PackagingLevelSpec(PackagingLevel::Secondary, PackagingMaterial::PlasticC, 10, '1'),
    ]);

    $lines = pkgByCode(pkgItStrategy()->compute(pkgContext(profile: $profile, quantity: '1000'))->contributions);

    // 500 kg of A1 at 150 EUR/t = 75.00; 100 kg of C at 546 EUR/t = 54.60.
    expect($lines['PLASTIC_A1']->netAmount)->toBe('75.00')
        ->and($lines['PLASTIC_C']->netAmount)->toBe('54.60')
        ->and($lines['PLASTIC_C']->weightKg)->toBe('100.000000');
});

test('the legend replaces the lines when the contribution is settled by the producer or the small trader', function (): void {
    foreach ([ConaiStatus::ProduttorePrimoCessionario, ConaiStatus::PiccoloCommerciante] as $status) {
        $result = pkgItStrategy()->compute(pkgContext(customer: pkgStatus($status)));

        expect($result->displayMode)->toBe(DisplayMode::Legend)
            ->and($result->chargedLines())->toBe([])
            ->and($result->contributions)->toHaveCount(3)
            ->and(array_map(static fn ($notice): string => $notice->code, $result->notices))->toBe(['CONAI_PAID']);
    }
});

test('the customer can force the display mode', function (): void {
    $legend = pkgItStrategy()->compute(pkgContext(customer: pkgStatus(ConaiStatus::StandardUtilizzatore, display: DisplayMode::Legend)));
    $itemized = pkgItStrategy()->compute(pkgContext(customer: pkgStatus(ConaiStatus::ProduttorePrimoCessionario, display: DisplayMode::Itemized)));

    expect($legend->displayMode)->toBe(DisplayMode::Legend)
        ->and($itemized->displayMode)->toBe(DisplayMode::Itemized)
        ->and($itemized->chargedLines())->toHaveCount(3);
});

test('a habitual exporter is exempt for the percentage of the plafond and the Mod. 6.5 reference is noted', function (): void {
    $result = pkgItStrategy()->compute(pkgContext(customer: pkgStatus(ConaiStatus::EsportatoreAbitualeMod65, '40', 'PROT-2026/17', '2026-12-31')));
    $glass = pkgByCode($result->contributions)['GLASS'];

    // 1.01 gross, 40% exempt = 0.40 (0.404 rounded), 0.61 charged.
    expect($glass->grossAmount)->toBe('1.01')
        ->and($glass->exemptAmount)->toBe('0.40')
        ->and($glass->netAmount)->toBe('0.61')
        ->and($glass->exemptionPercentage)->toBe('40.00')
        ->and($glass->exemptWeightKg)->toBe('16.800000')
        ->and($result->displayMode)->toBe(DisplayMode::Itemized)
        ->and($result->notices[0]->code)->toBe('CONAI_MOD_6_5_EXEMPTION')
        ->and($result->notices[0]->params)->toBe(['percentage' => '40.00', 'protocol' => 'PROT-2026/17']);
});

test('the plafond of a habitual exporter lapses with its declaration', function (): void {
    $result = pkgItStrategy()->compute(pkgContext(customer: pkgStatus(ConaiStatus::EsportatoreAbitualeMod65, '40', 'PROT-1', '2026-01-31')));

    expect(pkgByCode($result->contributions)['GLASS']->netAmount)->toBe('1.01')
        ->and($result->totalExempt())->toBe('0.0000000000')
        ->and($result->notices)->toBe([]);
});

test('an exempt customer and goods leaving Italy are not charged', function (): void {
    $exempt = pkgItStrategy()->compute(pkgContext(customer: pkgStatus(ConaiStatus::Exempt)));
    $export = pkgItStrategy()->compute(pkgContext(country: 'DE'));
    // The strategy resolves exports by the country of the customer: a German customer receives the goods abroad.
    $domestic = pkgItStrategy()->compute(pkgContext(country: 'IT'));

    expect($exempt->totalNet())->toBe('0.0000000000')
        ->and($exempt->totalGross())->toBe('1.2900000000')
        ->and($exempt->notices[0]->code)->toBe('CONAI_EXEMPT')
        ->and($export->totalNet())->toBe('0.0000000000')
        ->and($export->notices[0]->code)->toBe('CONAI_EXPORT_EXEMPT')
        ->and(pkgByCode($export->contributions)['GLASS']->isExport)->toBeTrue()
        ->and($domestic->totalNet())->toBe('1.2900000000');
});

test('packaging already settled upstream is only mentioned by the legend', function (): void {
    $result = pkgItStrategy()->compute(pkgContext(profile: pkgItalianProfile(paidUpstream: true)));

    // The glass level is settled by the supplier: paper and wood are still charged.
    expect(array_keys(pkgByCode($result->contributions)))->toBe(['PAPER', 'WOOD'])
        ->and(array_map(static fn ($notice): string => $notice->code, $result->notices))->toBe(['CONAI_PAID']);
});

test('a material without a valid tariff stops the document', function (): void {
    $profile = new PackagingProfile([new PackagingLevelSpec(PackagingLevel::Primary, PackagingMaterial::Bioplastic, 1, '0.1')]);

    expect(fn () => pkgItStrategy()->compute(pkgContext(profile: $profile)))->toThrow(MissingTariffException::class, 'BIOPLASTIC');
});

test('the lines of different VAT rates are charged separately', function (): void {
    $context = pkgContext();
    $second = new ContextLine('product-2', '120', '10', pkgItalianProfile());
    $both = new ComplianceContext($context->date, $context->currency, $context->customerCountry, $context->customer, [...$context->lines, $second], $context->tariffs);

    $result = pkgItStrategy()->compute($both);

    expect($result->contributions)->toHaveCount(6)
        ->and(array_values(array_unique(array_map(static fn (ContributionLine $line): string => $line->taxRate, $result->contributions))))->toBe(['10', '22'])
        ->and($result->contributions[0]->lineKey())->toBe('CONTRIBUTION:CONAI:GLASS:10')
        ->and($result->contributions[1]->lineKey())->toBe('CONTRIBUTION:CONAI:GLASS:22');
});

test('the strategy states the Italian deposit regime and the declarations of the country', function (): void {
    $strategy = pkgItStrategy();

    expect($strategy->country())->toBe('IT')
        ->and($strategy->depositRegime())->toBe(DepositRegime::ItArt15N1)
        ->and($strategy->depositRegime()->sdiNature())->toBe('N1')
        ->and($strategy->taxableSaleVatRate())->toBe('22')
        ->and($strategy->depositNoticeCode())->toBe('DEPOSIT_IT_ART15_N1')
        ->and(array_map(static fn ($form): string => $form->value, $strategy->declarationForms()))->toBe(['CONAI_MOD_6_1', 'CONAI_MOD_6_2', 'CONAI_MOD_6_5_SUMMARY', 'CONAI_MOD_6_10']);
});
