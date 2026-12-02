<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Services;

/**
 * Settlement of a claim against the policy terms. The amount the loss adjuster recognised (perizia) first bears the fixed deductible (franchigia);
 * on what remains the uncovered percentage (scoperto) applies, held between its minimum and its maximum cap and never above what remains. The result is
 * capped by the policy ceiling (massimale) or by the sub-limit of the covered asset when there is one. A policy normally sets only one of
 * deductible and uncovered share; when both are set they apply one after the other in this order.
 */
final class ClaimSettlementCalculator
{
    /**
     * @return array{recognized: string, deductible: string, uncovered: string, retained: string, limit: string|null, limit_applied: bool, net_indemnity: string}
     */
    public function settle(string $recognized, string $fixedDeductible, string $uncoveredPercent, string $uncoveredMin, ?string $uncoveredMax, ?string $limit): array
    {
        $recognized = Money::round($recognized);
        $deductible = Money::min(Money::round($fixedDeductible), $recognized);
        $afterDeductible = bcsub($recognized, $deductible, 2);

        $uncovered = '0.00';

        if (bccomp($uncoveredPercent, '0', 4) > 0) {
            $uncovered = Money::round(bcdiv(bcmul($afterDeductible, $uncoveredPercent, 8), '100', 8));
            $uncovered = Money::max($uncovered, Money::round($uncoveredMin));

            if ($uncoveredMax !== null && bccomp($uncoveredMax, '0', 2) > 0) {
                $uncovered = Money::min($uncovered, Money::round($uncoveredMax));
            }

            $uncovered = Money::min($uncovered, $afterDeductible);
        }

        $net = bcsub($afterDeductible, $uncovered, 2);
        $limitApplied = false;

        if ($limit !== null && bccomp($limit, '0', 2) > 0 && bccomp($net, $limit, 2) > 0) {
            $net = Money::round($limit);
            $limitApplied = true;
        }

        return [
            'recognized' => $recognized,
            'deductible' => $deductible,
            'uncovered' => $uncovered,
            'retained' => bcsub($recognized, $net, 2),
            'limit' => $limit === null ? null : Money::round($limit),
            'limit_applied' => $limitApplied,
            'net_indemnity' => $net,
        ];
    }
}
