<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Data\JournalDraft;
use Modules\GroupConsolidation\Domain\Data\JournalLineDraft;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\TranslatedLine;
use Modules\GroupConsolidation\Domain\Data\TranslationResult;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Phase 3 of the consolidation: the investment of the parent against the equity of the subsidiary at the acquisition, the first consolidation difference
 * (goodwill, or badwill booked as consolidation reserve), its amortization or impairment, and the minority interests (OIC 17 / D.Lgs. 127/1991, Swiss
 * GAAP FER 30 / art. 963-963b CO, IFRS 10 and IFRS 3).
 *
 * Equity at acquisition at fair value = book equity at the historical rate + fair value step-up net of the deferred tax liability. The group share of it is the
 * effective ownership; the first consolidation difference is the balancing figure of the elimination entry, so it always balances exactly:
 *
 *   debit  acquired equity (book), step-up of the assets, goodwill
 *   credit investment (cost attributed to the group share), minority interests at acquisition, deferred tax liability, consolidation reserve (badwill)
 *
 * Multi-tier chains: the cost of the direct stake is attributed to the group in proportion effective / direct ownership; every entity carries the minority
 * share (100 - effective %) of its own equity and result, which sums to the right total minority interest of the group.
 * Equity method (associates): the investment is increased by the group share of the result and of the CTA of the associate, goodwill embedded in the
 * investment is amortized against the equity method income.
 */
final class InvestmentEliminator
{
    public function __construct(private readonly GoodwillScheduler $scheduler = new GoodwillScheduler) {}

    /**
     * @param  array<string, NodeInfo>  $nodes
     * @param  array<string, TranslationResult>  $translations
     * @param  array<string, array<int, string>>  $impairments  Write-downs by node and fiscal year
     * @return array{journals: list<JournalDraft>, schedules: array<string, array{kind: string, initial_difference: string, fair_value_stepup: string, rows: list<array<string, mixed>>}>, totals: array{goodwill: string, nci: string}}
     */
    public function eliminate(array $nodes, array $translations, int $fiscalYear, array $impairments = []): array
    {
        $journals = [];
        $schedules = [];
        $goodwillTotal = Dec::zero();
        $nciTotal = Dec::zero();

        foreach ($nodes as $node) {
            if ($node->isHolding() || $node->parentId === null || ! isset($nodes[$node->parentId], $translations[$node->id])) {
                continue;
            }

            $translation = $translations[$node->id];
            $parent = $nodes[$node->parentId];
            $equityMethod = $node->method === ConsolidationMethod::EquityMethod;

            $first = $this->firstConsolidation($node, $translation);
            $schedule = ['kind' => 'none', 'initial_difference' => Dec::zero(), 'fair_value_stepup' => $first['stepup'], 'rows' => []];

            if ($first['has_acquisition']) {
                $difference = $equityMethod ? $first['equity_method_difference'] : $first['difference'];
                $kind = Dec::isNegative($difference) ? 'badwill' : 'goodwill';
                $schedule['kind'] = Dec::isZero($difference) ? 'none' : $kind;
                $schedule['initial_difference'] = Dec::abs($difference);
                $schedule['rows'] = $this->scheduler->schedule(
                    Dec::abs($difference),
                    $node->goodwillPolicy,
                    $node->goodwillYears,
                    $node->acquisitionDate,
                    $fiscalYear,
                    $impairments[$node->id] ?? [],
                );

                if (! $equityMethod) {
                    $journals[] = $this->equityInvestment($node, $parent, $translation, $first);

                    if ($kind === 'goodwill') {
                        $goodwillTotal = Dec::add($goodwillTotal, $difference);
                    }
                }
            }

            $schedules[$node->id] = $schedule;

            $amortization = $this->amortizationJournal($node, $parent, $schedule, $fiscalYear, $equityMethod);

            if ($amortization !== null) {
                $journals[] = $amortization;
            }

            if ($equityMethod) {
                $journal = $this->equityMethodResult($node, $translation);

                if ($journal !== null) {
                    $journals[] = $journal;
                }

                continue;
            }

            if ($node->method === ConsolidationMethod::Full && Dec::isPositive($node->nciPct)) {
                $minority = $this->minorityInterest($node, $translation, $first['book_equity']);

                if ($minority !== null) {
                    $journals[] = $minority['journal'];
                    $nciTotal = Dec::add($nciTotal, $minority['amount']);
                }

                if ($first['has_acquisition']) {
                    $nciTotal = Dec::add($nciTotal, $first['nci_at_acquisition']);
                }
            }
        }

        return ['journals' => $journals, 'schedules' => $schedules, 'totals' => ['goodwill' => $goodwillTotal, 'nci' => $nciTotal]];
    }

