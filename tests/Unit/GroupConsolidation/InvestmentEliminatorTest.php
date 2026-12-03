<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Data\ConsolidationResult;
use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Services\ConsolidationEngine;

require_once __DIR__.'/GroupConsolidationUnitSupport.php';

/**
 * @param  array<string, \Modules\GroupConsolidation\Domain\Data\NodeInfo>  $nodes
 * @param  array<string, list<\Modules\GroupConsolidation\Domain\Data\TrialBalanceLine>>  $packages
 * @param  array<string, Rates>  $rates
 * @param  array<string, array<int, string>>  $impairments
 */
function gcPhase3(array $nodes, array $packages, array $rates = [], array $impairments = [], int $year = 2025): ConsolidationResult
{
    return (new ConsolidationEngine)->run($nodes, $packages, $rates, 'CHF', '5', '50', [], $year, $impairments);
}

/**
 * The EUR subsidiary held 85% from 2025-01-01: cost 900 CHF, book equity at acquisition 1000 EUR at the historical rate 0.90, result 150 EUR.
 *
 * @return array{nodes: array<string, \Modules\GroupConsolidation\Domain\Data\NodeInfo>, packages: array<string, list<\Modules\GroupConsolidation\Domain\Data\TrialBalanceLine>>, rates: array<string, Rates>}
 */
function gcEurSubsidiary(GoodwillPolicy $policy = GoodwillPolicy::Amortize): array
{
    return [
        'nodes' => [
            'H' => gcNode('H', null),
            'S' => gcNode('S', 'H', 'EUR', '85', null, ConsolidationMethod::Full, '2025-01-01', '900', '1000', '0', $policy, $policy === GoodwillPolicy::Amortize ? 5 : null, '24'),
        ],
        'packages' => [
            'H' => [],
            'S' => [
                gcLine('1000', AccountNature::Asset, '1800'),
                gcLine('1200', AccountNature::Asset, '400'),
                gcLine('2000', AccountNature::Liability, '-1050'),
                gcLine('3000', AccountNature::Equity, '-100'),
                gcLine('3200', AccountNature::Equity, '-900'),
                gcLine('4000', AccountNature::Revenue, '-600'),
                gcLine('5200', AccountNature::Expense, '450'),
            ],
        ],
        'rates' => ['S' => new Rates('0.95', '0.97', '0.90', '0.92')],
    ];
}

test('the investment is eliminated against the equity at acquisition and the first consolidation difference is the goodwill', function (): void {
    $input = gcEurSubsidiary();
    $result = gcPhase3($input['nodes'], $input['packages'], $input['rates']);
    $journal = gcPhase($result, 'phase_3_equity_investment');

    // Fair value equity 1000 x 0.90 = 900, group share 85% = 765, cost 900: goodwill 135; minority 15% of 900 = 135.
    expect(gcJournalMap($journal))->toBe(['1600:H' => '-900.0000', '3000:S' => '90.0000', '3200:S' => '810.0000', '3900:S' => '-135.0000', '1700:S' => '135.0000'])
        ->and($journal->isBalanced())->toBeTrue()
        ->and($result->schedules['S']['kind'])->toBe('goodwill')
        ->and($result->schedules['S']['initial_difference'])->toBe('135.0000')
        ->and($result->totals['goodwill'])->toBe('135.0000');
});

test('the goodwill is amortized over the configured years', function (): void {
    $input = gcEurSubsidiary();
    $result = gcPhase3($input['nodes'], $input['packages'], $input['rates']);
    $journal = gcPhase($result, 'phase_3_goodwill_amortization');

    expect(gcJournalMap($journal))->toBe(['5400:S' => '27.0000', '1710:S' => '-27.0000'])
        ->and($result->schedules['S']['rows'][0]['net_book_value'])->toBe('108.0000');
});

test('the 15% of third parties is carved out of the post-acquisition equity, the translation reserve and the result', function (): void {
    $input = gcEurSubsidiary();
    $result = gcPhase3($input['nodes'], $input['packages'], $input['rates']);
    $journal = gcPhase($result, 'phase_3_minority_interest');

    // CTA 47 x 15% = 7.05; result 145.5 x 15% = 21.825; no post-acquisition reserves.
    expect(gcJournalMap($journal))->toBe(['3300:S' => '7.0500', '5900:S' => '21.8250', '3900:S' => '-28.8750'])
        ->and($journal->isBalanced())->toBeTrue()
        ->and($result->totals['nci'])->toBe('163.8750')
        ->and($result->totals['cta'])->toBe('47.0000');
});

