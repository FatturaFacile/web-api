<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Data\JournalDraft;
use Modules\GroupConsolidation\Domain\Data\JournalLineDraft;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\TranslatedLine;
use Modules\GroupConsolidation\Domain\Data\TranslationResult;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Enums\ReconStatus;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Phase 1 of the consolidation: reciprocal balances and result items between group entities (receivables / payables, loans, interest, intercompany
 * sales / purchases, dividends).
 *
 * For every ordered pair of entities and every reciprocal pair of tags the two sides are eliminated at their aggregated (share-scaled) amount. The
 * difference between the sides is classified: goods in transit reported by a party (memo lines tagged `ic_in_transit`) explain a receivable that exceeds the
 * payable; what remains is an exchange rate or rounding difference, reconciled to the elimination difference account when it is within the FX tolerance and
 * flagged as a variance above it. A journal with a difference belongs to the in-transit / FX phase, a journal without one to the reciprocal phase.
 * Dividends received from an associate (equity method) reduce the carrying value of the investment instead.
 */
final class ReciprocalEliminator
{
    /**
     * [side A tag, side B tag, goods in transit can explain a difference].
     *
     * @var list<array{0: IcTag, 1: IcTag, 2: bool}>
     */
    private const array PAIRS = [
        [IcTag::Receivable, IcTag::Payable, true],
        [IcTag::LoanReceivable, IcTag::LoanPayable, false],
        [IcTag::InterestIncome, IcTag::InterestExpense, false],
        [IcTag::Revenue, IcTag::Purchase, false],
        [IcTag::DividendIncome, IcTag::DividendPaid, false],
    ];

    /**
     * @param  array<string, NodeInfo>  $nodes
     * @param  array<string, TranslationResult>  $translations
     * @return array{journals: list<JournalDraft>, pairs: list<array<string, mixed>>}
     */
    public function eliminate(array $nodes, array $translations, string $fxTolerance, string $inTransitTolerance): array
    {
        $journals = [];
        $pairs = [];

        foreach (self::PAIRS as [$tagA, $tagB, $transitAllowed]) {
            $sideA = $this->collect($translations, $tagA);
            $sideB = $this->collect($translations, $tagB);

            $keys = [];

            foreach ($sideA as $a => $counterparties) {
                foreach (array_keys($counterparties) as $b) {
                    $keys[$a.'|'.$b] = [$a, $b];
                }
            }

            foreach ($sideB as $b => $counterparties) {
                foreach (array_keys($counterparties) as $a) {
                    $keys[$a.'|'.$b] = [$a, $b];
                }
            }

            ksort($keys);

            foreach ($keys as [$a, $b]) {
                if (! isset($nodes[$a], $nodes[$b])) {
                    continue;
                }

                $nodeA = $nodes[$a];
                $nodeB = $nodes[$b];

                if ($tagA === IcTag::DividendIncome && $nodeB->method === ConsolidationMethod::EquityMethod && $nodeA->method !== ConsolidationMethod::EquityMethod) {
                    $journal = $this->associateDividend($nodeA, $nodeB, $sideA[$a][$b] ?? []);

                    if ($journal !== null) {
                        $journals[] = $journal;
                    }

                    continue;
                }

                if (Dec::isZero($this->factor($nodeA)) || Dec::isZero($this->factor($nodeB))) {
                    continue;
                }

                $built = $this->pair($tagA, $tagB, $transitAllowed, $nodeA, $nodeB, $sideA[$a][$b] ?? [], $sideB[$b][$a] ?? [], $translations, $fxTolerance, $inTransitTolerance);
                $pairs[] = $built['pair'];

                if ($built['journal'] !== null) {
                    $journals[] = $built['journal'];
                }
            }
        }

        return ['journals' => $journals, 'pairs' => $pairs];
    }

    /**
     * Lines of an intercompany tag by entity and counterparty.
     *
     * @param  array<string, TranslationResult>  $translations
     * @return array<string, array<string, list<TranslatedLine>>>
     */
    private function collect(array $translations, IcTag $tag): array
    {
        $map = [];

        foreach ($translations as $nodeId => $translation) {
            foreach ($translation->lines as $line) {
                if ($line->icTag === $tag && $line->counterpartyNodeId !== null && $line->counterpartyNodeId !== $nodeId) {
                    $map[$nodeId][$line->counterpartyNodeId][] = $line;
                }
            }
        }

        return $map;
    }

