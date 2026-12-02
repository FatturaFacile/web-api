<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Services;

use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;

/**
 * Gaussian elimination with partial pivoting for the dense linear systems of the reciprocal allocation (a handful of service centers).
 */
final class LinearSystemSolver
{
    private const float EPSILON = 1e-12;

    /**
     * Solves A·x = b.
     *
     * @param  list<list<float>>  $a  square coefficient matrix
     * @param  list<float>  $b
     * @return list<float>
     */
    public static function solve(array $a, array $b): array
    {
        $n = count($b);

        for ($i = 0; $i < $n; $i++) {
            $a[$i][] = $b[$i];
        }

        for ($col = 0; $col < $n; $col++) {
            $pivot = $col;

            for ($row = $col + 1; $row < $n; $row++) {
                if (abs($a[$row][$col]) > abs($a[$pivot][$col])) {
                    $pivot = $row;
                }
            }

            if (abs($a[$pivot][$col]) < self::EPSILON) {
                throw IndustrialCostException::unprocessable('reciprocal_matrix_singular');
            }

            if ($pivot !== $col) {
                [$a[$pivot], $a[$col]] = [$a[$col], $a[$pivot]];
            }

            for ($row = $col + 1; $row < $n; $row++) {
                $factor = $a[$row][$col] / $a[$col][$col];

                if ($factor === 0.0) {
                    continue;
                }

                for ($k = $col; $k <= $n; $k++) {
                    $a[$row][$k] -= $factor * $a[$col][$k];
                }
            }
        }

        $x = array_fill(0, $n, 0.0);

        for ($row = $n - 1; $row >= 0; $row--) {
            $sum = $a[$row][$n];

            for ($k = $row + 1; $k < $n; $k++) {
                $sum -= $a[$row][$k] * $x[$k];
            }

            $x[$row] = $sum / $a[$row][$row];
        }

        return $x;
    }
}
