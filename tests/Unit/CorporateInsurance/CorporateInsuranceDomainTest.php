<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\CorporateInsurance\Domain\Enums\GeographicZone;
use Modules\CorporateInsurance\Domain\Enums\PolicyCategory;
use Modules\CorporateInsurance\Domain\Services\CancellationAlertCalculator;
use Modules\CorporateInsurance\Domain\Services\ClaimSettlementCalculator;
use Modules\CorporateInsurance\Domain\Services\DeferralScheduleBuilder;
use Modules\CorporateInsurance\Domain\Services\GeographicZoneResolver;
use Modules\CorporateInsurance\Domain\Services\Money;
use Modules\CorporateInsurance\Domain\Services\PolicyTaxCalculator;
use Modules\CorporateInsurance\Domain\Services\PremiumAdjustmentCalculator;

/**
 * @return array<string, mixed>
 */
function ciConfig(): array
{
    return require dirname(__DIR__, 3).'/config/corporate_insurance.php';
}

function ciTaxCalculator(): PolicyTaxCalculator
{
    return new PolicyTaxCalculator(ciConfig()['tax_rates']);
}

test('money rounds half up to two decimals, symmetric for negative amounts', function (): void {
    expect(Money::round('10.005'))->toBe('10.01')
        ->and(Money::round('10.004'))->toBe('10.00')
        ->and(Money::round('-10.005'))->toBe('-10.01')
        ->and(Money::round('-0.004'))->toBe('0.00')
        ->and(Money::round(12))->toBe('12.00')
        ->and(Money::round(1245.945))->toBe('1245.95')
        ->and(Money::normalize(null))->toBe('0');
});

test('the Italian insurance tax depends on the category and the Swiss stamp duty is 5% (nil on the social insurance)', function (): void {
    $taxes = ciTaxCalculator();

    expect($taxes->breakdown('10000', 'IT', 'RCT_RCO'))->toBe(['net_premium' => '10000.00', 'tax_rate' => '22.250', 'tax_amount' => '2225.00', 'gross_premium' => '12225.00'])
        ->and($taxes->breakdown('10000', 'IT', 'GOODS_IN_TRANSIT')['tax_amount'])->toBe('250.00')
        ->and($taxes->breakdown('10000', 'IT', 'ELECTRONICS')['tax_amount'])->toBe('2125.00')
        ->and($taxes->breakdown('10000', 'CH', 'PROPERTY_ALL_RISKS'))->toBe(['net_premium' => '10000.00', 'tax_rate' => '5.000', 'tax_amount' => '500.00', 'gross_premium' => '10500.00'])
        ->and($taxes->breakdown('10000', 'CH', 'LAINF_UVG')['tax_amount'])->toBe('0.00')
        ->and($taxes->breakdown('10000', 'CH', 'IGM_KTG')['gross_premium'])->toBe('10000.00')
        // An explicit rate wins over the preset.
        ->and($taxes->breakdown('10000', 'CH', 'OTHER', '2.5')['tax_amount'])->toBe('250.00')
        // A credit carries a negative tax.
        ->and($taxes->breakdown('-2000', 'CH', 'OTHER')['tax_amount'])->toBe('-100.00')
        // Premiums are VAT exempt in both countries.
        ->and(ciConfig()['vat_exemption'])->toBe(['IT' => 'ART_10_N_2_DPR_633_72', 'CH' => 'ART_21_CPV_2_N_18_LIVA']);
});

test('every policy category has a tax preset in both jurisdictions', function (): void {
    foreach (['IT', 'CH'] as $jurisdiction) {
        foreach (PolicyCategory::values() as $category) {
            expect(ciConfig()['tax_rates'][$jurisdiction])->toHaveKey($category);
        }
    }
});

