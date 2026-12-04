<?php

declare(strict_types=1);

use Illuminate\Support\Carbon;
use Modules\Fleet\Exceptions\FleetFiscalException;
use Modules\Fleet\Fiscal\Data\FleetFiscalProfile;
use Modules\Fleet\Fiscal\Data\FringePeriod;
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Fiscal\FleetFiscalParameters;
use Modules\Fleet\Fiscal\FleetFiscalStrategyResolver;
use Modules\Fleet\Fiscal\ItalyFleetFiscalStrategy;
use Modules\Fleet\Fiscal\SwitzerlandFleetFiscalStrategy;

/**
 * @param  array<string, mixed>  $overrides
 */
function fiscProfile(array $overrides = []): FleetFiscalProfile
{
    $values = [
        'jurisdiction' => FiscalJurisdiction::Italy,
        'powertrain' => PowertrainType::Ice,
        'acquisition' => AcquisitionType::OwnedFixedAsset,
        'usage' => UsageClassification::MixedEmployeeAssigned,
        'co2GramsPerKm' => 120,
        'aciTariffPerKm' => '0.5000',
        'priceGross' => '40000.00',
        'priceNetVat' => '36000.00',
        'assignmentDate' => Carbon::parse('2026-03-01'),
        'registrationDate' => Carbon::parse('2026-01-15'),
        'currency' => 'EUR',
        ...$overrides,
    ];

    return new FleetFiscalProfile(...$values);
}

function fiscPeriod(int $assigned = 30, int $month = 4, ?string $start = '2026-03-01'): FringePeriod
{
    return new FringePeriod(2027, $month, $assigned, 30, $start === null ? null : Carbon::parse($start));
}

describe('Italy fringe benefit', function (): void {
    it('taxes the ACI figure by powertrain for the assignments from 2025', function (string $powertrain, string $expected): void {
        $fringe = (new ItalyFleetFiscalStrategy)->monthlyFringeBenefit(fiscProfile(['powertrain' => PowertrainType::from($powertrain)]), fiscPeriod(), '0');

        expect($fringe->baseAmount)->toBe('625.00')
            ->and($fringe->grossBenefit)->toBe($expected)
            ->and($fringe->netBenefit)->toBe($expected)
            ->and($fringe->regime)->toBe(ItalyFleetFiscalStrategy::RegimePowertrain);
    })->with([['bev', '62.50'], ['phev', '125.00'], ['ice', '312.50']]);

    it('keeps the CO2 brackets for the assignments before 2025', function (int $co2, string $percent, string $expected): void {
        $fringe = (new ItalyFleetFiscalStrategy)->monthlyFringeBenefit(
            fiscProfile(['co2GramsPerKm' => $co2, 'assignmentDate' => Carbon::parse('2024-06-01')]),
            fiscPeriod(30, 4, '2024-06-01'),
            '0',
        );

        expect($fringe->regime)->toBe(ItalyFleetFiscalStrategy::RegimeLegacyCo2)
            ->and($fringe->percentage)->toBe($percent)
            ->and($fringe->grossBenefit)->toBe($expected);
    })->with([[55, '25.00', '156.25'], [60, '25.00', '156.25'], [61, '30.00', '187.50'], [160, '30.00', '187.50'], [175, '50.00', '312.50'], [190, '50.00', '312.50'], [191, '60.00', '375.00']]);

    it('needs the CO2 emissions only for the legacy regime', function (): void {
        $strategy = new ItalyFleetFiscalStrategy;

        expect(fn () => $strategy->monthlyFringeBenefit(fiscProfile(['co2GramsPerKm' => null, 'assignmentDate' => Carbon::parse('2024-06-01')]), fiscPeriod(30, 4, '2024-06-01'), '0'))->toThrow(FleetFiscalException::class)
            ->and($strategy->monthlyFringeBenefit(fiscProfile(['co2GramsPerKm' => null]), fiscPeriod(), '0')->grossBenefit)->toBe('312.50');
    });

    it('prorates by the days of assignment and subtracts the withholding, never below zero', function (): void {
        $strategy = new ItalyFleetFiscalStrategy;
        $half = $strategy->monthlyFringeBenefit(fiscProfile(), fiscPeriod(15), '100.00');
        $floor = $strategy->monthlyFringeBenefit(fiscProfile(), fiscPeriod(30), '400.00');

        expect($half->grossBenefit)->toBe('156.25')
            ->and($half->employeeWithholding)->toBe('50.00')
            ->and($half->netBenefit)->toBe('106.25')
            ->and($floor->netBenefit)->toBe('0.00')
            ->and($floor->details['withholding_exceeds_benefit'])->toBeTrue();
    });

    it('fails without an ACI tariff and ignores usages that are not mixed', function (): void {
        $strategy = new ItalyFleetFiscalStrategy;

        expect(fn () => $strategy->monthlyFringeBenefit(fiscProfile(['aciTariffPerKm' => null]), fiscPeriod(), '0'))->toThrow(FleetFiscalException::class)
            ->and($strategy->monthlyFringeBenefit(fiscProfile(['usage' => UsageClassification::UnassignedBusiness]), fiscPeriod(), '0')->regime)->toBe('not_applicable');
    });
});

