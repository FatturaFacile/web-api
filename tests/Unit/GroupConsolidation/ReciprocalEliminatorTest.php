<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Services\ConsolidationEngine;

require_once __DIR__.'/GroupConsolidationUnitSupport.php';

/**
 * @param  array<string, list<\Modules\GroupConsolidation\Domain\Data\TrialBalanceLine>>  $packages
 * @param  array<string, \Modules\GroupConsolidation\Domain\Data\NodeInfo>|null  $nodes
 */
function gcReciprocal(array $packages, ?array $nodes = null, string $fxTolerance = '5', string $transitTolerance = '50'): \Modules\GroupConsolidation\Domain\Data\ConsolidationResult
{
    return (new ConsolidationEngine)->run($nodes ?? ['H' => gcNode('H', null), 'S' => gcNode('S')], $packages, [], 'CHF', $fxTolerance, $transitTolerance, [], 2025);
}

test('matching receivable and payable are eliminated without a difference', function (): void {
    $result = gcReciprocal([
        'H' => [gcLine('1110', AccountNature::Asset, '1000', 'S', IcTag::Receivable)],
        'S' => [gcLine('2010', AccountNature::Liability, '-1000', 'H', IcTag::Payable)],
    ]);

    $journal = gcPhase($result, 'phase_1_reciprocal');

    expect($journal)->not->toBeNull()
        ->and(gcJournalMap($journal))->toBe(['1110:H' => '-1000.0000', '2010:S' => '1000.0000'])
        ->and($journal->isBalanced())->toBeTrue()
        ->and($result->pairs[0]['status'])->toBe('matched');
});

test('a small difference between the sides is reconciled to the elimination difference account within the tolerance', function (): void {
    $result = gcReciprocal([
        'H' => [gcLine('1110', AccountNature::Asset, '1000', 'S', IcTag::Receivable)],
        'S' => [gcLine('2010', AccountNature::Liability, '-997.5', 'H', IcTag::Payable)],
    ]);

    $journal = gcPhase($result, 'phase_1_in_transit_fx');

    expect(gcJournalMap($journal))->toBe(['1110:H' => '-1000.0000', '2010:S' => '997.5000', '6900:S' => '2.5000'])
        ->and($journal->isBalanced())->toBeTrue()
        ->and($result->pairs[0]['status'])->toBe('within_tolerance')
        ->and($result->pairs[0]['fx_difference'])->toBe('2.5000')
        ->and($result->warnings)->toBe([]);
});

test('goods in transit reported by a party explain a receivable the buyer has not booked yet', function (): void {
    $result = gcReciprocal([
        'H' => [gcLine('1110', AccountNature::Asset, '1000', 'S', IcTag::Receivable)],
        'S' => [gcLine('1210', AccountNature::Asset, '1000', 'H', IcTag::InTransit)],
    ]);

    $journal = gcPhase($result, 'phase_1_in_transit_fx');

    expect(gcJournalMap($journal))->toBe(['1110:H' => '-1000.0000', '1210:S' => '1000.0000'])
        ->and($result->pairs[0]['status'])->toBe('in_transit')
        ->and($result->pairs[0]['in_transit'])->toBe('1000.0000')
        ->and($result->pairs[0]['residual'])->toBe('0.0000');
});

test('a difference above the tolerance is flagged as a variance and booked on the difference account', function (): void {
    $result = gcReciprocal([
        'H' => [gcLine('1110', AccountNature::Asset, '1000', 'S', IcTag::Receivable)],
        'S' => [gcLine('2010', AccountNature::Liability, '-900', 'H', IcTag::Payable)],
    ]);

    $journal = gcPhase($result, 'phase_1_in_transit_fx');
    $variance = array_values(array_filter($journal->lines, static fn ($line): bool => $line->isVariance));

    expect($result->pairs[0]['status'])->toBe('variance')
        ->and($result->pairs[0]['residual'])->toBe('100.0000')
        ->and($variance)->toHaveCount(1)
        ->and($variance[0]->accountCode)->toBe('6900')
        ->and($variance[0]->amount)->toBe('100.0000')
        ->and($journal->isBalanced())->toBeTrue()
        ->and($result->warnings[0]['code'])->toBe('reciprocal_variance');
});

test('intercompany sales against purchases and dividends are eliminated', function (): void {
    $result = gcReciprocal([
        'H' => [
            gcLine('4200', AccountNature::Revenue, '-100', 'S', IcTag::DividendIncome),
            gcLine('4010', AccountNature::Revenue, '-300', 'S', IcTag::Revenue),
        ],
        'S' => [
            gcLine('3400', AccountNature::Equity, '100', 'H', IcTag::DividendPaid),
            gcLine('5010', AccountNature::Expense, '290', 'H', IcTag::Purchase),
        ],
    ]);

    $dividends = gcPhase($result, 'phase_1_reciprocal');
    $sales = gcPhase($result, 'phase_1_in_transit_fx');

    expect(gcJournalMap($dividends))->toBe(['4200:H' => '100.0000', '3400:S' => '-100.0000'])
        ->and(gcJournalMap($sales))->toBe(['4010:H' => '300.0000', '5010:S' => '-290.0000', '6900:S' => '-10.0000']);
});

test('the dividend of an associate reduces the carrying value of the investment', function (): void {
    $nodes = ['H' => gcNode('H', null), 'S' => gcNode('S', 'H', direct: '30', method: ConsolidationMethod::EquityMethod)];

    $result = gcReciprocal([
        'H' => [gcLine('4200', AccountNature::Revenue, '-50', 'S', IcTag::DividendIncome)],
        'S' => [],
    ], $nodes);

    $journal = gcPhase($result, 'phase_1_reciprocal');

    expect(gcJournalMap($journal))->toBe(['4200:H' => '50.0000', '1610:H' => '-50.0000']);
});

test('a proportional entity is eliminated at its share', function (): void {
    $nodes = ['H' => gcNode('H', null), 'S' => gcNode('S', 'H', direct: '50', method: ConsolidationMethod::Proportional)];

    $result = gcReciprocal([
        'H' => [gcLine('1110', AccountNature::Asset, '500', 'S', IcTag::Receivable)],
        'S' => [gcLine('2010', AccountNature::Liability, '-1000', 'H', IcTag::Payable)],
    ], $nodes);

    $journal = gcPhase($result, 'phase_1_reciprocal');

    expect(gcJournalMap($journal))->toBe(['1110:H' => '-500.0000', '2010:S' => '500.0000']);
});