test('the cancellation alert is the tightest threshold the days to the notice deadline fall within', function (): void {
    $alerts = new CancellationAlertCalculator;
    $today = CarbonImmutable::parse('2027-01-18');
    $evaluate = static fn (string $expiration, int $notice = 60): array => $alerts->evaluate(CarbonImmutable::parse($expiration), $notice, [90, 60, 30], true, $today);

    // Expiration 2027-04-10, 60 days notice: deadline 2027-02-09, 22 days away.
    $near = $evaluate('2027-04-10');
    expect($near['notice_deadline'])->toBe('2027-02-09')
        ->and($near['days_to_deadline'])->toBe(22)
        ->and($near['days_to_expiration'])->toBe(82)
        ->and($near['alert_level'])->toBe(30)
        ->and($near['lapsed'])->toBeFalse()
        ->and($evaluate('2027-05-15')['alert_level'])->toBe(60)
        ->and($evaluate('2027-06-10')['alert_level'])->toBe(90)
        ->and($evaluate('2027-06-20')['alert_level'])->toBeNull()
        // On the day of the deadline there is still time.
        ->and($evaluate('2027-03-19')['alert_level'])->toBe(30)
        ->and($evaluate('2027-03-19')['days_to_deadline'])->toBe(0);

    $lapsed = $evaluate('2027-02-20');
    expect($lapsed['lapsed'])->toBeTrue()->and($lapsed['alert_level'])->toBeNull()->and($lapsed['days_to_deadline'])->toBe(-27);

    // A 90 day notice moves the deadline earlier.
    expect($evaluate('2027-04-10', 90)['notice_deadline'])->toBe('2027-01-10')->and($evaluate('2027-04-10', 90)['lapsed'])->toBeTrue();
});

