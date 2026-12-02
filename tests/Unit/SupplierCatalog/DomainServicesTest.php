<?php

declare(strict_types=1);

use Modules\SupplierCatalog\Domain\Services\DiscountResolver;
use Modules\SupplierCatalog\Domain\Services\Gtin;
use Modules\SupplierCatalog\Domain\Services\PriceCalculator;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use Modules\SupplierCatalog\Domain\Values\DiscountRule;

it('divides the list price by the price unit before the discounts (METEL / ELDAS multipliers 1, 100, 1000)', function (): void {
    expect(PriceCalculator::unitList(10000.0, 100))->toBe(100.0)
        ->and(PriceCalculator::unitList(2500.0, 1000))->toBe(2.5)
        ->and(PriceCalculator::unitList(12.5, 1))->toBe(12.5);
});

it('applies the three discounts in cascade, not added up', function (): void {
    expect(PriceCalculator::cascade(100.0, [10.0, 10.0, 10.0]))->toEqualWithDelta(72.9, 0.0001)
        ->and(PriceCalculator::net(10000.0, 100, false, new DiscountRule(40, 10, 0)))->toBe(54.0)
        ->and(PriceCalculator::net(1000.0, 1000, false, new DiscountRule(50, 20, 10)))->toBe(0.36);
});

it('ignores the discounts of a net price list and prefers the fixed net price of a rule', function (): void {
    expect(PriceCalculator::net(10000.0, 100, true, new DiscountRule(40, 10, 0)))->toBe(100.0)
        ->and(PriceCalculator::net(10000.0, 100, false, new DiscountRule(40, 10, 0, 12.5)))->toBe(12.5)
        ->and(PriceCalculator::net(1000.0, 1, false, new DiscountRule(0, 0, 0, null, 10)))->toBe(100.0)
        ->and(PriceCalculator::net(80.0, 1, false, null))->toBe(80.0);
});

it('measures a price change as a percentage and treats a first price as +100 percent', function (): void {
    expect(PriceCalculator::deltaPercent(100.0, 105.0))->toBe(5.0)
        ->and(PriceCalculator::deltaPercent(50.0, 40.0))->toBe(-20.0)
        ->and(PriceCalculator::deltaPercent(0.0, 9.0))->toBe(100.0)
        ->and(PriceCalculator::deltaPercent(0.0, 0.0))->toBe(0.0);
});

it('keeps the margin, or the absolute profit, when the cost rises', function (): void {
    // cost 60, sale 100: 40 % margin on sales. The cost rises to 72: the sale price follows the same margin.
    expect(PriceCalculator::salePreservingMargin(60.0, 100.0, 72.0))->toBe(120.0)
        ->and(PriceCalculator::salePreservingAmount(60.0, 100.0, 72.0))->toBe(112.0)
        ->and(PriceCalculator::salePreservingMargin(60.0, 0.0, 72.0))->toBeNull()
        ->and(PriceCalculator::salePreservingAmount(60.0, 0.0, 72.0))->toBeNull();
});

it('normalizes a GTIN to 8, 12, 13 or 14 digits and checks its digit', function (): void {
    expect(Gtin::normalize(' 4006381333931 '))->toBe('4006381333931')
        ->and(Gtin::normalize('0 4006 3813 33931'))->toBe('04006381333931')
        ->and(Gtin::normalize('123456'))->toBe('00123456')
        ->and(Gtin::normalize('000000'))->toBeNull()
        ->and(Gtin::normalize('123456789012345'))->toBeNull()
        ->and(Gtin::normalize(null))->toBeNull()
        ->and(Gtin::isValid('4006381333931'))->toBeTrue()
        ->and(Gtin::isValid('4006381333932'))->toBeFalse()
        ->and(Gtin::isValid('12345670'))->toBeTrue();
});

it('lists every zero padded spelling of a GTIN so the same article matches across suppliers', function (): void {
    expect(Gtin::variants('4006381333931'))->toBe(['4006381333931', '04006381333931'])
        ->and(Gtin::variants('04006381333931'))->toBe(['4006381333931', '04006381333931'])
        ->and(Gtin::variants('12345670'))->toBe(['12345670', '000012345670', '0000012345670', '00000012345670'])
        ->and(Gtin::variants('abc'))->toBe([]);
});

