<?php

declare(strict_types=1);

use Modules\StatutoryFinancials\Domain\Rounding\RoundingQuadrature;
use Modules\StatutoryFinancials\Domain\Statement\LineCatalog;
use Modules\StatutoryFinancials\Domain\Statement\LineDefinition;
use Modules\StatutoryFinancials\Support\Money;

function sfLine(string $code, ?string $parent = null, int $sign = 1, int $order = 0, ?array $formula = null, array $schemes = ['test']): LineDefinition
{
    return new LineDefinition(
        code: $code,
        family: 'test',
        statement: 'test',
        variant: 'test',
        parentCode: $parent,
        sign: $sign,
        side: 'none',
        sortOrder: $order,
        schemes: $schemes,
        formula: $formula,
        cfGroup: null,
        xbrlElement: null,
        isRounding: false,
        labels: ['en' => $code],
    );
}

function sfBalanceSheet(): LineCatalog
{
    return new LineCatalog([
        sfLine('BS_A', order: 1),
        sfLine('A1', 'BS_A', order: 2),
        sfLine('A2', 'BS_A', order: 3),
        sfLine('BS_L', order: 4),
        sfLine('L1', 'BS_L', order: 5),
        sfLine('BS_PROFIT', 'BS_L', order: 6),
        sfLine('BS_RESERVE', 'BS_L', order: 7),
    ], 'test');
}

function sfIncomeStatement(): LineCatalog
{
    return new LineCatalog([
        sfLine('IS_REV', order: 1),
        sfLine('R1', 'IS_REV', order: 2),
        sfLine('IS_ROUND_INCOME', 'IS_REV', order: 3),
        sfLine('IS_COST', order: 4),
        sfLine('C1', 'IS_COST', order: 5),
        sfLine('IS_ROUND_COST', 'IS_COST', order: 6),
        sfLine('IS_PROFIT', order: 7, formula: [['IS_REV', 1], ['IS_COST', -1]]),
    ], 'test');
}

test('a catalog keeps only the lines of its scheme and tells leaves from totals', function (): void {
    $catalog = new LineCatalog([
        sfLine('ROOT', order: 1),
        sfLine('LEAF_A', 'ROOT', order: 2),
        sfLine('LEAF_B', 'ROOT', order: 3),
        sfLine('OTHER_SCHEME', 'ROOT', order: 4, schemes: ['other']),
    ], 'test');

    expect($catalog->has('OTHER_SCHEME'))->toBeFalse()
        ->and($catalog->has('LEAF_A'))->toBeTrue()
        ->and($catalog->isLeaf('ROOT'))->toBeFalse()
        ->and($catalog->isLeaf('LEAF_A'))->toBeTrue()
        ->and($catalog->leaves())->toBe(['LEAF_A', 'LEAF_B'])
        ->and($catalog->get('missing'))->toBeNull();
});

test('totals add children by their sign and evaluate formulas', function (): void {
    $catalog = new LineCatalog([
        sfLine('REV', order: 1),
        sfLine('R1', 'REV', order: 2),
        sfLine('R2', 'REV', order: 3),
        sfLine('COST', order: 4),
        sfLine('C1', 'COST', order: 5),
        sfLine('PROFIT', order: 6, formula: [['REV', 1], ['COST', -1]]),
    ], 'test');

    $totals = $catalog->totals(['R1' => '100.25', 'R2' => '20', 'C1' => '40.10']);

    expect(Money::compare($totals['REV'], '120.25'))->toBe(0)
        ->and(Money::compare($totals['COST'], '40.10'))->toBe(0)
        ->and(Money::compare($totals['PROFIT'], '80.15'))->toBe(0);
});

test('resolveLeaf walks up a parent chain and returns null for non-leaf matches', function (): void {
    $catalog = sfBalanceSheet();

    expect($catalog->resolveLeaf('A1', []))->toBe('A1')
        ->and($catalog->resolveLeaf('BS_A', []))->toBeNull()
        ->and($catalog->resolveLeaf('UNKNOWN', []))->toBeNull();
});