test('the competence plan splits by calendar month pro rata temporis and always adds up to the total', function (): void {
    $builder = new DeferralScheduleBuilder;
    $sum = static fn (array $rows): string => array_reduce($rows, static fn (string $carry, array $row): string => bcadd($carry, $row['amount'], 2), '0.00');

    $year = $builder->build(CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2028-01-01'), '14670.00');
    expect($year)->toHaveCount(12)
        ->and($year[0])->toBe(['period_start' => '2027-01-01', 'period_end' => '2027-01-31', 'fiscal_year' => 2027, 'days' => 31, 'total_days' => 365, 'amount' => '1245.95'])
        ->and($year[1]['days'])->toBe(28)
        ->and($year[11]['period_end'])->toBe('2027-12-31')
        ->and($sum($year))->toBe('14670.00');

    // Mid-month start and end: partial first and last months.
    $odd = $builder->build(CarbonImmutable::parse('2027-03-15'), CarbonImmutable::parse('2028-03-15'), '1000.00');
    expect($odd)->toHaveCount(13)
        ->and($odd[0]['days'])->toBe(17)
        ->and($odd[12]['days'])->toBe(14)
        ->and($sum($odd))->toBe('1000.00');

    // Three years over leap years: the sum is exact and the fiscal years split at 31 December.
    $multi = $builder->build(CarbonImmutable::parse('2026-07-01'), CarbonImmutable::parse('2029-07-01'), '30000.00');
    $byYear = [];
    foreach ($multi as $row) {
        $byYear[$row['fiscal_year']] = bcadd($byYear[$row['fiscal_year']] ?? '0.00', $row['amount'], 2);
    }
    expect(array_keys($byYear))->toBe([2026, 2027, 2028, 2029])
        ->and($sum($multi))->toBe('30000.00')
        ->and($multi[0]['total_days'])->toBe(1096);

    expect($builder->build(CarbonImmutable::parse('2027-01-01'), CarbonImmutable::parse('2027-01-01'), '100.00'))->toBe([]);
});

test('the final premium is the declared base times the rate, never below the minimum, and the tax follows the adjustment', function (): void {
    $calculator = new PremiumAdjustmentCalculator(ciTaxCalculator());

    // Revenue by zone, 6 per mille for the USA and Canada.
    $result = $calculator->calculate(['CH' => '1000000', 'EU' => '500000', 'USA_CANADA' => '200000'], '2.5', ['USA_CANADA' => '6'], '2000', '3000', 'CH', 'RCT_RCO', null);
    expect(array_column($result['components'], 'premium', 'key'))->toBe(['CH' => '2500.00', 'EU' => '1250.00', 'USA_CANADA' => '1200.00'])
        ->and($result['declared_base'])->toBe('1700000.00')
        ->and($result['computed_premium'])->toBe('4950.00')
        ->and($result['minimum_applied'])->toBeFalse()
        ->and($result['final_premium'])->toBe('4950.00')
        ->and($result['adjustment_delta'])->toBe('1950.00')
        ->and($result['tax_amount'])->toBe('97.50')
        ->and($result['gross_delta'])->toBe('2047.50')
        ->and($result['direction'])->toBe('payable');

    // The minimum guaranteed premium is the floor: a credit against the provisional premium.
    $floor = $calculator->calculate(['CH' => '100000'], '2.5', [], '2000', '3000', 'CH', 'RCT_RCO', null);
    expect($floor['computed_premium'])->toBe('250.00')
        ->and($floor['minimum_applied'])->toBeTrue()
        ->and($floor['final_premium'])->toBe('2000.00')
        ->and($floor['adjustment_delta'])->toBe('-1000.00')
        ->and($floor['tax_amount'])->toBe('-50.00')
        ->and($floor['gross_delta'])->toBe('-1050.00')
        ->and($floor['direction'])->toBe('credit');

    // Italian insurance tax on the adjustment, with an explicit rate.
    $italy = $calculator->calculate(['TOTAL' => '800000'], '1.5', [], '500', '1000', 'IT', 'PROPERTY_ALL_RISKS', '22.25');
    expect($italy['final_premium'])->toBe('1200.00')->and($italy['adjustment_delta'])->toBe('200.00')->and($italy['tax_amount'])->toBe('44.50');

    // The premium equal to the provisional one is a nil adjustment.
    expect($calculator->calculate(['TOTAL' => '1000000'], '3', [], '0', '3000', 'CH', 'OTHER', null)['adjustment_delta'])->toBe('0.00');
});

test('the claim settlement applies the deductible, the uncovered share with its minimum and cap, then the ceiling', function (): void {
    $settlement = new ClaimSettlementCalculator;

    $normal = $settlement->settle('50000', '1000', '10', '2000', '10000', '5000000');
    expect($normal)->toBe(['recognized' => '50000.00', 'deductible' => '1000.00', 'uncovered' => '4900.00', 'retained' => '5900.00', 'limit' => '5000000.00', 'limit_applied' => false, 'net_indemnity' => '44100.00']);

    // Minimum and maximum of the uncovered share.
    expect($settlement->settle('5000', '1000', '10', '2000', '10000', null)['uncovered'])->toBe('2000.00')
        ->and($settlement->settle('200000', '1000', '10', '2000', '10000', null)['uncovered'])->toBe('10000.00')
        ->and($settlement->settle('200000', '1000', '10', '2000', null, null)['uncovered'])->toBe('19900.00')
        // The uncovered share never exceeds what is left after the deductible.
        ->and($settlement->settle('1500', '1000', '10', '2000', null, null)['net_indemnity'])->toBe('0.00');

    // Deductible only, uncovered share only.
    expect($settlement->settle('8000', '500', '0', '0', null, null)['net_indemnity'])->toBe('7500.00')
        ->and($settlement->settle('8000', '0', '20', '0', null, null)['net_indemnity'])->toBe('6400.00');

    // The ceiling caps the indemnity, the company bears the rest.
    $capped = $settlement->settle('50000', '0', '10', '2000', null, '20000');
    expect($capped['net_indemnity'])->toBe('20000.00')->and($capped['limit_applied'])->toBeTrue()->and($capped['retained'])->toBe('30000.00');

    // A damage under the deductible is borne in full.
    $small = $settlement->settle('800', '1000', '0', '0', null, null);
    expect($small['deductible'])->toBe('800.00')->and($small['net_indemnity'])->toBe('0.00')->and($small['retained'])->toBe('800.00');
});

test('revenue countries map to the zones of the declaration', function (): void {
    $zones = new GeographicZoneResolver(ciConfig()['eu_countries'], ciConfig()['north_america_countries']);

    expect($zones->resolve('ch', GeographicZone::Italy))->toBe(GeographicZone::Switzerland)
        ->and($zones->resolve('IT', GeographicZone::Switzerland))->toBe(GeographicZone::Italy)
        ->and($zones->resolve('DE', GeographicZone::Switzerland))->toBe(GeographicZone::Eu)
        ->and($zones->resolve('FR', GeographicZone::Switzerland))->toBe(GeographicZone::Eu)
        ->and($zones->resolve('US', GeographicZone::Switzerland))->toBe(GeographicZone::UsaCanada)
        ->and($zones->resolve('ca', GeographicZone::Switzerland))->toBe(GeographicZone::UsaCanada)
        ->and($zones->resolve('JP', GeographicZone::Switzerland))->toBe(GeographicZone::RestOfWorld)
        ->and($zones->resolve('GB', GeographicZone::Switzerland))->toBe(GeographicZone::RestOfWorld)
        // A customer without country falls back to the home zone of the policy.
        ->and($zones->resolve(null, GeographicZone::Italy))->toBe(GeographicZone::Italy)
        ->and($zones->resolve('  ', GeographicZone::Switzerland))->toBe(GeographicZone::Switzerland);
});
