<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Services;

/**
 * Pareto of the downtime: causes ranked by lost seconds with the share and the cumulative share.
 */
final class ParetoBuilder
{
    /**
     * @param  array<string, array{seconds: int, count: int}>  $causes
     * @return array{total_seconds: int, items: list<array{category: string, seconds: int, count: int, pct: float, cumulative_pct: float}>}
     */
    public static function build(array $causes): array
    {
        uasort($causes, static fn (array $a, array $b): int => $b['seconds'] <=> $a['seconds']);

        $total = array_sum(array_column($causes, 'seconds'));
        $cumulative = 0.0;
        $items = [];

        foreach ($causes as $category => $row) {
            $pct = $total > 0 ? $row['seconds'] / $total * 100 : 0.0;
            $cumulative += $pct;
            $items[] = [
                'category' => (string) $category,
                'seconds' => $row['seconds'],
                'count' => $row['count'],
                'pct' => round($pct, 2),
                'cumulative_pct' => round(min(100.0, $cumulative), 2),
            ];
        }

        return ['total_seconds' => $total, 'items' => $items];
    }
}
