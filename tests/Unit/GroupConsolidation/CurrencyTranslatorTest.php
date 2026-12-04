<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\RateType;
use Modules\GroupConsolidation\Domain\Services\CurrencyTranslator;

require_once __DIR__.'/GroupConsolidationUnitSupport.php';

/**
 * An EUR entity: assets 2200 (cash 1800, inventory 400), liabilities 1050, equity 1000 at the historical rate, result 150 (revenue 600, costs 450).
 *
 * @return list<\Modules\GroupConsolidation\Domain\Data\TrialBalanceLine>
 */
function gcEurTrialBalance(): array
{
    return [
        gcLine('1000', AccountNature::Asset, '1800', opening: '700'),
        gcLine('1200', AccountNature::Asset, '400'),
        gcLine('2000', AccountNature::Liability, '-1050'),
        gcLine('3000', AccountNature::Equity, '-100'),
        gcLine('3200', AccountNature::Equity, '-900'),
        gcLine('4000', AccountNature::Revenue, '-600'),
        gcLine('5200', AccountNature::Expense, '450'),
    ];
}

test('assets and liabilities are translated at the closing rate, the result at the average rate and the equity at the historical rate', function (): void {
    $result = (new CurrencyTranslator)->translate('S', 'EUR', 'CHF', new Rates('0.95', '0.97', '0.90', '0.92'), gcEurTrialBalance());
    $byCode = [];

    foreach ($result->lines as $line) {
        $byCode[$line->accountCode] = $line;
    }

    expect($byCode['1000']->rateType)->toBe(RateType::Closing)
        ->and($byCode['1000']->translated)->toBe('1710.0000')
        ->and($byCode['2000']->translated)->toBe('-997.5000')
        ->and($byCode['3000']->rateType)->toBe(RateType::Historical)
        ->and($byCode['3000']->translated)->toBe('-90.0000')
        ->and($byCode['3200']->translated)->toBe('-810.0000')
        ->and($byCode['4000']->rateType)->toBe(RateType::Average)
        ->and($byCode['4000']->translated)->toBe('-582.0000')
        ->and($byCode['5200']->translated)->toBe('436.5000');
});

test('the cumulative translation adjustment balances the translated trial balance exactly', function (): void {
    $result = (new CurrencyTranslator)->translate('S', 'EUR', 'CHF', new Rates('0.95', '0.97', '0.90', '0.92'), gcEurTrialBalance());

    // net assets at closing 2090 - 997.5 = 1092.5; equity at historical 900; result at average 145.5; CTA = 1092.5 - 900 - 145.5.
    expect($result->assets)->toBe('2090.0000')
        ->and($result->liabilities)->toBe('997.5000')
        ->and($result->equity)->toBe('900.0000')
        ->and($result->netIncome)->toBe('145.5000')
        ->and($result->netAssetsClosing)->toBe('1092.5000')
        ->and($result->cta)->toBe('47.0000')
        ->and($result->ctaBalance())->toBe('-47.0000');

    $sum = '0.0000';

    foreach ($result->lines as $line) {
        $sum = bcadd($sum, $line->translated, 4);
    }

    expect(bcadd($sum, $result->ctaBalance(), 4))->toBe('0.0000');
});

test('a negative adjustment is a debit reserve', function (): void {
    $result = (new CurrencyTranslator)->translate('S', 'EUR', 'CHF', new Rates('0.85', '0.97', '0.90', null), gcEurTrialBalance());

    expect(bccomp($result->cta, '0', 4))->toBe(-1)
        ->and(bccomp($result->ctaBalance(), '0', 4))->toBe(1);
});

test('an entity in the presentation currency is not translated and has no adjustment', function (): void {
    $result = (new CurrencyTranslator)->translate('H', 'CHF', 'CHF', new Rates('0.5', '0.5', '0.5'), gcEurTrialBalance());

    expect($result->cta)->toBe('0.0000')
        ->and($result->lines[0]->translated)->toBe('1800.0000')
        ->and($result->rates->closing)->toBe('1.00000000');
});

test('opening balances of the balance sheet are translated at the opening rate and memo lines at the closing rate', function (): void {
    $lines = [...gcEurTrialBalance(), gcLine('1210', AccountNature::Asset, '100', 'H', \Modules\GroupConsolidation\Domain\Enums\IcTag::InTransit)];
    $result = (new CurrencyTranslator)->translate('S', 'EUR', 'CHF', new Rates('0.95', '0.97', '0.90', '0.92'), $lines);

    expect($result->openingLines)->toHaveCount(1)
        ->and($result->openingLines[0]->translated)->toBe('644.0000')
        ->and($result->openingLines[0]->rateType)->toBe(RateType::Opening)
        ->and($result->assets)->toBe('2090.0000');

    $memo = array_values(array_filter($result->lines, static fn ($line): bool => $line->isMemo()));
    expect($memo[0]->translated)->toBe('95.0000');
});