describe('Italy deductibility', function (): void {
    it('splits VAT and cost by usage', function (UsageClassification $usage, string $vatPercent, string $nonDeductibleVat, string $costPercent, string $deductibleCost): void {
        $split = (new ItalyFleetFiscalStrategy)->expenseDeductibility(fiscProfile(['usage' => $usage]), ExpenseCategory::FuelOrEvCharging, '100.00', '22.00', Carbon::parse('2027-04-10'));

        expect($split->deductibleVatPercent)->toBe($vatPercent)
            ->and($split->nonDeductibleVatAmount)->toBe($nonDeductibleVat)
            ->and($split->deductibleCostPercent)->toBe($costPercent)
            ->and($split->deductibleCostAmount)->toBe($deductibleCost);
    })->with([
        'mixed use' => [UsageClassification::MixedEmployeeAssigned, '40.00', '13.20', '70.00', '79.24'],
        'unassigned' => [UsageClassification::UnassignedBusiness, '40.00', '13.20', '20.00', '22.64'],
        'agent' => [UsageClassification::CommercialAgent, '100.00', '0.00', '80.00', '80.00'],
        'exclusive' => [UsageClassification::ExclusiveBusiness, '100.00', '0.00', '100.00', '100.00'],
    ]);

    it('caps the long term rental installment at a twelfth of the yearly quota', function (): void {
        $split = (new ItalyFleetFiscalStrategy)->expenseDeductibility(
            fiscProfile(['usage' => UsageClassification::UnassignedBusiness, 'acquisition' => AcquisitionType::LongTermRental]),
            ExpenseCategory::LeaseInstallment,
            '500.00',
            '110.00',
            Carbon::parse('2027-04-10'),
        );

        expect($split->capRatio)->toBe('0.5323')->and($split->deductibleCostAmount)->toBe('60.25');
    });

    it('caps a financial lease by the Art. 164 purchase ceiling and leaves fuel uncapped', function (): void {
        $strategy = new ItalyFleetFiscalStrategy;
        $profile = fiscProfile(['usage' => UsageClassification::CommercialAgent, 'acquisition' => AcquisitionType::FinancialLease, 'priceGross' => '51645.68']);
        $lease = $strategy->expenseDeductibility($profile, ExpenseCategory::LeaseInstallment, '1000.00', '0.00', Carbon::parse('2027-04-10'));
        $fuel = $strategy->expenseDeductibility($profile, ExpenseCategory::FuelOrEvCharging, '1000.00', '0.00', Carbon::parse('2027-04-10'));

        expect($lease->capRatio)->toBe('0.5000')->and($lease->deductibleCostAmount)->toBe('400.00')
            ->and($fuel->capRatio)->toBe('1.0000')->and($fuel->deductibleCostAmount)->toBe('800.00');
    });
});

