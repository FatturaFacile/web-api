<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Services;

use DomainException;
use Illuminate\Support\Collection;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Enums\WbsNodeType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Models\WbsNode;

final class CriticalPathEngine
{
    public function wouldCreateCycle(string $projectId, string $predecessorId, string $successorId): bool
    {
        if ($predecessorId === $successorId) {
            return true;
        }

        /** @var Collection<int, TaskDependency> $deps */
        $deps = TaskDependency::query()
            ->where('project_id', $projectId)
            ->get(['predecessor_node_id', 'successor_node_id']);

        /** @var array<string, list<string>> $adj */
        $adj = [];
        foreach ($deps as $dep) {
            $adj[(string) $dep->predecessor_node_id][] = (string) $dep->successor_node_id;
        }
        $adj[$predecessorId][] = $successorId;

        // BFS from successorId to see if predecessorId is reachable
        $visited = [];
        $queue = [$successorId];
        while ($queue !== []) {
            $current = array_shift($queue);
            if ($current === $predecessorId) {
                return true;
            }
            if (isset($visited[$current])) {
                continue;
            }
            $visited[$current] = true;
            foreach ($adj[$current] ?? [] as $next) {
                if (! isset($visited[$next])) {
                    $queue[] = $next;
                }
            }
        }

        return false;
    }

    public function recalculate(Project $project): void
    {
        /** @var Collection<string, WbsNode> $nodes */
        $nodes = WbsNode::query()
            ->where('project_id', $project->id)
            ->get()
            ->keyBy('id');

        if ($nodes->isEmpty()) {
            return;
        }

        /** @var Collection<int, TaskDependency> $dependencies */
        $dependencies = TaskDependency::query()
            ->where('project_id', $project->id)
            ->get();

        /** @var array<string, list<TaskDependency>> $outgoing */
        $outgoing = [];
        /** @var array<string, list<TaskDependency>> $incoming */
        $incoming = [];
        /** @var array<string, int> $inDegree */
        $inDegree = [];

        foreach ($nodes->keys() as $nodeId) {
            $id = (string) $nodeId;
            $outgoing[$id] = [];
            $incoming[$id] = [];
            $inDegree[$id] = 0;
        }

        foreach ($dependencies as $dep) {
            $pred = (string) $dep->predecessor_node_id;
            $succ = (string) $dep->successor_node_id;
            if (! $nodes->has($pred) || ! $nodes->has($succ)) {
                continue;
            }
            $outgoing[$pred][] = $dep;
            $incoming[$succ][] = $dep;
            $inDegree[$succ]++;
        }

        // Kahn's topological sort
        $queue = [];
        foreach ($inDegree as $id => $deg) {
            if ($deg === 0) {
                $queue[] = $id;
            }
        }

        /** @var list<string> $topoOrder */
        $topoOrder = [];
        while ($queue !== []) {
            $u = array_shift($queue);
            $topoOrder[] = $u;
            foreach ($outgoing[$u] as $dep) {
                $v = (string) $dep->successor_node_id;
                $inDegree[$v]--;
                if ($inDegree[$v] === 0) {
                    $queue[] = $v;
                }
            }
        }

        if (count($topoOrder) !== $nodes->count()) {
            throw new DomainException('Cycle detected in project task dependencies.');
        }

        /** @var array<string, int> $durations */
        $durations = [];
        foreach ($nodes as $id => $node) {
            $durations[(string) $id] = $node->node_type === WbsNodeType::Milestone
                ? 0
                : max(0, (int) $node->duration_days);
        }

        /** @var array<string, int> $es */
        $es = [];
        /** @var array<string, int> $ef */
        $ef = [];

        // Forward pass
        foreach ($topoOrder as $u) {
            $earlyStart = 0;
            $uDur = $durations[$u];

            foreach ($incoming[$u] as $dep) {
                $p = (string) $dep->predecessor_node_id;
                $lag = (int) $dep->lag_days;
                $candidate = match ($dep->dependency_type) {
                    DependencyType::FS => $ef[$p] + $lag,
                    DependencyType::SS => $es[$p] + $lag,
                    DependencyType::FF => $ef[$p] + $lag - $uDur,
                    DependencyType::SF => $es[$p] + $lag - $uDur,
                };
                if ($candidate > $earlyStart) {
                    $earlyStart = $candidate;
                }
            }

            $es[$u] = max(0, $earlyStart);
            $ef[$u] = $es[$u] + $uDur;
        }

        $projectFinish = $ef !== [] ? max($ef) : 0;

        /** @var array<string, int> $ls */
        $ls = [];
        /** @var array<string, int> $lf */
        $lf = [];

        // Backward pass
        foreach (array_reverse($topoOrder) as $u) {
            $lateFinish = $projectFinish;
            $uDur = $durations[$u];

            foreach ($outgoing[$u] as $dep) {
                $v = (string) $dep->successor_node_id;
                $lag = (int) $dep->lag_days;
                $candidate = match ($dep->dependency_type) {
                    DependencyType::FS => $ls[$v] - $lag,
                    DependencyType::SS => $ls[$v] - $lag + $uDur,
                    DependencyType::FF => $lf[$v] - $lag,
                    DependencyType::SF => $lf[$v] - $lag + $uDur,
                };
                if ($candidate < $lateFinish) {
                    $lateFinish = $candidate;
                }
            }

            $lf[$u] = $lateFinish;
            $ls[$u] = $lateFinish - $uDur;
        }

        // Compute floats & persist
        foreach ($topoOrder as $u) {
            $totalFloat = $ls[$u] - $es[$u];
            $freeFloat = $projectFinish - $ef[$u];

            if ($outgoing[$u] !== []) {
                $minSlack = PHP_INT_MAX;
                foreach ($outgoing[$u] as $dep) {
                    $v = (string) $dep->successor_node_id;
                    $lag = (int) $dep->lag_days;
                    $slack = match ($dep->dependency_type) {
                        DependencyType::FS => $es[$v] - ($ef[$u] + $lag),
                        DependencyType::SS => $es[$v] - ($es[$u] + $lag),
                        DependencyType::FF => $ef[$v] - ($ef[$u] + $lag),
                        DependencyType::SF => $ef[$v] - ($es[$u] + $lag),
                    };
                    if ($slack < $minSlack) {
                        $minSlack = $slack;
                    }
                }
                $freeFloat = max(0, $minSlack);
            }

            /** @var WbsNode $node */
            $node = $nodes->get($u);
            $node->update([
                'early_start' => $es[$u],
                'early_finish' => $ef[$u],
                'late_start' => $ls[$u],
                'late_finish' => $lf[$u],
                'total_float_days' => $totalFloat,
                'free_float_days' => max(0, $freeFloat),
                'is_critical' => $totalFloat <= 0,
            ]);
        }
    }
}
