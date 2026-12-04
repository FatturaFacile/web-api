<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Data\ConsolidationResult;
use Modules\GroupConsolidation\Domain\Data\JournalDraft;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Data\TrialBalanceLine;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Enums\ReconStatus;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Runs the four consolidation steps in memory: translation of every entity (current rate method), phase 1 reciprocal eliminations, phase 2 unrealized profit
 * and deferred taxes, phase 3 investment, goodwill and minority interests. Nothing is stored here; the application layer persists the result.
 */
final class ConsolidationEngine
{
    public function __construct(
        private readonly CurrencyTranslator $translator = new CurrencyTranslator,
        private readonly ReciprocalEliminator $reciprocal = new ReciprocalEliminator,
        private readonly UnrealizedProfitCalculator $upi = new UnrealizedProfitCalculator,
        private readonly InvestmentEliminator $investments = new InvestmentEliminator,
    ) {}

    /**
     * @param  array<string, NodeInfo>  $nodes
     * @param  array<string, list<TrialBalanceLine>>  $packages  Trial balance lines by node
     * @param  array<string, Rates>  $rates  Rates by node
     * @param  list<array{id: string, kind: LotKind, seller_id: string, buyer_id: string, item_reference: string, remaining_value: string, seller_margin_pct: string|null, seller_carrying_value: string|null, useful_life_years: int|null, years_elapsed: string|null, buyer_tax_rate_pct: string}>  $lots
     * @param  array<string, array<int, string>>  $impairments
     */
    public function run(
        array $nodes,
        array $packages,
        array $rates,
        string $presentationCurrency,
        string $fxTolerance,
        string $inTransitTolerance,
        array $lots,
        int $fiscalYear,
        array $impairments = [],
    ): ConsolidationResult {
        $translations = [];

        foreach ($nodes as $node) {
            $translations[$node->id] = $this->translator->translate(
                $node->id,
                $node->functionalCurrency,
                $presentationCurrency,
                $rates[$node->id] ?? Rates::identity(),
                $packages[$node->id] ?? [],
            );
        }

        $reciprocal = $this->reciprocal->eliminate($nodes, $translations, $fxTolerance, $inTransitTolerance);
        $profit = $this->upi->calculate($lots, $nodes);
        $investments = $this->investments->eliminate($nodes, $translations, $fiscalYear, $impairments);

        /** @var list<JournalDraft> $journals */
        $journals = array_values(array_filter(
            [...$reciprocal['journals'], ...$profit['journals'], ...$investments['journals']],
            static fn (JournalDraft $journal): bool => ! $journal->isEmpty(),
        ));

        $warnings = [];

        foreach ($reciprocal['pairs'] as $pair) {
            if ($pair['status'] === ReconStatus::Variance->value) {
                $warnings[] = ['code' => 'reciprocal_variance', 'params' => ['kind' => $pair['kind'], 'a' => $pair['node_a_name'], 'b' => $pair['node_b_name'], 'residual' => $pair['residual']]];
            }
        }

        $cta = Dec::zero();

        foreach ($translations as $translation) {
            $cta = Dec::add($cta, $translation->cta);
        }

        return new ConsolidationResult(
            $translations,
            $journals,
            $reciprocal['pairs'],
            $investments['schedules'],
            $profit['items'],
            [
                'upi' => $profit['totals']['upi'],
                'dta' => $profit['totals']['dta'],
                'goodwill' => $investments['totals']['goodwill'],
                'nci' => $investments['totals']['nci'],
                'cta' => $cta,
            ],
            $warnings,
        );
    }

    /**
     * Reciprocal matching alone (no journals needed by the caller): the reconciliation inspector.
     *
     * @param  array<string, NodeInfo>  $nodes
     * @param  array<string, list<TrialBalanceLine>>  $packages
     * @param  array<string, Rates>  $rates
     * @return list<array<string, mixed>>
     */
    public function reconcile(array $nodes, array $packages, array $rates, string $presentationCurrency, string $fxTolerance, string $inTransitTolerance): array
    {
        $translations = [];

        foreach ($nodes as $node) {
            $translations[$node->id] = $this->translator->translate(
                $node->id,
                $node->functionalCurrency,
                $presentationCurrency,
                $rates[$node->id] ?? Rates::identity(),
                $packages[$node->id] ?? [],
            );
        }

        return $this->reciprocal->eliminate($nodes, $translations, $fxTolerance, $inTransitTolerance)['pairs'];
    }
}