it('reads decimals written in any locale and the units of the supplier files', function (): void {
    expect(TextNormalizer::decimal('1.234,56'))->toBe(1234.56)
        ->and(TextNormalizer::decimal('1,234.56'))->toBe(1234.56)
        ->and(TextNormalizer::decimal('1234,5'))->toBe(1234.5)
        ->and(TextNormalizer::decimal("1'250.00"))->toBe(1250.0)
        ->and(TextNormalizer::decimal('12.345.678'))->toBe(12345678.0)
        ->and(TextNormalizer::decimal('abc'))->toBeNull()
        ->and(TextNormalizer::unit('Stk'))->toBe('PCE')
        ->and(TextNormalizer::unit('mt'))->toBe('MTR')
        ->and(TextNormalizer::unit('xyz'))->toBe('XYZ')
        ->and(TextNormalizer::priceUnit('100'))->toBe(100)
        ->and(TextNormalizer::priceUnit(7))->toBe(1)
        ->and(TextNormalizer::mpnKey('ab-12 / x'))->toBe('AB12X')
        ->and(TextNormalizer::mpnKey('---'))->toBeNull()
        ->and(TextNormalizer::date('31.12.2027'))->toBe('2027-12-31')
        ->and(TextNormalizer::date('20270105'))->toBe('2027-01-05')
        ->and(TextNormalizer::date('nope'))->toBeNull();
});

it('finds the discount of an article: family of the brand first, then the bare family, the manufacturer, the merchandise group', function (): void {
    $resolver = new DiscountResolver([
        ['rule_type' => 'family', 'code' => 'ABB:F1', 'discount_1' => 45, 'discount_2' => 5, 'discount_3' => 0],
        ['rule_type' => 'family', 'code' => 'F1', 'discount_1' => 30, 'discount_2' => 0, 'discount_3' => 0],
        ['rule_type' => 'manufacturer', 'code' => 'LUMINA', 'discount_1' => 20, 'discount_2' => 0, 'discount_3' => 0],
        ['rule_type' => 'merchandise_group', 'code' => 'G10', 'discount_1' => 10, 'discount_2' => 0, 'discount_3' => 0],
    ]);

    expect($resolver->resolve('F1', ['ABB'], 'G10', '2027-06-01')?->chain())->toBe([45.0, 5.0, 0.0])
        ->and($resolver->resolve('F1', [null, 'Schneider'], 'G10', '2027-06-01')?->chain())->toBe([30.0, 0.0, 0.0])
        ->and($resolver->resolve(null, ['lumina'], 'G10', '2027-06-01')?->chain())->toBe([20.0, 0.0, 0.0])
        ->and($resolver->resolve(null, [], 'g10', '2027-06-01')?->chain())->toBe([10.0, 0.0, 0.0])
        ->and($resolver->resolve('ZZ', [], null, '2027-06-01'))->toBeNull();
});

it('honours the validity period of a rule and ignores inactive rules', function (): void {
    $resolver = new DiscountResolver([
        ['rule_type' => 'family', 'code' => 'F1', 'discount_1' => 10, 'valid_from' => '2027-01-01', 'valid_until' => '2027-06-30'],
        ['rule_type' => 'family', 'code' => 'F1', 'discount_1' => 15, 'valid_from' => '2027-07-01', 'valid_until' => null],
        ['rule_type' => 'family', 'code' => 'F2', 'discount_1' => 50, 'is_active' => false],
    ]);

    expect($resolver->resolve('F1', [], null, '2027-03-01')?->discount1)->toBe(10.0)
        ->and($resolver->resolve('F1', [], null, '2027-09-01')?->discount1)->toBe(15.0)
        ->and($resolver->resolve('F1', [], null, '2026-12-31'))->toBeNull()
        ->and($resolver->resolve('F2', [], null, '2027-03-01'))->toBeNull()
        ->and((new DiscountResolver)->isEmpty())->toBeTrue();
});
