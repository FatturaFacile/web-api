<?php

declare(strict_types=1);

use Modules\Payroll\Services\Frontier\CrossBorderPayrollCalculatorService;
use Modules\Payroll\Services\Frontier\FrontierRegime;

/**
 * @return array<string, string>
 */
function crossBorderSocial(): array
{
    return ['avs' => '424.00', 'alv' => '88.00', 'nbu' => '0', 'ijm' => '0', 'bvg' => '400.00'];
}

test('an old frontier worker bears the whole Swiss withholding tax', function (): void {
    $result = (new CrossBorderPayrollCalculatorService)->calculate('8000', crossBorderSocial(), '500', FrontierRegime::Old, '80');

    expect($result['swiss_share_percent'])->toBe('100')
        ->and($result['theoretical_tax_100_chf'])->toBe('500.00')
        ->and($result['withheld_tax_chf'])->toBe('500.00')
        ->and($result['social']['total'])->toBe('912.00')
        ->and($result['net_chf'])->toBe('6588.00')
        ->and($result['gross_eur'])->toBeNull();
});

test('a new frontier worker bears 80 percent of the tax and the theoretical 100 percent stays on the payslip', function (): void {
    $result = (new CrossBorderPayrollCalculatorService)->calculate('8000', crossBorderSocial(), '500', FrontierRegime::New, '80');

    expect($result['swiss_share_percent'])->toBe('80')
        ->and($result['theoretical_tax_100_chf'])->toBe('500.00')
        ->and($result['withheld_tax_chf'])->toBe('400.00')
        ->and($result['net_chf'])->toBe('6688.00')
        ->and($result['warnings'])->toBe([]);
});

test('the amounts are converted to euro for the Italian fields', function (): void {
    $result = (new CrossBorderPayrollCalculatorService)->calculate('8000', crossBorderSocial(), '500', FrontierRegime::New, '80', '1.05');

    expect($result['exchange_rate'])->toBe('1.05')
        ->and($result['gross_eur'])->toBe('8400.00')
        ->and($result['social_total_eur'])->toBe('957.60')
        ->and($result['withheld_tax_eur'])->toBe('420.00')
        ->and($result['net_eur'])->toBe('7022.40');
});

test('a worker not covered by the agreement is withheld the ordinary tax', function (): void {
    $result = (new CrossBorderPayrollCalculatorService)->calculate('8000', crossBorderSocial(), '500', FrontierRegime::NotCovered, '80');

    expect($result['withheld_tax_chf'])->toBe('500.00')
        ->and($result['swiss_share_percent'])->toBe('100');
});

test('the social contributions are summed by kind', function (): void {
    $result = (new CrossBorderPayrollCalculatorService)->calculate('10000', ['avs' => '530', 'alv' => '110', 'nbu' => '120', 'ijm' => '50', 'bvg' => '500'], '0', FrontierRegime::Old, '80');

    expect($result['social'])->toBe(['avs' => '530.00', 'alv' => '110.00', 'nbu' => '120.00', 'ijm' => '50.00', 'bvg' => '500.00', 'total' => '1310.00'])
        ->and($result['net_chf'])->toBe('8690.00');
});

test('an odd tax amount is rounded to the cent', function (): void {
    $result = (new CrossBorderPayrollCalculatorService)->calculate('5000', [], '333.33', FrontierRegime::New, '80');

    expect($result['withheld_tax_chf'])->toBe('266.66');
});
