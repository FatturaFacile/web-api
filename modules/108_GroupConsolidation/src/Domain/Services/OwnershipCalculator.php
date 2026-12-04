<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Effective ownership of the group over every node of a multi-tier holding chain (Holding -> Sub-Holding -> Operating subsidiary).
 *
 * The effective percentage of a node is the product of the direct percentages along the path from the holding; the non-controlling interest is the rest
 * (100 - effective). The group controls a node when every link of the path holds more than 50% (control chain): that node is consolidated in full. A node
 * held with 20% to 50% (or below control in the chain) is an associate, carried with the equity method; below 20% it is proportional by default (it should
 * normally be left out of the perimeter, the validation warns about it).
 */
final class OwnershipCalculator
{
    private const int MaxDepth = 25;

    /**
     * @param  list<array{id: string, parent_id: string|null, direct_pct: string}>  $nodes
     * @return array{nodes: array<string, array{effective: string, nci: string, control_chain: bool, depth: int, suggested_method: ConsolidationMethod}>, issues: list<array{code: string, node_id: string|null, params: array<string, scalar>}>}
     */
    public function calculate(array $nodes): array
    {
        $byId = [];
        $children = [];
        $issues = [];

        foreach ($nodes as $node) {
            $byId[$node['id']] = $node;
        }

        $roots = [];

        foreach ($byId as $id => $node) {
            $parent = $node['parent_id'];

            if ($parent === null) {
                $roots[] = $id;

                continue;
            }

            if (! isset($byId[$parent])) {
                $issues[] = ['code' => 'orphan_parent', 'node_id' => $id, 'params' => []];

                continue;
            }

            if ($parent === $id) {
                $issues[] = ['code' => 'ownership_cycle', 'node_id' => $id, 'params' => []];

                continue;
            }

            $children[$parent][] = $id;

            $direct = $node['direct_pct'];

            if (Dec::cmp($direct, '0') <= 0 || Dec::cmp($direct, '100') > 0) {
                $issues[] = ['code' => 'invalid_direct_percentage', 'node_id' => $id, 'params' => ['percentage' => $direct]];
            }
        }

        if ($byId !== [] && $roots === []) {
            $issues[] = ['code' => 'missing_holding', 'node_id' => null, 'params' => []];
        }

        if (count($roots) > 1) {
            foreach (array_slice($roots, 1) as $extra) {
                $issues[] = ['code' => 'multiple_holdings', 'node_id' => $extra, 'params' => []];
            }
        }

        $result = [];
        $queue = [];

        foreach ($roots as $root) {
            $result[$root] = ['effective' => '100.0000', 'nci' => '0.0000', 'control_chain' => true, 'depth' => 0, 'suggested_method' => ConsolidationMethod::Full];
            $queue[] = $root;
        }

        while ($queue !== []) {
            $current = array_shift($queue);

            foreach ($children[$current] ?? [] as $child) {
                if (isset($result[$child])) {
                    continue;
                }

                $parentState = $result[$current];
                $direct = $byId[$child]['direct_pct'];
                $effective = Dec::norm(bcdiv(bcmul($parentState['effective'], $direct, 12), '100', 12));
                $depth = $parentState['depth'] + 1;

                if ($depth > self::MaxDepth) {
                    $issues[] = ['code' => 'ownership_too_deep', 'node_id' => $child, 'params' => ['depth' => $depth]];

                    continue;
                }

                $controlChain = $parentState['control_chain'] && Dec::cmp($direct, '50') > 0;

                $result[$child] = [
                    'effective' => $effective,
                    'nci' => Dec::sub('100', $effective),
                    'control_chain' => $controlChain,
                    'depth' => $depth,
                    'suggested_method' => $this->suggest($controlChain, $effective),
                ];
                $queue[] = $child;
            }
        }

        foreach (array_keys($byId) as $id) {
            if (! isset($result[$id]) && ! $this->hasIssue($issues, $id)) {
                $issues[] = ['code' => 'ownership_cycle', 'node_id' => $id, 'params' => []];
            }
        }

        foreach ($result as $id => $state) {
            if ($byId[$id]['parent_id'] !== null && Dec::cmp($state['effective'], '20') < 0) {
                $issues[] = ['code' => 'below_significant_influence', 'node_id' => $id, 'params' => ['effective' => $state['effective']]];
            }
        }

        return ['nodes' => $result, 'issues' => $issues];
    }

    public function suggest(bool $controlChain, string $effective): ConsolidationMethod
    {
        if ($controlChain) {
            return ConsolidationMethod::Full;
        }

        return Dec::cmp($effective, '20') >= 0 ? ConsolidationMethod::EquityMethod : ConsolidationMethod::Proportional;
    }

    /**
     * @param  list<array{code: string, node_id: string|null, params: array<string, scalar>}>  $issues
     */
    private function hasIssue(array $issues, string $nodeId): bool
    {
        foreach ($issues as $issue) {
            if ($issue['node_id'] === $nodeId) {
                return true;
            }
        }

        return false;
    }
}
