<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Services;

use InvalidArgumentException;

/**
 * ISO 2859-1 (ANSI/ASQ Z1.4) single sampling plan, normal inspection, general inspection levels I, II and III.
 *
 * The lot size selects a sample size code letter (Table 1); the code letter and the AQL select the plan (Table 2-A). Table 2-A is
 * built from its structure instead of being typed cell by cell: the acceptance number depends only on (code letter index + AQL
 * index), the plans being the diagonals 0, 1, 2, 3, 5, 7, 10, 14, 21; cells left of the first plan point down to it and cells
 * right of the last plan point up to it. A plan that needs a sample as large as the lot becomes a 100 % inspection.
 *
 * These are reference values: verify them against the licensed standard before certifying with them.
 */
final class AqlSamplingPlan
{
    /** @var list<float> AQL values in percent non-conforming, in the standard's R5 series. */
    public const array AqlSeries = [0.065, 0.10, 0.15, 0.25, 0.40, 0.65, 1.0, 1.5, 2.5, 4.0, 6.5];

    /** @var list<int> Sample size of the code letters A, B, C, D, E, F, G, H, J, K, L, M, N, P, Q, R. */
    private const array LetterSampleSize = [2, 3, 5, 8, 13, 20, 32, 50, 80, 125, 200, 315, 500, 800, 1250, 2000];

    private const string Letters = 'ABCDEFGHJKLMNPQR';

    /** @var list<int> Acceptance numbers of the diagonals, from the first plan (s = 10) to the last (s = 20). */
    private const array AcceptanceNumbers = [0, 1, 2, 3, 5, 7, 10, 14, 21];

    /** @var array<int, array{0: int, 1: int, 2: int}> Upper lot size, then the code letter index for levels I, II and III. */
    private const array CodeLetterByLotSize = [
        [8, 0, 0, 1], [15, 0, 1, 2], [25, 1, 2, 3], [50, 2, 3, 4], [90, 2, 4, 5], [150, 3, 5, 6], [280, 4, 6, 7], [500, 5, 7, 8],
        [1200, 6, 8, 9], [3200, 7, 9, 10], [10000, 8, 10, 11], [35000, 9, 11, 12], [150000, 10, 12, 13], [500000, 11, 13, 14],
        [PHP_INT_MAX, 12, 14, 15],
    ];

    /**
     * @return array{code_letter: string, sample_size: int, accept: int, reject: int, aql: float, inspection_level: string, lot_size: int, full_inspection: bool}
     */
    public static function plan(int $lotSize, float $aql, string $level = 'II'): array
    {
        if ($lotSize < 1) {
            throw new InvalidArgumentException('The lot size must be at least 1.');
        }

        $levelColumn = match ($level) {
            'I' => 1,
            'II' => 2,
            'III' => 3,
            default => throw new InvalidArgumentException("Unsupported inspection level [{$level}]."),
        };

        $aqlIndex = array_search(round($aql, 3), array_map(static fn (float $value): float => round($value, 3), self::AqlSeries), true);

        if ($aqlIndex === false) {
            throw new InvalidArgumentException("AQL [{$aql}] is not in the standard series.");
        }

        $letterIndex = 0;

        foreach (self::CodeLetterByLotSize as $row) {
            if ($lotSize <= $row[0]) {
                $letterIndex = $row[$levelColumn];

                break;
            }
        }

        // Diagonal of the standard: first plan at s = 10, last at s = 20; the cells in between the gap (s = 11, 12) point up / down.
        $diagonal = $letterIndex + $aqlIndex;
        $planDiagonal = match (true) {
            $diagonal <= 10 => 10,
            $diagonal === 11 => 10,
            $diagonal === 12 => 13,
            $diagonal >= 20 => 20,
            default => $diagonal,
        };

        $planLetter = max(0, min(15, $planDiagonal - $aqlIndex));
        $accept = self::AcceptanceNumbers[self::acceptanceSlot($planDiagonal)];
        $sampleSize = self::LetterSampleSize[$planLetter];

        if ($sampleSize >= $lotSize) {
            return [
                'code_letter' => self::Letters[$planLetter],
                'sample_size' => $lotSize,
                'accept' => 0,
                'reject' => 1,
                'aql' => $aql,
                'inspection_level' => $level,
                'lot_size' => $lotSize,
                'full_inspection' => true,
            ];
        }

        return [
            'code_letter' => self::Letters[$planLetter],
            'sample_size' => $sampleSize,
            'accept' => $accept,
            'reject' => $accept + 1,
            'aql' => $aql,
            'inspection_level' => $level,
            'lot_size' => $lotSize,
            'full_inspection' => false,
        ];
    }

    /**
     * Index in AcceptanceNumbers of a diagonal: 10 -> 0, 13 -> 1, 14 -> 2, ... 20 -> 8.
     */
    private static function acceptanceSlot(int $diagonal): int
    {
        return $diagonal <= 10 ? 0 : $diagonal - 12;
    }
}