    /**
     * @param  list<TranslatedLine>  $linesA
     * @param  list<TranslatedLine>  $linesB
     * @param  array<string, TranslationResult>  $translations
     * @return array{pair: array<string, mixed>, journal: JournalDraft|null}
     */
    private function pair(
        IcTag $tagA,
        IcTag $tagB,
        bool $transitAllowed,
        NodeInfo $nodeA,
        NodeInfo $nodeB,
        array $linesA,
        array $linesB,
        array $translations,
        string $fxTolerance,
        string $inTransitTolerance,
    ): array {
        $factorA = $this->factor($nodeA);
        $factorB = $this->factor($nodeB);

        $journalLines = [];
        $signedA = $this->eliminateSide($linesA, $nodeA, $factorA, $nodeB->id, $journalLines);
        $signedB = $this->eliminateSide($linesB, $nodeB, $factorB, $nodeA->id, $journalLines);

        // The plug that makes the journal balance: positive when the A side (debit nature) exceeds the B side.
        $plug = Dec::add($signedA, $signedB);
        $difference = Dec::sub(Dec::abs($signedA), Dec::abs($signedB));

        $transit = Dec::zero();
        $transitUsed = Dec::zero();
        $residual = Dec::abs($plug);
        $status = ReconStatus::Matched;

        if (! Dec::isZero($plug)) {
            if ($transitAllowed && Dec::isPositive($plug)) {
                $transit = $this->inTransit($translations, $nodeA->id, $nodeB->id, $this->minFactor($factorA, $factorB));
                $transitUsed = Dec::min($transit, Dec::abs($plug));
            }

            $residual = Dec::sub(Dec::abs($plug), $transitUsed);

            $status = $this->classify($transitUsed, $residual, $fxTolerance, $inTransitTolerance);

            $sign = Dec::isPositive($plug) ? '1' : '-1';

            if (Dec::isPositive($transitUsed)) {
                $journalLines[] = new JournalLineDraft(
                    GroupChart::GoodsInTransit,
                    $nodeB->id,
                    Dec::mul($transitUsed, $sign),
                    $nodeA->id,
                    null,
                    sprintf('in transit %s', $transitUsed),
                    'memo:ic_in_transit',
                );
            }

            if (Dec::isPositive($residual)) {
                $journalLines[] = new JournalLineDraft(
                    GroupChart::EliminationDifference,
                    $nodeB->id,
                    Dec::mul($residual, $sign),
                    $nodeA->id,
                    null,
                    sprintf('%s %s - %s %s = %s', $nodeA->name, Dec::abs($signedA), $nodeB->name, Dec::abs($signedB), Dec::add(Dec::abs($plug), '0')),
                    null,
                    $status === ReconStatus::Variance,
                );
            }
        }

        $journal = new JournalDraft(
            Dec::isZero($plug) ? EliminationPhase::Phase1Reciprocal : EliminationPhase::Phase1InTransitFx,
            'reciprocal',
            ['tag' => $tagA->value, 'reciprocal' => $tagB->value, 'a' => $nodeA->name, 'b' => $nodeB->name],
            null,
            $nodeA->id,
            $journalLines,
        );

        $fxDifference = in_array($status, [ReconStatus::WithinTolerance, ReconStatus::InTransit], true) ? $residual : Dec::zero();

        return [
            'pair' => [
                'kind' => $tagA->value,
                'node_a_id' => $nodeA->id,
                'node_b_id' => $nodeB->id,
                'node_a_name' => $nodeA->name,
                'node_b_name' => $nodeB->name,
                'amount_a' => Dec::abs($signedA),
                'amount_b' => Dec::abs($signedB),
                'difference' => $difference,
                'in_transit' => $transitUsed,
                'fx_difference' => $fxDifference,
                'residual' => $status === ReconStatus::Variance ? $residual : Dec::zero(),
                'status' => $status->value,
            ],
            'journal' => $journal->isEmpty() ? null : $journal,
        ];
    }

