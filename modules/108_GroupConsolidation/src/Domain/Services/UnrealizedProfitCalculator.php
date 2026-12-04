<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Data\JournalDraft;
use Modules\GroupConsolidation\Domain\Data\JournalLineDraft;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Phase 2 of the consolidation: profit made on intercompany transfers that is still unrealized for the group at the period end, and the deferred taxes it
 * generates (IAS 12 / OIC 25 / Swiss GAAP FER 30).
 *
 * - Inventory: unrealized profit = remaining value x seller gross margin %; eliminated from consolidated inventory and cost of sales.
 * - Fixed assets: the gain (transfer price - carrying value of the seller) is eliminated from the asset and the gain account; the extra depreciation charged
 *   on it since the transfer (gain / useful life x years elapsed, capped at the life) is reversed.
 * - Deferred tax asset = net unrealized profit x tax rate of the buying entity.
 *
 * The amount eliminated is scaled by the share of the two parties in the aggregate (1 for a fully consolidated entity, the effective ownership for a
 * proportional entity or an associate); an associate takes the elimination against the carrying value of the investment and the equity method income.
 */
final class UnrealizedProfitCalculator
{
    /**
     * @param  list<array{id: string, kind: LotKind, seller_id: string, buyer_id: string, item_reference: string, remaining_value: string, seller_margin_pct: string|null, seller_carrying_value: string|null, useful_life_years: int|null, years_elapsed: string|null, buyer_tax_rate_pct: string}>  $lots
     * @param  array<string, NodeInfo>  $nodes
     * @return array{items: list<array<string, mixed>>, journals: list<JournalDraft>, totals: array{upi: string, dta: string, inventory_upi: string, fixed_asset_upi: string, depreciation_adjustment: string}}
     */
    public function calculate(array $lots, array $nodes): array
    {
        $items = [];
        $inventoryLines = [];
        $fixedLines = [];
        $taxLines = [];

        $inventoryUpi = Dec::zero();
        $fixedUpi = Dec::zero();
        $depreciation = Dec::zero();
        $dta = Dec::zero();

        foreach ($lots as $lot) {
            $seller = $nodes[$lot['seller_id']] ?? null;
            $buyer = $nodes[$lot['buyer_id']] ?? null;
            $amounts = $this->amounts($lot);

            $factor = $seller !== null && $buyer !== null ? $this->factor($seller, $buyer) : '1.000000000000';
            $net = $amounts['net'];
            $dtaFull = Dec::percentOf($net, $lot['buyer_tax_rate_pct']);

            $items[] = [
                'id' => $lot['id'],
                'kind' => $lot['kind']->value,
                'margin_pct' => $amounts['margin_pct'],
                'upi_amount' => $amounts['gain'],
                'depreciation_adjustment' => $amounts['depreciation'],
                'net_unrealized' => $net,
                'dta_amount' => $dtaFull,
                'factor' => bcadd($factor, '0', 6),
            ];

            if ($seller === null || $buyer === null || Dec::isZero($factor)) {
                continue;
            }

            $gain = Dec::mul($amounts['gain'], $factor);
            $dep = Dec::mul($amounts['depreciation'], $factor);
            $tax = Dec::mul($dtaFull, $factor);
            $formula = sprintf('%s x %s%% x %s', $lot['remaining_value'], $amounts['margin_pct'], bcadd($factor, '0', 6));
            $ref = 'lot:'.$lot['id'];

            if ($lot['kind'] === LotKind::Inventory) {
                $debit = $seller->method === ConsolidationMethod::EquityMethod ? GroupChart::EquityMethodIncome : GroupChart::CostOfSales;
                $credit = $buyer->method === ConsolidationMethod::EquityMethod ? GroupChart::InvestmentAssociates : GroupChart::Inventory;
                $inventoryLines[] = new JournalLineDraft($debit, $seller->id, $gain, $buyer->id, null, $formula, $ref);
                $inventoryLines[] = new JournalLineDraft($credit, $buyer->id, Dec::neg($gain), $seller->id, null, $formula, $ref);
                $inventoryUpi = Dec::add($inventoryUpi, $gain);
            } else {
                $debit = $seller->method === ConsolidationMethod::EquityMethod ? GroupChart::EquityMethodIncome : GroupChart::IntragroupGain;
                $credit = $buyer->method === ConsolidationMethod::EquityMethod ? GroupChart::InvestmentAssociates : GroupChart::FixedAssets;
                $fixedLines[] = new JournalLineDraft($debit, $seller->id, $gain, $buyer->id, null, $formula, $ref);
                $fixedLines[] = new JournalLineDraft($credit, $buyer->id, Dec::neg($gain), $seller->id, null, $formula, $ref);

                if (Dec::isPositive($dep)) {
                    $depFormula = sprintf('%s / %s years x %s years x %s', $amounts['gain'], (string) $lot['useful_life_years'], (string) $lot['years_elapsed'], bcadd($factor, '0', 6));
                    $fixedLines[] = new JournalLineDraft(GroupChart::AccumulatedDepreciation, $buyer->id, $dep, $seller->id, null, $depFormula, $ref);
                    $fixedLines[] = new JournalLineDraft(GroupChart::Depreciation, $buyer->id, Dec::neg($dep), $seller->id, null, $depFormula, $ref);
                }

                $fixedUpi = Dec::add($fixedUpi, $gain);
                $depreciation = Dec::add($depreciation, $dep);
            }

            if (Dec::isPositive($tax)) {
                $taxFormula = sprintf('%s x %s%% x %s', $net, $lot['buyer_tax_rate_pct'], bcadd($factor, '0', 6));
                $taxLines[] = new JournalLineDraft(GroupChart::DeferredTaxAssets, $buyer->id, $tax, $seller->id, null, $taxFormula, $ref);
                $taxLines[] = new JournalLineDraft(GroupChart::DeferredTaxResult, $buyer->id, Dec::neg($tax), $seller->id, null, $taxFormula, $ref);
                $dta = Dec::add($dta, $tax);
            }
        }

        $journals = [];

        if ($inventoryLines !== []) {
            $journals[] = new JournalDraft(EliminationPhase::Phase2UpiInventory, 'upi_inventory', [], null, null, $inventoryLines);
        }

        if ($fixedLines !== []) {
            $journals[] = new JournalDraft(EliminationPhase::Phase2UpiFixedAssets, 'upi_fixed_assets', [], null, null, $fixedLines);
        }

        if ($taxLines !== []) {
            $journals[] = new JournalDraft(EliminationPhase::Phase2DeferredTax, 'deferred_tax', [], null, null, $taxLines);
        }

        return [
            'items' => $items,
            'journals' => $journals,
            'totals' => [
                'upi' => Dec::add($inventoryUpi, $fixedUpi),
                'dta' => $dta,
                'inventory_upi' => $inventoryUpi,
                'fixed_asset_upi' => $fixedUpi,
                'depreciation_adjustment' => $depreciation,
            ],
        ];
    }

