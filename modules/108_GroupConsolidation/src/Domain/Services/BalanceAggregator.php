<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\TranslatedLine;
use Modules\GroupConsolidation\Domain\Data\TranslationResult;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Pivots the translated trial balances by group account: one balance per entity (debit minus credit, presentation currency, 100%, CTA included), the
 * aggregate (share-scaled sum) and the final balance once the consolidation entries are added.
 */
final class BalanceAggregator
{
    /**
     * @param  array<string, TranslationResult>  $translations
     * @return array<string, array<string, string>> node id => group account => balance
     */
    public function entityBalances(array $translations): array
    {
        $result = [];

        foreach ($translations as $nodeId => $translation) {
            $balances = [];

            foreach ($translation->lines as $line) {
                if ($line->isMemo()) {
                    continue;
                }

                $balances[$line->groupCode] = Dec::add($balances[$line->groupCode] ?? Dec::zero(), $line->translated);
            }

            if (! Dec::isZero($translation->cta)) {
                $balances[GroupChart::Cta] = Dec::add($balances[GroupChart::Cta] ?? Dec::zero(), $translation->ctaBalance());
            }

            ksort($balances);
            $result[(string) $nodeId] = $balances;
        }

        return $result;
    }

    /**
     * @param  array<string, array<string, string>>  $entityBalances
     * @param  array<string, NodeInfo>  $nodes
     * @return array<string, string>
     */
    public function aggregate(array $entityBalances, array $nodes): array
    {
        $aggregate = [];

        foreach ($entityBalances as $nodeId => $balances) {
            $share = ($nodes[$nodeId] ?? null)?->share() ?? '0';

            foreach ($balances as $code => $amount) {
                $aggregate[$code] = Dec::add($aggregate[$code] ?? Dec::zero(), Dec::mul($amount, $share));
            }
        }

        ksort($aggregate);

        return $aggregate;
    }

    /**
     * @param  array<string, string>  ...$sets  balances by group account
     * @return array<string, string>
     */
    public function combine(array ...$sets): array
    {
        $total = [];

        foreach ($sets as $set) {
            foreach ($set as $code => $amount) {
                $total[$code] = Dec::add($total[$code] ?? Dec::zero(), $amount);
            }
        }

        ksort($total);

        return $total;
    }

    /**
     * Opening balances of the balance sheet accounts at the opening rate, aggregated by group account (intercompany lines and the investments in
     * subsidiaries are left out: they are eliminated in the opening consolidation).
     *
     * @param  array<string, TranslationResult>  $translations
     * @param  array<string, NodeInfo>  $nodes
     * @return array<string, string>
     */
    public function openingBalances(array $translations, array $nodes): array
    {
        $opening = [];

        foreach ($translations as $nodeId => $translation) {
            $share = ($nodes[$nodeId] ?? null)?->share() ?? '0';

            /** @var TranslatedLine $line */
            foreach ($translation->openingLines as $line) {
                if ($line->icTag !== null || $line->groupCode === GroupChart::InvestmentSubsidiaries || $line->nature === AccountNature::Revenue || $line->nature === AccountNature::Expense) {
                    continue;
                }

                $opening[$line->groupCode] = Dec::add($opening[$line->groupCode] ?? Dec::zero(), Dec::mul($line->translated, $share));
            }
        }

        ksort($opening);

        return $opening;
    }
}
