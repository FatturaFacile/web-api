<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

/**
 * Multi-payer splitting engine. The amount of the episode (integer cents) goes through the payers in order: base insurance (LAMal / LAINF / FASI / FASDAC /
 * UniSalute / Previmedical) first, then the supplementary insurance (LCA) on what the patient would still owe. Every payer applies, in this order:
 * the covered quota, the patient deductible (franchigia), the co-pay (scoperto) on the rest, and the ceiling (massimale) on what it pays; the excess over the
 * ceiling and the uncovered quota stay with the patient (or with the next payer). What is left after the last payer is the patient balance.
 */
final class MultiPayerSplitter
{
    /**
     * @param  list<array{payer_type: string, payer_name: string, coverage_percent: float, deductible_remaining: float, copay_percent: float, ceiling_remaining: float|null}>  $payers
     * @return array{claims: list<array{sequence: int, payer_type: string, payer_name: string, gross_cents: int, covered_cents: int, deductible_cents: int, copay_cents: int, excess_cents: int, uncovered_cents: int, patient_cents: int}>, patient_cents: int, insurer_cents: int}
     */
    public function split(int $totalCents, array $payers): array
    {
        $remaining = $totalCents;
        $claims = [];
        $insurer = 0;

        foreach ($payers as $index => $payer) {
            $eligible = $remaining;
            $coveredPool = (int) round($eligible * min(100.0, max(0.0, $payer['coverage_percent'])) / 100);
            $uncovered = $eligible - $coveredPool;

            $deductible = min((int) round(max(0.0, $payer['deductible_remaining']) * 100), $coveredPool);
            $afterDeductible = $coveredPool - $deductible;
            $copay = (int) round($afterDeductible * min(100.0, max(0.0, $payer['copay_percent'])) / 100);
            $baseCover = $afterDeductible - $copay;

            $ceiling = $payer['ceiling_remaining'] === null ? null : (int) round(max(0.0, $payer['ceiling_remaining']) * 100);
            $covered = $ceiling === null ? $baseCover : min($baseCover, $ceiling);
            $excess = $baseCover - $covered;

            $patientPart = $deductible + $copay + $excess + $uncovered;

            $claims[] = [
                'sequence' => $index + 1,
                'payer_type' => $payer['payer_type'],
                'payer_name' => $payer['payer_name'],
                'gross_cents' => $eligible,
                'covered_cents' => $covered,
                'deductible_cents' => $deductible,
                'copay_cents' => $copay,
                'excess_cents' => $excess,
                'uncovered_cents' => $uncovered,
                'patient_cents' => $patientPart,
            ];

            $insurer += $covered;
            $remaining = $patientPart;
        }

        return ['claims' => $claims, 'patient_cents' => $remaining, 'insurer_cents' => $insurer];
    }
}
