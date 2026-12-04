<?php

declare(strict_types=1);

use Modules\MultiBranch\Domain\Services\Art36SettlementCalculator;

test('an activity deducts the VAT on purchases at its pro-rata percentage', function (): void {
    $settlement = Art36SettlementCalculator::settleActivity(10000.0, 4000.0, 2200.0, 880.0, 60.0);

    expect($settlement['vp4_output_vat'])->toBe(2200.0)
        ->and($settlement['vp5_input_vat_registered'])->toBe(880.0)
        ->and($settlement['vp5_input_vat_deducted'])->toBe(528.0)
        ->and($settlement['input_vat_not_deductible'])->toBe(352.0)
        ->and($settlement['vp6_period_balance'])->toBe(1672.0)
        ->and($settlement['balance'])->toBe(1672.0);
});

test('the VAT on purchases of a line that already carries the pro-rata is not reduced twice', function (): void {
    // 100 of input VAT at 60% pro-rata plus 50 already deducted (an internal transfer received).
    $settlement = Art36SettlementCalculator::settleActivity(0.0, 0.0, 0.0, 100.0, 60.0, 0.0, 0.0, 50.0);

    expect($settlement['vp5_input_vat_registered'])->toBe(150.0)
        ->and($settlement['vp5_input_vat_deducted'])->toBe(110.0)
        ->and($settlement['vp6_period_balance'])->toBe(-110.0);
});

test('a credit and a debit of two activities are summed into one payment', function (): void {
    $retail = Art36SettlementCalculator::settleActivity(10000.0, 0.0, 2200.0, 500.0, 100.0);
    $rental = Art36SettlementCalculator::settleActivity(1000.0, 8000.0, 220.0, 1760.0, 100.0);

    $result = Art36SettlementCalculator::consolidate([$retail, $rental], 'monthly', 3);

    // 1700 due by the retail activity, 1540 credit of the rental one.
    expect($retail['balance'])->toBe(1700.0)
        ->and($rental['balance'])->toBe(-1540.0)
        ->and($result['vp']['vp4_output_vat'])->toBe(2420.0)
        ->and($result['vp']['vp5_input_vat_deducted'])->toBe(2260.0)
        ->and($result['vp']['vp2_sales_taxable'])->toBe(11000.0)
        ->and($result['vp']['vp3_purchases_taxable'])->toBe(8000.0)
        ->and($result['vp']['vp14_vat_due'])->toBe(160.0)
        ->and($result['f24']['tax_code'])->toBe('6003')
        ->and($result['f24']['amount_due'])->toBe(160.0)
        ->and($result['f24']['payable'])->toBeTrue();
});

test('a total credit is carried forward and not paid', function (): void {
    $settlement = Art36SettlementCalculator::settleActivity(0.0, 1000.0, 0.0, 220.0, 100.0);
    $result = Art36SettlementCalculator::consolidate([$settlement], 'monthly', 5);

    expect($result['vp']['vp14_vat_credit'])->toBe(220.0)
        ->and($result['f24']['amount_due'])->toBe(0.0)
        ->and($result['f24']['amount_credit'])->toBe(220.0)
        ->and($result['f24']['payable'])->toBeFalse();
});

test('the credit of the previous period is used before paying', function (): void {
    $settlement = Art36SettlementCalculator::settleActivity(1000.0, 0.0, 220.0, 0.0, 100.0);

    $result = Art36SettlementCalculator::consolidate([$settlement], 'monthly', 6, 0.0, 120.0);

    expect($result['vp']['vp8_credit_carried_forward'])->toBe(120.0)
        ->and($result['f24']['amount_due'])->toBe(100.0);
});

test('a debit below the minimum is not paid and is carried to the next period', function (): void {
    $settlement = Art36SettlementCalculator::settleActivity(100.0, 0.0, 20.0, 0.0, 100.0);
    $result = Art36SettlementCalculator::consolidate([$settlement], 'monthly', 2);

    expect($result['f24']['payable'])->toBeFalse()
        ->and($result['f24']['amount_due'])->toBe(0.0)
        ->and($result['f24']['carried_forward_debit'])->toBe(20.0);

    $next = Art36SettlementCalculator::consolidate([Art36SettlementCalculator::settleActivity(100.0, 0.0, 20.0, 0.0, 100.0)], 'monthly', 3, 20.0);

    expect($next['f24']['amount_due'])->toBe(40.0)
        ->and($next['vp']['vp7_debit_carried_forward'])->toBe(20.0);
});

test('a quarterly payer adds one percent interest in the first three quarters only', function (): void {
    $settlement = Art36SettlementCalculator::settleActivity(10000.0, 0.0, 1000.0, 0.0, 100.0);

    $second = Art36SettlementCalculator::consolidate([$settlement], 'quarterly', 2);
    $fourth = Art36SettlementCalculator::consolidate([$settlement], 'quarterly', 4);

    expect($second['vp']['vp11_interest'])->toBe(10.0)
        ->and($second['f24']['amount_due'])->toBe(1010.0)
        ->and($second['f24']['tax_code'])->toBe('6032')
        ->and($fourth['vp']['vp11_interest'])->toBe(0.0)
        ->and($fourth['f24']['amount_due'])->toBe(1000.0)
        ->and($fourth['f24']['tax_code'])->toBe('6099');
});

test('the F24 tax codes of the periodic VAT payments', function (): void {
    expect(Art36SettlementCalculator::f24TaxCode('monthly', 1))->toBe('6001')
        ->and(Art36SettlementCalculator::f24TaxCode('monthly', 12))->toBe('6012')
        ->and(Art36SettlementCalculator::f24TaxCode('quarterly', 1))->toBe('6031')
        ->and(Art36SettlementCalculator::f24TaxCode('quarterly', 3))->toBe('6033');
});

test('the amounts are computed in cents without float drift', function (): void {
    $settlement = Art36SettlementCalculator::settleActivity(0.0, 0.0, 0.3, 0.1, 100.0);

    expect($settlement['balance'])->toBe(0.2);
});