    /**
     * Unrealized profit of one lot before the share of the parties is applied.
     *
     * @param  array{kind: LotKind, remaining_value: string, seller_margin_pct: string|null, seller_carrying_value: string|null, useful_life_years: int|null, years_elapsed: string|null}  $lot
     * @return array{gain: string, depreciation: string, net: string, margin_pct: string}
     */
    public function amounts(array $lot): array
    {
        $value = Dec::norm($lot['remaining_value']);

        if ($lot['kind'] === LotKind::Inventory) {
            $margin = $lot['seller_margin_pct'] ?? '0';
            $gain = Dec::percentOf($value, $margin);

            return ['gain' => $gain, 'depreciation' => Dec::zero(), 'net' => $gain, 'margin_pct' => bcadd($margin, '0', 4)];
        }

        $carrying = $lot['seller_carrying_value'];
        $gain = $carrying !== null ? Dec::sub($value, $carrying) : Dec::percentOf($value, $lot['seller_margin_pct'] ?? '0');
        $margin = Dec::isZero($value) ? '0.0000' : bcadd(bcmul(bcdiv($gain, $value, 12), '100', 12), '0', 4);

        $life = $lot['useful_life_years'];
        $depreciation = Dec::zero();

        if ($life !== null && $life > 0 && Dec::isPositive($gain) && $lot['years_elapsed'] !== null) {
            $years = Dec::min($lot['years_elapsed'], (string) $life);
            $depreciation = Dec::mul(Dec::div($gain, (string) $life), $years);
        }

        return ['gain' => $gain, 'depreciation' => $depreciation, 'net' => Dec::sub($gain, $depreciation), 'margin_pct' => $margin];
    }

    private function factor(NodeInfo $seller, NodeInfo $buyer): string
    {
        return bcmul($this->partyShare($seller), $this->partyShare($buyer), 12);
    }

    private function partyShare(NodeInfo $node): string
    {
        return $node->method === ConsolidationMethod::Full ? '1.000000000000' : bcdiv($node->effectivePct, '100', 12);
    }
}
