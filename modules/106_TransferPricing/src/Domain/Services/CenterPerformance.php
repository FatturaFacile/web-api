<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Services;

/**
 * P&L scorecard of a responsibility center from its figures (cents):
 *   contribution margin = external revenue + internal transfers in - direct costs - internal transfers out
 *   EBIT (operating profit) = contribution margin - indirect costs
 *   ROCE = EBIT / capital employed, ROI = operating profit / invested capital (both on the rolled-up invested capital of the center and its children).
 * "Transfers in" are the internal credits of what the center delivers to other centers, "transfers out" the internal charges it bears for what it receives.
 */
final class CenterPerformance
{
    /**
     * @return array{external_revenue: string, internal_transfers_in: string, direct_costs: string, indirect_costs: string, internal_transfers_out: string, contribution_margin: string, ebit: string, capital_employed: string, roce_pct: float|null, roi_pct: float|null}
     */
    public static function scorecard(int $externalRevenue, int $transfersIn, int $directCosts, int $indirectCosts, int $transfersOut, int $capital): array
    {
        $contribution = $externalRevenue + $transfersIn - $directCosts - $transfersOut;
        $ebit = $contribution - $indirectCosts;

        return [
            'external_revenue' => Cents::format($externalRevenue),
            'internal_transfers_in' => Cents::format($transfersIn),
            'direct_costs' => Cents::format($directCosts),
            'indirect_costs' => Cents::format($indirectCosts),
            'internal_transfers_out' => Cents::format($transfersOut),
            'contribution_margin' => Cents::format($contribution),
            'ebit' => Cents::format($ebit),
            'capital_employed' => Cents::format($capital),
            'roce_pct' => $capital > 0 ? Cents::ratioPercent($ebit, $capital, 2) : null,
            'roi_pct' => $capital > 0 ? Cents::ratioPercent($ebit, $capital, 2) : null,
        ];
    }
}
