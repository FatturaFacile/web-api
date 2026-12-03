<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Data\TrialBalanceLine;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Enums\RateType;
use Modules\GroupConsolidation\Models\ConsExchangeRate;
use Modules\GroupConsolidation\Models\ConsGoodwillSchedule;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsReportingPackage;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Turns the stored inputs of a perimeter (nodes, packages, rates, lots, impairments) into the plain data the domain engine works on.
 */
final class InputLoader
{
    /**
     * @return array<string, NodeInfo>
     */
    public function nodes(ConsPerimeter $perimeter): array
    {
        $nodes = [];

        foreach (ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->orderBy('code')->get() as $node) {
            $nodes[(string) $node->id] = $this->nodeInfo($node);
        }

        return $nodes;
    }

    public function nodeInfo(ConsSubsidiaryNode $node): NodeInfo
    {
        return new NodeInfo(
            (string) $node->id,
            $node->name,
            $node->parent_node_id !== null ? (string) $node->parent_node_id : null,
            $node->functional_currency,
            (string) $node->direct_ownership_pct,
            (string) $node->effective_ownership_pct,
            (string) $node->nci_pct,
            $node->consolidation_method,
            $node->acquisition_date?->toDateString(),
            (string) $node->acquisition_cost,
            (string) $node->net_equity_at_acquisition,
            (string) $node->fair_value_stepup,
            $node->goodwill_policy,
            $node->goodwill_amortization_years,
            (string) $node->tax_rate_pct,
        );
    }

    /**
     * @return array<string, list<TrialBalanceLine>>
     */
    public function packages(ConsPerimeter $perimeter): array
    {
        $result = [];

        foreach (ConsReportingPackage::query()->where('perimeter_id', $perimeter->id)->with('lines')->get() as $package) {
            $lines = [];

            foreach ($package->lines as $line) {
                $lines[] = new TrialBalanceLine(
                    $line->account_code,
                    $line->account_name,
                    $line->group_account_code,
                    $line->nature,
                    (string) $line->balance,
                    $line->opening_balance !== null ? (string) $line->opening_balance : null,
                    $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null,
                    $line->ic_tag,
                );
            }

            $result[(string) $package->node_id] = $lines;
        }

        return $result;
    }

    /**
     * Rates by node. An entity in the presentation currency needs none; a foreign one needs the closing, average and historical rates (missing ones leave the
     * entity out: the validation reports it).
     *
     * @param  array<string, NodeInfo>  $nodes
     * @return array<string, Rates>
     */
    public function rates(ConsPerimeter $perimeter, array $nodes): array
    {
        $rows = ConsExchangeRate::query()->where('perimeter_id', $perimeter->id)->get();
        $result = [];

        foreach ($nodes as $node) {
            if ($node->functionalCurrency === $perimeter->presentation_currency) {
                $result[$node->id] = Rates::identity();

                continue;
            }

            $pick = static function (RateType $type, bool $perNode) use ($rows, $node): ?string {
                $match = $rows->first(static fn (ConsExchangeRate $row): bool => $row->currency === $node->functionalCurrency
                    && $row->rate_type === $type
                    && ($perNode ? (string) $row->node_id === $node->id : $row->node_id === null));

                return $match !== null ? bcadd((string) $match->rate, '0', 8) : null;
            };

            $closing = $pick(RateType::Closing, false);
            $average = $pick(RateType::Average, false);
            $historical = $pick(RateType::Historical, true) ?? $pick(RateType::Historical, false);

            if ($closing === null || $average === null || $historical === null) {
                continue;
            }

            $result[$node->id] = new Rates($closing, $average, $historical, $pick(RateType::Opening, false));
        }

        return $result;
    }

    /**
     * @return list<array{id: string, kind: LotKind, seller_id: string, buyer_id: string, item_reference: string, remaining_value: string, seller_margin_pct: string|null, seller_carrying_value: string|null, useful_life_years: int|null, years_elapsed: string|null, buyer_tax_rate_pct: string}>
     */
    public function lots(ConsPerimeter $perimeter): array
    {
        $lots = [];

        foreach (ConsInventoryProfitElimination::query()->where('perimeter_id', $perimeter->id)->orderBy('created_at')->get() as $lot) {
            $lots[] = [
                'id' => (string) $lot->id,
                'kind' => $lot->kind,
                'seller_id' => (string) $lot->seller_node_id,
                'buyer_id' => (string) $lot->buyer_node_id,
                'item_reference' => $lot->item_reference,
                'remaining_value' => (string) $lot->remaining_value,
                'seller_margin_pct' => (string) $lot->seller_margin_pct,
                'seller_carrying_value' => $lot->seller_carrying_value !== null ? (string) $lot->seller_carrying_value : null,
                'useful_life_years' => $lot->useful_life_years,
                'years_elapsed' => $lot->years_elapsed !== null ? (string) $lot->years_elapsed : null,
                'buyer_tax_rate_pct' => (string) $lot->buyer_tax_rate_pct,
            ];
        }

        return $lots;
    }

    /**
     * Write-downs recorded by the user, by node and fiscal year.
     *
     * @return array<string, array<int, string>>
     */
    public function impairments(ConsPerimeter $perimeter): array
    {
        $result = [];

        foreach (ConsGoodwillSchedule::query()->where('perimeter_id', $perimeter->id)->where('impairment', '>', 0)->get() as $row) {
            $result[(string) $row->node_id][(int) $row->fiscal_year] = (string) $row->impairment;
        }

        return $result;
    }
}