describe('Switzerland', function (): void {
    function fiscSwiss(array $overrides = []): FleetFiscalProfile
    {
        return fiscProfile(['jurisdiction' => FiscalJurisdiction::Switzerland, 'aciTariffPerKm' => null, 'priceNetVat' => '50000.00', 'priceGross' => null, 'currency' => 'CHF', ...$overrides]);
    }

    it('calculates 0.9% of the price excluding VAT per month and the VAT it contains', function (): void {
        $fringe = (new SwitzerlandFleetFiscalStrategy)->monthlyFringeBenefit(fiscSwiss(), fiscPeriod(), '50.00');

        expect($fringe->grossBenefit)->toBe('450.00')
            ->and($fringe->netBenefit)->toBe('400.00')
            ->and($fringe->vatPrivateShare)->toBe('33.72')
            ->and($fringe->currency)->toBe('CHF')
            ->and($fringe->details['salary_certificate_box'])->toBe('2.2');
    });

    it('applies the CHF 150 minimum and prorates partial months', function (): void {
        $strategy = new SwitzerlandFleetFiscalStrategy;
        $minimum = $strategy->monthlyFringeBenefit(fiscSwiss(['priceNetVat' => '10000.00']), fiscPeriod(), '0');
        $partial = $strategy->monthlyFringeBenefit(fiscSwiss(), fiscPeriod(15), '0');

        expect($minimum->grossBenefit)->toBe('150.00')->and($minimum->details['minimum_applied'])->toBeTrue()
            ->and($partial->grossBenefit)->toBe('225.00');
    });

    it('derives the net price from the gross one and requires one of them', function (): void {
        $strategy = new SwitzerlandFleetFiscalStrategy;
        $derived = $strategy->monthlyFringeBenefit(fiscSwiss(['priceNetVat' => null, 'priceGross' => '54050.00']), fiscPeriod(), '0');

        expect($derived->grossBenefit)->toBe('450.00')
            ->and(fn () => $strategy->monthlyFringeBenefit(fiscSwiss(['priceNetVat' => null]), fiscPeriod(), '0'))->toThrow(FleetFiscalException::class);
    });

    it('recovers the input tax in full', function (): void {
        $split = (new SwitzerlandFleetFiscalStrategy)->expenseDeductibility(fiscSwiss(), ExpenseCategory::FuelOrEvCharging, '100.00', '8.10', Carbon::parse('2027-04-10'));

        expect($split->deductibleVatPercent)->toBe('100.00')->and($split->nonDeductibleVatAmount)->toBe('0.00')->and($split->deductibleCostAmount)->toBe('100.00');
    });
});

it('resolves the strategy of the jurisdiction', function (): void {
    $resolver = new FleetFiscalStrategyResolver(new ItalyFleetFiscalStrategy, new SwitzerlandFleetFiscalStrategy);

    expect($resolver->for(FiscalJurisdiction::Italy))->toBeInstanceOf(ItalyFleetFiscalStrategy::class)
        ->and($resolver->for(FiscalJurisdiction::Switzerland))->toBeInstanceOf(SwitzerlandFleetFiscalStrategy::class);
});

it('does exact decimal arithmetic and picks the Art. 164 ceilings of the year', function (): void {
    expect(FleetDecimal::round(FleetDecimal::add('0.1', '0.2')))->toBe('0.30')
        ->and(FleetDecimal::round('2.675'))->toBe('2.68')
        ->and(FleetDecimal::div('1', '0'))->toBe('0.0000000000')
        ->and(FleetFiscalParameters::art164Caps(UsageClassification::UnassignedBusiness, 2030)['purchase'])->toBe('18075.99')
        ->and(FleetFiscalParameters::art164Caps(UsageClassification::CommercialAgent, 2025)['rental_year'])->toBe('5164.57')
        ->and(FleetFiscalParameters::art164Caps(UsageClassification::MixedEmployeeAssigned, 2026))->toBeNull();
});
