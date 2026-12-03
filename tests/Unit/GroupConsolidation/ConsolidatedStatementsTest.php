<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Services\BalanceAggregator;
use Modules\GroupConsolidation\Domain\Services\ConsolidationEngine;
use Modules\GroupConsolidation\Domain\Services\StatementBuilder;
use Modules\GroupConsolidation\Domain\Support\Dec;

require_once __DIR__.'/GroupConsolidationUnitSupport.php';

/**
 * Full consolidation of a CHF holding and an EUR subsidiary held at 85%: intercompany receivable, 25% margin on 200 of unsold stock, goodwill, minority.
 *
 * @return array{result: \Modules\GroupConsolidation\Domain\Data\ConsolidationResult, nodes: array<string, \Modules\GroupConsolidation\Domain\Data\NodeInfo>, final: array<string, string>, opening: array<string, string>}
 */
function gcFullConsolidation(): array
{
    $nodes = [
        'H' => gcNode('H', null),
        'S' => gcNode('S', 'H', 'EUR', '85', null, ConsolidationMethod::Full, '2025-01-01', '900', '1000', '0', GoodwillPolicy::Amortize, 5, '24'),
    ];

    $packages = [
        'H' => [
            gcLine('1000', AccountNature::Asset, '500', opening: '400'),
            gcLine('1110', AccountNature::Asset, '1000', 'S', IcTag::Receivable),
            gcLine('1200', AccountNature::Asset, '300'),
            gcLine('1600', AccountNature::Asset, '900'),
            gcLine('3000', AccountNature::Equity, '-2700'),
            gcLine('4000', AccountNature::Revenue, '-500'),
            gcLine('5000', AccountNature::Expense, '500'),
        ],
        'S' => [
            gcLine('1000', AccountNature::Asset, '1800', opening: '700'),
            gcLine('1200', AccountNature::Asset, '400'),
            gcLine('2010', AccountNature::Liability, '-1050', 'H', IcTag::Payable),
            gcLine('3000', AccountNature::Equity, '-100'),
            gcLine('3200', AccountNature::Equity, '-900'),
            gcLine('4000', AccountNature::Revenue, '-600'),
            gcLine('5200', AccountNature::Expense, '450'),
        ],
    ];

    $lots = [['id' => 'L1', 'kind' => LotKind::Inventory, 'seller_id' => 'H', 'buyer_id' => 'S', 'item_reference' => 'X', 'remaining_value' => '200', 'seller_margin_pct' => '25', 'seller_carrying_value' => null, 'useful_life_years' => null, 'years_elapsed' => null, 'buyer_tax_rate_pct' => '24']];

    $result = (new ConsolidationEngine)->run($nodes, $packages, ['S' => new Rates('0.95', '0.97', '0.90', '0.92')], 'CHF', '5', '50', $lots, 2025);

    $aggregator = new BalanceAggregator;
    $entity = $aggregator->entityBalances($result->translations);
    $sets = [$aggregator->aggregate($entity, $nodes)];

    foreach ($result->journals as $journal) {
        $set = [];

        foreach ($journal->lines as $line) {
            $set[$line->accountCode] = Dec::add($set[$line->accountCode] ?? '0', $line->amount);
        }

        $sets[] = $set;
    }

    return ['result' => $result, 'nodes' => $nodes, 'final' => $aggregator->combine(...$sets), 'opening' => $aggregator->openingBalances($result->translations, $nodes)];
}

test('the consolidated trial balance nets to zero after the three phases', function (): void {
    $run = gcFullConsolidation();

    expect(Dec::sum($run['final']))->toBe('0.0000')
        ->and($run['result']->totals['upi'])->toBe('50.0000')
        ->and($run['result']->totals['dta'])->toBe('12.0000')
        ->and($run['result']->totals['goodwill'])->toBe('135.0000');

    // The intercompany receivable and payable are gone.
    expect($run['final'][GroupChart::IcReceivables] ?? '0.0000')->toBe('0.0000')
        ->and($run['final'][GroupChart::IcPayables] ?? '0.0000')->toBe('0.0000')
        ->and($run['final'][GroupChart::InvestmentSubsidiaries] ?? '0.0000')->toBe('0.0000');
});