    /**
     * @return array{has_acquisition: bool, book_equity: string, stepup: string, dtl: string, fair_value_equity: string, cost: string, group_share: string, nci_at_acquisition: string, difference: string, difference_kind: string, equity_method_difference: string}
     */
    public function firstConsolidation(NodeInfo $node, TranslationResult $translation): array
    {
        $bookEquity = Dec::mul($node->netEquityAtAcquisition, $translation->rates->historical);
        $stepUp = Dec::norm($node->fairValueStepUp);
        $dtl = Dec::percentOf($stepUp, $node->taxRatePct);
        $fairValueEquity = Dec::add($bookEquity, Dec::sub($stepUp, $dtl));

        $hasAcquisition = Dec::isPositive($node->acquisitionCost) || ! Dec::isZero($bookEquity);
        $directFactor = Dec::isPositive($node->directPct) ? bcdiv($node->effectivePct, $node->directPct, 12) : '1';
        $cost = Dec::mul($node->acquisitionCost, $directFactor);
        $groupShare = bcdiv($node->effectivePct, '100', 12);

        $nci = $node->method === ConsolidationMethod::Full ? Dec::percentOf($fairValueEquity, $node->nciPct) : Dec::zero();

        // Full: the equity eliminated is the whole book equity; proportional: the share of the group. The difference is the balancing figure of the entry.
        $scale = $node->method === ConsolidationMethod::Full ? '1' : $groupShare;
        $equityEliminated = Dec::mul($bookEquity, $scale);
        $stepUpScaled = Dec::mul($stepUp, $scale);
        $dtlScaled = Dec::mul($dtl, $scale);

        $difference = Dec::sub(Dec::add(Dec::add($cost, $nci), $dtlScaled), Dec::add($equityEliminated, $stepUpScaled));

        $equityMethodDifference = Dec::sub($cost, Dec::mul($fairValueEquity, $groupShare));

        return [
            'has_acquisition' => $hasAcquisition,
            'book_equity' => $bookEquity,
            'stepup' => $stepUp,
            'dtl' => $dtl,
            'fair_value_equity' => $fairValueEquity,
            'cost' => $cost,
            'group_share' => bcadd($groupShare, '0', 6),
            'nci_at_acquisition' => $nci,
            'difference' => $difference,
            'difference_kind' => Dec::isNegative($difference) ? 'badwill' : 'goodwill',
            'equity_method_difference' => $equityMethodDifference,
        ];
    }