    private function classify(string $transitUsed, string $residual, string $fxTolerance, string $inTransitTolerance): ReconStatus
    {
        $hasTransit = Dec::isPositive($transitUsed);

        if (Dec::isZero($residual)) {
            return $hasTransit ? ReconStatus::InTransit : ReconStatus::Matched;
        }

        if (Dec::cmp($residual, $fxTolerance) <= 0) {
            return $hasTransit ? ReconStatus::InTransit : ReconStatus::WithinTolerance;
        }

        if ($hasTransit && Dec::cmp($residual, $inTransitTolerance) <= 0) {
            return ReconStatus::InTransit;
        }

        return ReconStatus::Variance;
    }

    /**
     * Adds the lines that remove one side from the aggregate and returns the signed (debit minus credit) aggregated amount of the side.
     *
     * @param  list<TranslatedLine>  $lines
     * @param  list<JournalLineDraft>  $journalLines
     */
    private function eliminateSide(array $lines, NodeInfo $node, string $factor, string $counterpartyId, array &$journalLines): string
    {
        $byCode = [];

        foreach ($lines as $line) {
            $byCode[$line->groupCode]['amount'] = Dec::add($byCode[$line->groupCode]['amount'] ?? Dec::zero(), $line->translated);
            $byCode[$line->groupCode]['rate'] ??= $line->rate;
            $byCode[$line->groupCode]['local'] = Dec::add($byCode[$line->groupCode]['local'] ?? Dec::zero(), $line->local);
        }

        ksort($byCode);

        $total = Dec::zero();

        foreach ($byCode as $code => $data) {
            $scaled = Dec::mul($data['amount'], $factor);
            $total = Dec::add($total, $scaled);

            $journalLines[] = new JournalLineDraft(
                (string) $code,
                $node->id,
                Dec::neg($scaled),
                $counterpartyId,
                $data['rate'],
                sprintf('%s x %s (rate) x %s (share)', $data['local'], $data['rate'], bcadd($factor, '0', 6)),
                null,
            );
        }

        return $total;
    }

    /**
     * Goods in transit reported by either party for the pair, translated at the closing rate and scaled by the smaller share.
     *
     * @param  array<string, TranslationResult>  $translations
     */
    private function inTransit(array $translations, string $a, string $b, string $factor): string
    {
        $total = Dec::zero();

        foreach ([[$a, $b], [$b, $a]] as [$owner, $counterparty]) {
            foreach ($translations[$owner]->lines ?? [] as $line) {
                if ($line->icTag === IcTag::InTransit && $line->counterpartyNodeId === $counterparty) {
                    $total = Dec::add($total, Dec::abs($line->translated));
                }
            }
        }

        return Dec::mul($total, $factor);
    }

    /**
     * @param  list<TranslatedLine>  $lines  dividend income lines of the investor
     */
    private function associateDividend(NodeInfo $investor, NodeInfo $associate, array $lines): ?JournalDraft
    {
        $factor = $this->factor($investor);
        $journalLines = [];
        $total = Dec::zero();

        $byCode = [];

        foreach ($lines as $line) {
            $byCode[$line->groupCode] = Dec::add($byCode[$line->groupCode] ?? Dec::zero(), $line->translated);
        }

        ksort($byCode);

        foreach ($byCode as $code => $amount) {
            $scaled = Dec::mul($amount, $factor);
            $total = Dec::add($total, $scaled);
            $journalLines[] = new JournalLineDraft((string) $code, $investor->id, Dec::neg($scaled), $associate->id, null, 'dividend income of the associate', null);
        }

        if (Dec::isZero($total)) {
            return null;
        }

        $journalLines[] = new JournalLineDraft(GroupChart::InvestmentAssociates, $investor->id, $total, $associate->id, null, 'dividend reduces the carrying value of the associate', null);

        return new JournalDraft(EliminationPhase::Phase1Reciprocal, 'associate_dividend', ['a' => $investor->name, 'b' => $associate->name], null, $investor->id, $journalLines);
    }

    private function factor(NodeInfo $node): string
    {
        return $node->share();
    }

    private function minFactor(string $a, string $b): string
    {
        return bccomp($a, $b, 12) <= 0 ? $a : $b;
    }
}