test('the translation reserve and the minority interests reach the consolidated equity', function (): void {
    $run = gcFullConsolidation();

    // CTA 47 of the entity minus the 15% attributed to third parties (7.05); minority 135 at acquisition + 28.875.
    expect($run['final'][GroupChart::Cta])->toBe('-39.9500')
        ->and($run['final'][GroupChart::NciEquity])->toBe('-163.8750')
        ->and($run['final'][GroupChart::Goodwill])->toBe('135.0000')
        ->and($run['final'][GroupChart::AccumulatedGoodwillAmortization])->toBe('-27.0000')
        ->and($run['final'][GroupChart::DeferredTaxAssets])->toBe('12.0000');
});

test('the statements balance and split the result between group and minority', function (): void {
    $run = gcFullConsolidation();
    $statements = (new StatementBuilder)->build($run['final'], $run['opening']);

    expect($statements['balance_sheet']['is_balanced'])->toBeTrue()
        ->and($statements['balance_sheet']['total_assets'])->toBe($statements['balance_sheet']['total_liabilities_equity'])
        ->and($statements['income_statement']['net_income'])->toBe('78.0000')
        ->and($statements['income_statement']['net_income_nci'])->toBe('21.8250')
        ->and($statements['income_statement']['net_income_group'])->toBe('56.1750');
});

test('the equity statement carries the opening balance, the result, the translation reserve and the closing balance', function (): void {
    $run = gcFullConsolidation();
    $equity = (new StatementBuilder)->build($run['final'], $run['opening'])['equity_changes'];
    $rows = array_column($equity['rows'], null, 'key');

    expect(array_column($equity['columns'], 'key'))->toBe(['share_capital', 'reserves', 'retained', 'cta', 'consolidation_reserve', 'nci'])
        ->and($rows['result']['cells']['retained'])->toBe('56.1750')
        ->and($rows['result']['cells']['nci'])->toBe('21.8250')
        ->and($rows['cta']['cells']['cta'])->toBe('39.9500')
        ->and(array_keys($rows))->toBe(['opening', 'result', 'cta', 'other', 'closing']);

    foreach (['share_capital', 'reserves', 'retained', 'cta', 'consolidation_reserve', 'nci'] as $column) {
        $sum = Dec::sum([$rows['opening']['cells'][$column], $rows['result']['cells'][$column], $rows['cta']['cells'][$column], $rows['other']['cells'][$column]]);
        expect($sum)->toBe($rows['closing']['cells'][$column]);
    }
});

test('the cash flow statement reconciles the change of cash with the exchange rate effect as the balancing item', function (): void {
    $run = gcFullConsolidation();
    $cashFlow = (new StatementBuilder)->build($run['final'], $run['opening'])['cash_flow'];
    $rows = array_column($cashFlow['rows'], 'amount', 'key');

    expect($cashFlow['available'])->toBeTrue()
        ->and($cashFlow['closing_cash'])->toBe('2210.0000')
        ->and($cashFlow['opening_cash'])->toBe('1044.0000')
        ->and($rows['net_change'])->toBe('1166.0000')
        ->and(Dec::sum([$rows['operating'], $rows['investing'], $rows['financing'], $rows['fx_other']]))->toBe($rows['net_change']);
});

test('without opening balances the cash flow statement is not available', function (): void {
    $run = gcFullConsolidation();
    $cashFlow = (new StatementBuilder)->build($run['final'], [])['cash_flow'];

    expect($cashFlow['available'])->toBeFalse()
        ->and($cashFlow['reason_key'])->toBe('CONS.ERR.CASH_FLOW_NO_OPENING')
        ->and($cashFlow['rows'])->toBe([]);
});