    /**
     * @param  array<string, string|bool>  $first
     */
    private function equityInvestment(NodeInfo $node, NodeInfo $parent, TranslationResult $translation, array $first): JournalDraft
    {
        $full = $node->method === ConsolidationMethod::Full;
        $scale = $full ? '1' : bcdiv($node->effectivePct, '100', 12);
        $equityEliminated = Dec::mul((string) $first['book_equity'], $scale);
        $stepUp = Dec::mul((string) $first['stepup'], $scale);
        $dtl = Dec::mul((string) $first['dtl'], $scale);
        $cost = (string) $first['cost'];
        $nci = (string) $first['nci_at_acquisition'];
        $difference = (string) $first['difference'];
        $formula = sprintf(
            'cost %s - %s%% x fair value equity %s = %s',
            $cost,
            bcadd($node->effectivePct, '0', 2),
            (string) $first['fair_value_equity'],
            $difference,
        );

        $lines = [new JournalLineDraft(GroupChart::InvestmentSubsidiaries, $parent->id, Dec::neg($cost), $node->id, null, 'carrying value of the investment', 'node:'.$node->id)];

        foreach ($this->allocateEquity($translation, $equityEliminated) as $code => $amount) {
            $lines[] = new JournalLineDraft((string) $code, $node->id, $amount, $parent->id, $translation->rates->historical, 'acquired equity at the historical rate', 'node:'.$node->id);
        }

        if (Dec::isPositive($stepUp)) {
            $lines[] = new JournalLineDraft(GroupChart::FairValueStepUp, $node->id, $stepUp, $parent->id, null, 'fair value step-up of the acquired assets', 'node:'.$node->id);
            $lines[] = new JournalLineDraft(GroupChart::DeferredTaxLiabilities, $node->id, Dec::neg($dtl), $parent->id, null, sprintf('%s x %s%%', $stepUp, $node->taxRatePct), 'node:'.$node->id);
        }

        if ($full && Dec::isPositive($nci)) {
            $lines[] = new JournalLineDraft(GroupChart::NciEquity, $node->id, Dec::neg($nci), $parent->id, null, sprintf('%s%% x fair value equity', bcadd($node->nciPct, '0', 2)), 'node:'.$node->id);
        }

        if (Dec::isPositive($difference)) {
            $lines[] = new JournalLineDraft(GroupChart::Goodwill, $node->id, $difference, $parent->id, null, $formula, 'node:'.$node->id);
        } elseif (Dec::isNegative($difference)) {
            $lines[] = new JournalLineDraft(GroupChart::ConsolidationReserve, $node->id, $difference, $parent->id, null, $formula, 'node:'.$node->id);
        }

        return new JournalDraft(EliminationPhase::Phase3EquityInvestment, 'equity_investment', ['subsidiary' => $node->name, 'parent' => $parent->name], null, $node->id, $lines);
    }

    /**
     * Debit allocation of the equity eliminated over the equity accounts of the entity, pro rata of their translated balances (the last takes the rest).
     *
     * @return array<string, string>
     */
    private function allocateEquity(TranslationResult $translation, string $amount): array
    {
        $accounts = [];

        /** @var TranslatedLine $line */
        foreach ($translation->lines as $line) {
            if ($line->nature !== AccountNature::Equity || $line->isMemo() || in_array($line->groupCode, [GroupChart::Cta, GroupChart::NciEquity, GroupChart::ConsolidationReserve], true)) {
                continue;
            }

            $accounts[$line->groupCode] = Dec::add($accounts[$line->groupCode] ?? Dec::zero(), Dec::neg($line->translated));
        }

        $accounts = array_filter($accounts, static fn (string $balance): bool => Dec::isPositive($balance));
        ksort($accounts);
        $total = Dec::sum($accounts);

        if ($accounts === [] || ! Dec::isPositive($total)) {
            return [GroupChart::ShareCapital => $amount];
        }

        $allocation = [];
        $remaining = $amount;
        $last = array_key_last($accounts);

        foreach ($accounts as $code => $balance) {
            $part = $code === $last ? $remaining : Dec::mul($amount, bcdiv($balance, $total, 12));
            $allocation[(string) $code] = $part;
            $remaining = Dec::sub($remaining, $part);
        }

        return $allocation;
    }

