<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Services;

/**
 * Tunnel restriction codes (ADR 1.9.5 and 8.6): normalisation of the catalogue notation "(B/D)", the most restrictive code of a load and the passage check
 * of a tunnel category. The code before the slash applies to the carriage in tanks, the one after it to the carriage in packages.
 */
final class TunnelCodeResolver
{
    /**
     * @param  list<string>  $hierarchy  most to least restrictive
     */
    public function __construct(private readonly array $hierarchy = ['B', 'B/C', 'B/D', 'B/E', 'C', 'C/D', 'C/E', 'D', 'D/E', 'E', '-']) {}

    /** "(B/D)" and "b/d" become "B/D"; "(-)" becomes "-"; an empty or unknown value becomes null. */
    public function normalize(?string $code): ?string
    {
        if ($code === null) {
            return null;
        }

        $clean = strtoupper(trim(str_replace(['(', ')', ' '], '', $code)));

        if ($clean === '') {
            return null;
        }

        return in_array($clean, $this->hierarchy, true) ? $clean : null;
    }

    /**
     * @param  iterable<string|null>  $codes
     */
    public function mostRestrictive(iterable $codes): ?string
    {
        $best = null;
        $bestRank = PHP_INT_MAX;

        foreach ($codes as $code) {
            $normalized = $this->normalize($code);

            if ($normalized === null) {
                continue;
            }

            $rank = (int) array_search($normalized, $this->hierarchy, true);

            if ($rank < $bestRank) {
                $best = $normalized;
                $bestRank = $rank;
            }
        }

        return $best;
    }

    /**
     * Whether a load with this code may pass a tunnel of the given category (A to E; the packages letter is the one that counts): the code letter is the
     * most restrictive category the goods are forbidden in, so the tunnel category must stay below it.
     */
    public function mayPass(?string $code, string $tunnelCategory): bool
    {
        $normalized = $this->normalize($code);
        $tunnel = strtoupper($tunnelCategory);

        if ($normalized === null || $normalized === '-' || ! in_array($tunnel, ['A', 'B', 'C', 'D', 'E'], true)) {
            return true;
        }

        $parts = explode('/', $normalized);
        $letter = end($parts);

        return strcmp($tunnel, (string) $letter) < 0;
    }
}