test('an impairment-only policy books no amortization but the write-down recorded by the user', function (): void {
    $input = gcEurSubsidiary(GoodwillPolicy::ImpairmentOnly);
    $result = gcPhase3($input['nodes'], $input['packages'], $input['rates'], ['S' => [2025 => '35']]);
    $journal = gcPhase($result, 'phase_3_goodwill_amortization');

    expect(gcJournalMap($journal))->toBe(['5410:S' => '35.0000', '1710:S' => '-35.0000'])
        ->and($result->schedules['S']['rows'][0]['amortization'])->toBe('0.0000')
        ->and($result->schedules['S']['rows'][0]['impairment'])->toBe('35.0000')
        ->and($result->schedules['S']['rows'][0]['net_book_value'])->toBe('100.0000');
});

test('a price below the fair value of the equity is a badwill booked as consolidation reserve and released over the horizon', function (): void {
    $nodes = ['H' => gcNode('H', null), 'S' => gcNode('S', 'H', cost: '800', netEquity: '1000', acquisitionDate: '2025-07-01')];
    $packages = ['H' => [], 'S' => [gcLine('3000', AccountNature::Equity, '-1000'), gcLine('1000', AccountNature::Asset, '1000')]];
    $result = gcPhase3($nodes, $packages);

    expect(gcJournalMap(gcPhase($result, 'phase_3_equity_investment')))->toBe(['1600:H' => '-800.0000', '3000:S' => '1000.0000', '3500:S' => '-200.0000'])
        ->and($result->schedules['S']['kind'])->toBe('badwill')
        ->and(gcJournalMap(gcPhase($result, 'phase_3_goodwill_amortization')))->toBe(['3500:S' => '20.1644', '4910:S' => '-20.1644'])
        ->and($result->totals['goodwill'])->toBe('0.0000');
});

test('a proportional entity is eliminated at its share with the fair value step-up and its deferred tax liability', function (): void {
    $nodes = [
        'H' => gcNode('H', null),
        'S' => gcNode('S', 'H', direct: '50', method: ConsolidationMethod::Proportional, acquisitionDate: '2024-01-01', cost: '700', netEquity: '1000', stepUp: '200', years: 10, tax: '25'),
    ];
    $packages = ['H' => [], 'S' => [gcLine('3000', AccountNature::Equity, '-1000'), gcLine('1000', AccountNature::Asset, '1000')]];
    $result = gcPhase3($nodes, $packages);

    expect(gcJournalMap(gcPhase($result, 'phase_3_equity_investment')))->toBe(['1600:H' => '-700.0000', '3000:S' => '500.0000', '1520:S' => '100.0000', '2200:S' => '-25.0000', '1700:S' => '125.0000'])
        ->and(gcPhase($result, 'phase_3_minority_interest'))->toBeNull()
        ->and(gcJournalMap(gcPhase($result, 'phase_3_goodwill_amortization')))->toBe(['5400:S' => '12.5000', '1710:S' => '-12.5000', '3200:S' => '12.5000']);
});

test('an associate is carried at equity with its share of the result and the goodwill embedded in the investment is amortized', function (): void {
    $nodes = ['H' => gcNode('H', null), 'S' => gcNode('S', 'H', direct: '30', method: ConsolidationMethod::EquityMethod, acquisitionDate: '2025-01-01', cost: '400', netEquity: '1000')];
    $packages = ['H' => [], 'S' => [gcLine('3000', AccountNature::Equity, '-1000'), gcLine('4000', AccountNature::Revenue, '-200'), gcLine('1000', AccountNature::Asset, '1200')]];
    $result = gcPhase3($nodes, $packages);

    expect(gcJournalMap(gcPhase($result, 'phase_3_equity_investment')))->toBe(['1610:S' => '60.0000', '4300:S' => '-60.0000'])
        ->and(gcJournalMap(gcPhase($result, 'phase_3_goodwill_amortization')))->toBe(['4300:S' => '20.0000', '1610:S' => '-20.0000'])
        ->and($result->schedules['S']['initial_difference'])->toBe('100.0000');
});

test('every consolidation journal balances to zero', function (): void {
    $input = gcEurSubsidiary();
    $packages = $input['packages'];
    $packages['H'] = [gcLine('1110', AccountNature::Asset, '1000', 'S', IcTag::Receivable)];
    $packages['S'][] = gcLine('2010', AccountNature::Liability, '-997.5', 'H', IcTag::Payable);
    $result = gcPhase3($input['nodes'], $packages, $input['rates']);

    expect($result->journals)->not->toBeEmpty();

    foreach ($result->journals as $journal) {
        expect($journal->isBalanced())->toBeTrue();
    }
});