    /**
     * @param  array{kind: string, initial_difference: string, fair_value_stepup: string, rows: list<array<string, mixed>>}  $schedule
     */
    private function amortizationJournal(NodeInfo $node, NodeInfo $parent, array $schedule, int $fiscalYear, bool $equityMethod): ?JournalDraft
    {
        if ($schedule['rows'] === [] || $schedule['kind'] === 'none') {
            return null;
        }

        $prior = Dec::zero();
        $currentAmortization = Dec::zero();
        $currentImpairment = Dec::zero();

        foreach ($schedule['rows'] as $row) {
            if ($row['fiscal_year'] < $fiscalYear) {
                $prior = Dec::add($prior, Dec::add((string) $row['amortization'], (string) $row['impairment']));
            } elseif ($row['fiscal_year'] === $fiscalYear) {
                $currentAmortization = (string) $row['amortization'];
                $currentImpairment = (string) $row['impairment'];
            }
        }

        $lines = [];
        $ref = 'node:'.$node->id;
        $goodwill = $schedule['kind'] === 'goodwill';

        if ($equityMethod) {
            $lines = $this->carryingValueLines($node, $parent, $currentAmortization, $currentImpairment, $prior, $ref);
        } elseif ($goodwill) {
            if (Dec::isPositive($currentAmortization)) {
                $lines[] = new JournalLineDraft(GroupChart::GoodwillAmortization, $node->id, $currentAmortization, $parent->id, null, sprintf('%s / %s years', $schedule['initial_difference'], (string) ($node->goodwillYears ?? 5)), $ref);
                $lines[] = new JournalLineDraft(GroupChart::AccumulatedGoodwillAmortization, $node->id, Dec::neg($currentAmortization), $parent->id, null, null, $ref);
            }

            if (Dec::isPositive($currentImpairment)) {
                $lines[] = new JournalLineDraft(GroupChart::GoodwillImpairment, $node->id, $currentImpairment, $parent->id, null, 'impairment test (IFRS 3 / OIC 17 / FER 30)', $ref);
                $lines[] = new JournalLineDraft(GroupChart::AccumulatedGoodwillAmortization, $node->id, Dec::neg($currentImpairment), $parent->id, null, null, $ref);
            }

            if (Dec::isPositive($prior)) {
                $lines[] = new JournalLineDraft(GroupChart::RetainedEarnings, $node->id, $prior, $parent->id, null, 'amortization of the previous years', $ref);
                $lines[] = new JournalLineDraft(GroupChart::AccumulatedGoodwillAmortization, $node->id, Dec::neg($prior), $parent->id, null, null, $ref);
            }
        } else {
            $release = Dec::add($currentAmortization, $currentImpairment);

            if (Dec::isPositive($release)) {
                $lines[] = new JournalLineDraft(GroupChart::ConsolidationReserve, $node->id, $release, $parent->id, null, sprintf('%s / %s years', $schedule['initial_difference'], (string) ($node->goodwillYears ?? 5)), $ref);
                $lines[] = new JournalLineDraft(GroupChart::ConsolidationReserveRelease, $node->id, Dec::neg($release), $parent->id, null, null, $ref);
            }

            if (Dec::isPositive($prior)) {
                $lines[] = new JournalLineDraft(GroupChart::ConsolidationReserve, $node->id, $prior, $parent->id, null, 'release of the previous years', $ref);
                $lines[] = new JournalLineDraft(GroupChart::RetainedEarnings, $node->id, Dec::neg($prior), $parent->id, null, null, $ref);
            }
        }

        if ($lines === []) {
            return null;
        }

        return new JournalDraft(EliminationPhase::Phase3GoodwillAmortization, 'goodwill_amortization', ['subsidiary' => $node->name, 'kind' => $schedule['kind']], null, $node->id, $lines);
    }

    /**
     * @return list<JournalLineDraft>
     */
    private function carryingValueLines(NodeInfo $node, NodeInfo $parent, string $amortization, string $impairment, string $prior, string $ref): array
    {
        $lines = [];
        $current = Dec::add($amortization, $impairment);

        if (Dec::isPositive($current)) {
            $lines[] = new JournalLineDraft(GroupChart::EquityMethodIncome, $node->id, $current, $parent->id, null, 'goodwill embedded in the investment', $ref);
            $lines[] = new JournalLineDraft(GroupChart::InvestmentAssociates, $node->id, Dec::neg($current), $parent->id, null, null, $ref);
        }

        if (Dec::isPositive($prior)) {
            $lines[] = new JournalLineDraft(GroupChart::RetainedEarnings, $node->id, $prior, $parent->id, null, 'amortization of the previous years', $ref);
            $lines[] = new JournalLineDraft(GroupChart::InvestmentAssociates, $node->id, Dec::neg($prior), $parent->id, null, null, $ref);
        }

        return $lines;
    }

