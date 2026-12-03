<?php

declare(strict_types=1);

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Exceptions\MissingTariffException;
use Modules\PackagingCompliance\Domain\Services\ChVrgTarSwicoSensInobatLeergutStrategy;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionLine;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingLevelSpec;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;

require_once __DIR__.'/PackagingUnitSupport.php';

function pkgChStrategy(): ChVrgTarSwicoSensInobatLeergutStrategy
{
    return new ChVrgTarSwicoSensInobatLeergutStrategy('8.1');
}

/**
 * @param  array<string, mixed>  $fields
 */
function pkgChProfile(array $fields): PackagingProfile
{
    return new PackagingProfile([new PackagingLevelSpec(
        PackagingLevel::Primary, PackagingMaterial::None, 1, '0',
        swicoSensCode: $fields['swico'] ?? null, inobatCategory: $fields['inobat'] ?? null, vetroSwissCode: $fields['vetro'] ?? null,
        batteryWeightKg: $fields['battery'] ?? null, unitsSubjectToVrg: $fields['units'] ?? null,
    )]);
}

test('the SWICO and SENS fees are charged per unit at the tariff of the product', function (): void {
    $swico = pkgChStrategy()->compute(pkgContext('CH', quantity: '5', profile: pkgChProfile(['swico' => 'SWICO_W3']), taxRate: '8.1'));
    $sens = pkgChStrategy()->compute(pkgContext('CH', quantity: '2', profile: pkgChProfile(['swico' => 'SENS_LARGE']), taxRate: '8.1'));

    expect($swico->country)->toBe('CH')
        ->and($swico->contributions[0]->scheme)->toBe(TariffScheme::Swico)
        ->and($swico->contributions[0]->netAmount)->toBe('11.50')
        ->and($swico->contributions[0]->taxRate)->toBe('8.1')
        ->and($swico->contributions[0]->currency)->toBe('CHF')
        ->and($swico->displayMode)->toBe(DisplayMode::Itemized)
        ->and($sens->contributions[0]->scheme)->toBe(TariffScheme::Sens)
        ->and($sens->contributions[0]->netAmount)->toBe('8.00');
});

test('the fee applies to the number of units subject to the vRG of every product unit', function (): void {
    // A set of 3 chargeable devices per sold unit.
    $result = pkgChStrategy()->compute(pkgContext('CH', quantity: '4', profile: pkgChProfile(['swico' => 'SWICO_W3', 'units' => 3])));

    expect($result->contributions[0]->units)->toBe('12.0000')
        ->and($result->contributions[0]->netAmount)->toBe('27.60');
});

test('the INOBAT fee is charged on the weight of the batteries', function (): void {
    $result = pkgChStrategy()->compute(pkgContext('CH', quantity: '10', profile: pkgChProfile(['inobat' => 'INOBAT_PORTABLE', 'battery' => '0.045'])));

    // 10 units of 45 g = 0.45 kg at 3.00 CHF/kg = 1.35.
    expect($result->contributions[0]->scheme)->toBe(TariffScheme::Inobat)
        ->and($result->contributions[0]->weightKg)->toBe('0.450000')
        ->and($result->contributions[0]->netAmount)->toBe('1.35');
});

test('VetroSwiss charges the containers per unit', function (): void {
    $result = pkgChStrategy()->compute(pkgContext('CH', quantity: '600', profile: pkgChProfile(['vetro' => 'VETROSWISS_BOTTLE'])));

    expect($result->contributions[0]->scheme)->toBe(TariffScheme::VetroSwiss)
        ->and($result->contributions[0]->netAmount)->toBe('12.00');
});

test('a product with several consortium codes gets one contribution per code', function (): void {
    $profile = pkgChProfile(['swico' => 'SWICO_W3', 'inobat' => 'INOBAT_PORTABLE', 'battery' => '0.5']);
    $result = pkgChStrategy()->compute(pkgContext('CH', quantity: '2', profile: $profile));

    expect(array_map(static fn (ContributionLine $line): string => $line->tariffCode, $result->contributions))->toBe(['INOBAT_PORTABLE', 'SWICO_W3'])
        ->and($result->totalNet())->toBe('7.6000000000');
});

test('exports and exempt customers are not charged and the legend shows when the fee is included in the price', function (): void {
    $profile = pkgChProfile(['swico' => 'SWICO_W3']);
    $export = pkgChStrategy()->compute(pkgContext('DE', quantity: '5', profile: $profile));
    $exempt = pkgChStrategy()->compute(pkgContext('CH', pkgStatus(ConaiStatus::Exempt), '5', $profile));
    $included = pkgChStrategy()->compute(pkgContext('CH', pkgStatus(ConaiStatus::StandardUtilizzatore, display: DisplayMode::Legend), '5', $profile));

    expect($export->totalNet())->toBe('0.0000000000')
        ->and($export->notices[0]->code)->toBe('VRG_EXPORT_EXEMPT')
        ->and($exempt->totalNet())->toBe('0.0000000000')
        ->and($exempt->notices[0]->code)->toBe('VRG_EXEMPT')
        ->and($included->chargedLines())->toBe([])
        ->and($included->contributions)->toHaveCount(1)
        ->and($included->notices[0]->code)->toBe('VRG_INCLUDED');
});

test('a tariff code without a valid tariff stops the document', function (): void {
    expect(fn () => pkgChStrategy()->compute(pkgContext('CH', profile: pkgChProfile(['swico' => 'SWICO_W9']))))->toThrow(MissingTariffException::class, 'SWICO_W9');
});

test('the strategy states the Swiss deposit regime and the consortium reports', function (): void {
    $strategy = pkgChStrategy();

    expect($strategy->country())->toBe('CH')
        ->and($strategy->depositRegime())->toBe(DepositRegime::ChArt18LivaInfo04)
        ->and($strategy->depositRegime()->sdiNature())->toBeNull()
        ->and($strategy->taxableSaleVatRate())->toBe('8.1')
        ->and($strategy->depositNoticeCode())->toBe('DEPOSIT_CH_ART18_LIVA')
        ->and(array_map(static fn ($form): string => $form->value, $strategy->declarationForms()))->toBe(['SWICO', 'SENS', 'INOBAT', 'VETROSWISS']);
});
