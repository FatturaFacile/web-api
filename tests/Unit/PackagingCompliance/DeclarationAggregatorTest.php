<?php

declare(strict_types=1);

use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Services\DeclarationAggregator;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionFact;

function pkgFact(string $code, string $weight, string $net, string $country = 'IT', string $gross = '', string $exempt = '0.00', string $exemptWeight = '0', ?string $status = null, TariffScheme $scheme = TariffScheme::Conai, string $units = '0'): ContributionFact
{
    return new ContributionFact($scheme, $code, $scheme === TariffScheme::Conai ? $code : null, $weight, $units, $gross === '' ? $net : $gross, $exempt, $net, $exemptWeight, $country, $status, $scheme === TariffScheme::Conai ? 'EUR' : 'CHF');
}

test('Mod. 6.1 sums the packaging sold in Italy by material and leaves the exports out', function (): void {
    $facts = [
        pkgFact('GLASS', '42', '1.01'), pkgFact('GLASS', '58', '1.39'), pkgFact('PAPER', '4', '0.08'),
        pkgFact('WOOD', '100', '0.00', country: 'DE', gross: '0.80', exempt: '0.80', exemptWeight: '100'),
    ];

    $draft = (new DeclarationAggregator)->aggregate(DeclarationForm::ConaiMod61, $facts, 'EUR');

    expect(array_map(static fn ($line): string => $line->tariffCode, $draft->lines))->toBe(['GLASS', 'PAPER'])
        ->and($draft->lines[0]->totalWeightKg)->toBe('100.000000')
        ->and($draft->lines[0]->totalWeightTons)->toBe('0.100000')
        ->and($draft->lines[0]->contributionAmount)->toBe('2.40')
        ->and($draft->totalAmount)->toBe('2.48')
        ->and($draft->totalWeightKg)->toBe('104.000000')
        ->and($draft->currency)->toBe('EUR');
});

test('Mod. 6.2 lists the exported packaging with its exempt amount and no contribution', function (): void {
    $facts = [
        pkgFact('GLASS', '42', '1.01'),
        pkgFact('WOOD', '100', '0.00', country: 'DE', gross: '0.80', exempt: '0.80', exemptWeight: '100'),
        pkgFact('PAPER', '10', '0.00', country: 'FR', gross: '0.20', exempt: '0.20', exemptWeight: '10'),
    ];

    $draft = (new DeclarationAggregator)->aggregate(DeclarationForm::ConaiMod62, $facts, 'EUR');

    expect(array_map(static fn ($line): string => $line->tariffCode, $draft->lines))->toBe(['PAPER', 'WOOD'])
        ->and($draft->exemptAmount)->toBe('1.00')
        ->and($draft->totalAmount)->toBe('0.00')
        ->and($draft->lines[1]->exemptWeightKg)->toBe('100.000000')
        ->and($draft->lines[1]->netWeightKg)->toBe('0.000000');
});

test('the Mod. 6.5 summary keeps the habitual exporters with an exemption', function (): void {
    $facts = [
        pkgFact('GLASS', '100', '0.61', gross: '1.01', exempt: '0.40', exemptWeight: '40', status: 'ESPORTATORE_ABITUALE_MOD_6_5'),
        pkgFact('GLASS', '50', '1.20'),
        pkgFact('PAPER', '20', '0.40', status: 'ESPORTATORE_ABITUALE_MOD_6_5'),
    ];

    $draft = (new DeclarationAggregator)->aggregate(DeclarationForm::ConaiMod65Summary, $facts, 'EUR');

    expect($draft->lines)->toHaveCount(1)
        ->and($draft->lines[0]->tariffCode)->toBe('GLASS')
        ->and($draft->lines[0]->exemptAmount)->toBe('0.40')
        ->and($draft->lines[0]->exemptWeightKg)->toBe('40.000000')
        ->and($draft->lines[0]->netWeightKg)->toBe('60.000000')
        ->and($draft->exemptAmount)->toBe('0.40');
});

test('Mod. 6.10 recaps every entry of the year by material', function (): void {
    $facts = [pkgFact('GLASS', '10', '0.24'), pkgFact('GLASS', '10', '0.24', country: 'DE'), pkgFact('WOOD', '5', '0.04')];

    $draft = (new DeclarationAggregator)->aggregate(DeclarationForm::ConaiMod610, $facts, 'EUR');

    expect($draft->lines)->toHaveCount(2)
        ->and($draft->lines[0]->totalWeightKg)->toBe('20.000000')
        ->and($draft->totalAmount)->toBe('0.52');
});

test('the Swiss reports are filtered by their consortium and sum units, weight and fee by tariff code', function (): void {
    $facts = [
        pkgFact('SWICO_W3', '0', '11.50', country: 'CH', scheme: TariffScheme::Swico, units: '5'),
        pkgFact('SWICO_W3', '0', '2.30', country: 'CH', scheme: TariffScheme::Swico, units: '1'),
        pkgFact('SENS_LARGE', '0', '8.00', country: 'CH', scheme: TariffScheme::Sens, units: '2'),
        pkgFact('INOBAT_PORTABLE', '0.45', '1.35', country: 'CH', scheme: TariffScheme::Inobat, units: '10'),
        pkgFact('SWICO_W3', '0', '2.30', country: 'DE', scheme: TariffScheme::Swico, units: '1'),
    ];
    $aggregator = new DeclarationAggregator;

    $swico = $aggregator->aggregate(DeclarationForm::Swico, $facts, 'CHF');
    $sens = $aggregator->aggregate(DeclarationForm::Sens, $facts, 'CHF');
    $inobat = $aggregator->aggregate(DeclarationForm::Inobat, $facts, 'CHF');
    $vetro = $aggregator->aggregate(DeclarationForm::VetroSwiss, $facts, 'CHF');

    expect($swico->lines)->toHaveCount(1)
        ->and($swico->lines[0]->totalUnits)->toBe('6.0000')
        ->and($swico->totalAmount)->toBe('13.80')
        ->and($sens->totalAmount)->toBe('8.00')
        ->and($inobat->lines[0]->totalWeightKg)->toBe('0.450000')
        ->and($inobat->totalAmount)->toBe('1.35')
        ->and($vetro->lines)->toBe([])
        ->and($vetro->totalAmount)->toBe('0.00');
});

test('an empty period gives an empty declaration', function (): void {
    $draft = (new DeclarationAggregator)->aggregate(DeclarationForm::ConaiMod61, [], 'EUR');

    expect($draft->lines)->toBe([])
        ->and($draft->totalAmount)->toBe('0.00')
        ->and($draft->totalWeightKg)->toBe('0.000000');
});
