<?php

declare(strict_types=1);

use Modules\Payroll\Services\Frontier\Art165TaxCreditCalculatorService;
use Modules\Payroll\Services\Frontier\FrontierRegime;
use Modules\Payroll\Services\Frontier\FrontierRules;

/**
 * @return array<string, mixed>
 */
function art165(string $gross, string $social, string $paid, string $rate = '1', string $other = '0', FrontierRegime $regime = FrontierRegime::New, ?FrontierRules $rules = null): array
{
    return (new Art165TaxCreditCalculatorService)->calculate($regime, $gross, $social, $paid, $rate, $rules ?? new FrontierRules, $other);
}

test('the income above the franchigia is taxed by brackets and the Swiss tax is credited in full', function (): void {
    $statement = art165('80000', '6000', '8000');

    expect($statement['applicable'])->toBeTrue()
        ->and($statement['franchigia_eur'])->toBe('10000.00')
        ->and($statement['taxable_base_eur'])->toBe('64000.00')
        ->and(array_column($statement['irpef']['brackets'], 'amount_eur'))->toBe(['6440.00', '7700.00', '6020.00'])
        ->and($statement['irpef']['gross_due_eur'])->toBe('20160.00')
        ->and($statement['credit_art165_eur'])->toBe('8000.00')
        ->and($statement['residual_irpef_eur'])->toBe('12160.00')
        ->and($statement['excess_credit_eur'])->toBe('0.00');
});

test('the credit never exceeds the IRPEF due and the excess is reported', function (): void {
    $statement = art165('20000', '1500', '3000');

    expect($statement['taxable_base_eur'])->toBe('8500.00')
        ->and($statement['irpef']['gross_due_eur'])->toBe('1955.00')
        ->and($statement['credit_art165_eur'])->toBe('1955.00')
        ->and($statement['residual_irpef_eur'])->toBe('0.00')
        ->and($statement['excess_credit_eur'])->toBe('1045.00');
});

test('an income under the franchigia has no IRPEF and the whole Swiss tax is excess', function (): void {
    $statement = art165('9000', '700', '500');

    expect($statement['taxable_base_eur'])->toBe('0.00')
        ->and($statement['irpef']['gross_due_eur'])->toBe('0.00')
        ->and($statement['credit_art165_eur'])->toBe('0.00')
        ->and($statement['excess_credit_eur'])->toBe('500.00');
});

test('the franchigia is applied after the social contributions and is exactly zeroed at the edge', function (): void {
    expect(art165('11500', '1500', '0')['taxable_base_eur'])->toBe('0.00')
        ->and(art165('11500.01', '1500', '0')['taxable_base_eur'])->toBe('0.01');
});

test('the bracket edges are taxed at the rate of the lower bracket', function (): void {
    expect(art165('38000', '0', '0')['irpef']['gross_due_eur'])->toBe('6440.00')
        ->and(art165('60000', '0', '0')['irpef']['gross_due_eur'])->toBe('14140.00');
});

test('the figures in francs are converted with the exchange rate', function (): void {
    $statement = art165('10000', '1000', '800', '1.05');

    expect($statement['income']['gross_eur'])->toBe('10500.00')
        ->and($statement['income']['social_eur'])->toBe('1050.00')
        ->and($statement['swiss_tax']['paid_eur'])->toBe('840.00')
        ->and($statement['exchange_rate'])->toBe('1.05');
});

test('other Italian income takes part in the brackets and the credit is limited to the share of the Swiss income', function (): void {
    $statement = art165('20000', '1500', '1000', '1', '20000');

    expect($statement['irpef']['gross_due_eur'])->toBe('6615.00')
        ->and($statement['irpef']['attributable_eur'])->toBe('1972.89')
        ->and($statement['credit_art165_eur'])->toBe('1000.00')
        ->and($statement['residual_irpef_eur'])->toBe('5615.00');
});

test('the old regime and the workers not covered have no IRPEF and no credit', function (FrontierRegime $regime): void {
    $statement = art165('80000', '6000', '8000', '1', '0', $regime);

    expect($statement['applicable'])->toBeFalse()
        ->and($statement['taxable_base_eur'])->toBe('0.00')
        ->and($statement['credit_art165_eur'])->toBe('0.00')
        ->and($statement['residual_irpef_eur'])->toBe('0.00')
        ->and($statement['franchigia_eur'])->toBe('0.00')
        ->and($statement['warnings'])->toBe(['regime_not_applicable']);
})->with([FrontierRegime::Old, FrontierRegime::NotCovered]);

test('a franchigia and brackets from the parameters replace the statutory ones', function (): void {
    $rules = new FrontierRules(franchigiaEur: '5000', irpefBrackets: [['upto' => null, 'rate' => '20']]);
    $statement = art165('15000', '0', '0', '1', '0', FrontierRegime::New, $rules);

    expect($statement['taxable_base_eur'])->toBe('10000.00')
        ->and($statement['irpef']['gross_due_eur'])->toBe('2000.00')
        ->and($statement['irpef']['brackets'])->toHaveCount(1);
});