test('quadrature rounds to whole units and absorbs the income statement residual in the rounding income line', function (): void {
    $codes = [
        'is_profit' => 'IS_PROFIT', 'is_round_income' => 'IS_ROUND_INCOME', 'is_round_cost' => 'IS_ROUND_COST',
        'bs_profit' => 'BS_PROFIT', 'bs_reserve' => 'BS_RESERVE', 'bs_assets' => 'BS_A', 'bs_liabilities' => 'BS_L',
    ];

    // Exact profit 49.80 rounds to 50; the rounded leaves give 100 - 51 = 49, so +1 goes to the rounding income line.
    $result = (new RoundingQuadrature(0))->apply(
        sfBalanceSheet(),
        sfIncomeStatement(),
        ['A1' => '60.40', 'A2' => '40.40', 'L1' => '51.00'],
        ['R1' => '100.40', 'C1' => '50.60'],
        $codes,
    );

    expect(Money::compare($result->incomeStatementResidual, '1'))->toBe(0)
        ->and($result->incomeStatementLeaves['IS_ROUND_INCOME'])->toBe('1')
        ->and($result->incomeStatementLeaves['IS_ROUND_COST'])->toBe('0')
        ->and(Money::compare($result->incomeStatementTotals['IS_PROFIT'], '50'))->toBe(0)
        ->and($result->balanceSheetLeaves['BS_PROFIT'])->toBe('50');
});

test('quadrature balances the balance sheet by booking the residual into the rounding reserve', function (): void {
    $codes = [
        'is_profit' => 'IS_PROFIT', 'is_round_income' => 'IS_ROUND_INCOME', 'is_round_cost' => 'IS_ROUND_COST',
        'bs_profit' => 'BS_PROFIT', 'bs_reserve' => 'BS_RESERVE', 'bs_assets' => 'BS_A', 'bs_liabilities' => 'BS_L',
    ];

    // Assets round to 100, liabilities to 51 + 50 profit = 101, so the reserve takes -1.
    $result = (new RoundingQuadrature(0))->apply(
        sfBalanceSheet(),
        sfIncomeStatement(),
        ['A1' => '60.40', 'A2' => '40.40', 'L1' => '51.00'],
        ['R1' => '100.40', 'C1' => '50.60'],
        $codes,
    );

    expect(Money::compare($result->balanceSheetResidual, '-1'))->toBe(0)
        ->and($result->balanceSheetLeaves['BS_RESERVE'])->toBe('-1')
        ->and(Money::compare($result->balanceSheetTotals['BS_A'], $result->balanceSheetTotals['BS_L']))->toBe(0);
});

test('quadrature on already whole amounts adds no residual', function (): void {
    $codes = [
        'is_profit' => 'IS_PROFIT', 'is_round_income' => 'IS_ROUND_INCOME', 'is_round_cost' => 'IS_ROUND_COST',
        'bs_profit' => 'BS_PROFIT', 'bs_reserve' => 'BS_RESERVE', 'bs_assets' => 'BS_A', 'bs_liabilities' => 'BS_L',
    ];

    $result = (new RoundingQuadrature(2))->apply(
        sfBalanceSheet(),
        sfIncomeStatement(),
        ['A1' => '60.00', 'A2' => '40.00', 'L1' => '50.00'],
        ['R1' => '100.00', 'C1' => '50.00'],
        $codes,
    );

    expect(Money::isZero($result->incomeStatementResidual))->toBeTrue()
        ->and(Money::isZero($result->balanceSheetResidual))->toBeTrue();
});

test('cash flow quadrature forces the net movement to equal the rounded closing minus opening cash', function (): void {
    $cashFlow = new LineCatalog([
        sfLine('CF_NET', order: 1),
        sfLine('CF1', 'CF_NET', order: 2),
        sfLine('CF2', 'CF_NET', order: 3),
        sfLine('CF_ROUND', 'CF_NET', order: 4),
        sfLine('CF_OPEN', order: 5),
    ], 'test');

    $result = (new RoundingQuadrature(0))->applyCashFlow(
        $cashFlow,
        ['CF1' => '10.40', 'CF2' => '20.40'],
        '100.40',
        '131.20',
        ['opening_line' => 'CF_OPEN', 'rounding' => 'CF_ROUND', 'net_total' => 'CF_NET'],
    );

    // Rounded leaves: 10 + 20 = 30; wanted movement 131 - 100 = 31; residual 1.
    expect(Money::compare($result['residual'], '1'))->toBe(0)
        ->and($result['leaves']['CF_ROUND'])->toBe('1')
        ->and($result['leaves']['CF_OPEN'])->toBe('100')
        ->and(Money::compare($result['totals']['CF_NET'], '31'))->toBe(0);
});