    private function equityMethodResult(NodeInfo $node, TranslationResult $translation): ?JournalDraft
    {
        $share = Dec::mul($translation->netIncome, bcdiv($node->effectivePct, '100', 12));
        $cta = Dec::mul($translation->cta, bcdiv($node->effectivePct, '100', 12));
        $lines = [];
        $ref = 'node:'.$node->id;

        if (! Dec::isZero($share)) {
            $formula = sprintf('%s%% x result %s', bcadd($node->effectivePct, '0', 2), $translation->netIncome);
            $lines[] = new JournalLineDraft(GroupChart::InvestmentAssociates, $node->id, $share, $node->parentId, null, $formula, $ref);
            $lines[] = new JournalLineDraft(GroupChart::EquityMethodIncome, $node->id, Dec::neg($share), $node->parentId, null, $formula, $ref);
        }

        if (! Dec::isZero($cta)) {
            $formula = sprintf('%s%% x CTA %s', bcadd($node->effectivePct, '0', 2), $translation->cta);
            $lines[] = new JournalLineDraft(GroupChart::InvestmentAssociates, $node->id, $cta, $node->parentId, null, $formula, $ref);
            $lines[] = new JournalLineDraft(GroupChart::Cta, $node->id, Dec::neg($cta), $node->parentId, null, $formula, $ref);
        }

        if ($lines === []) {
            return null;
        }

        return new JournalDraft(EliminationPhase::Phase3EquityInvestment, 'equity_method', ['associate' => $node->name], null, $node->id, $lines);
    }

    /**
     * @return array{journal: JournalDraft, amount: string}|null
     */
    private function minorityInterest(NodeInfo $node, TranslationResult $translation, string $bookEquity): ?array
    {
        $equity = Dec::zero();

        foreach ($translation->lines as $line) {
            if ($line->nature === AccountNature::Equity && ! $line->isMemo() && ! in_array($line->groupCode, [GroupChart::Cta, GroupChart::NciEquity], true)) {
                $equity = Dec::add($equity, Dec::neg($line->translated));
            }
        }

        $postAcquisition = Dec::sub($equity, $bookEquity);
        $reserves = Dec::percentOf($postAcquisition, $node->nciPct);
        $cta = Dec::percentOf($translation->cta, $node->nciPct);
        $result = Dec::percentOf($translation->netIncome, $node->nciPct);
        $total = Dec::add(Dec::add($reserves, $cta), $result);

        if (Dec::isZero($total)) {
            return null;
        }

        $ref = 'node:'.$node->id;
        $lines = [];

        if (! Dec::isZero($reserves)) {
            $lines[] = new JournalLineDraft(GroupChart::RetainedEarnings, $node->id, $reserves, $node->parentId, null, sprintf('%s%% x post-acquisition reserves %s', bcadd($node->nciPct, '0', 2), $postAcquisition), $ref);
        }

        if (! Dec::isZero($cta)) {
            $lines[] = new JournalLineDraft(GroupChart::Cta, $node->id, $cta, $node->parentId, null, sprintf('%s%% x CTA %s', bcadd($node->nciPct, '0', 2), $translation->cta), $ref);
        }

        if (! Dec::isZero($result)) {
            $lines[] = new JournalLineDraft(GroupChart::NciResultAllocation, $node->id, $result, $node->parentId, null, sprintf('%s%% x result %s', bcadd($node->nciPct, '0', 2), $translation->netIncome), $ref);
        }

        $lines[] = new JournalLineDraft(GroupChart::NciEquity, $node->id, Dec::neg($total), $node->parentId, null, null, $ref);

        return [
            'journal' => new JournalDraft(EliminationPhase::Phase3MinorityInterest, 'minority_interest', ['subsidiary' => $node->name, 'nci' => bcadd($node->nciPct, '0', 2)], null, $node->id, $lines),
            'amount' => $total,
        ];
    }
}
