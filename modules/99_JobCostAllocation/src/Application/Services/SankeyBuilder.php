<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Services;

use Modules\JobCostAllocation\Application\Support\AllocationResult;
use Modules\JobCostAllocation\Application\Support\Sankey;

/** Builds the Sankey payload (cost pool -> allocation driver -> job order) from an allocation result. Credits and zero flows are left out. */
final class SankeyBuilder
{
    public function build(AllocationResult $result): Sankey
    {
        $nodes = [];
        $flows = [];
        $links = [];
        $jobs = [];

        foreach ($result->jobs as $job) {
            $jobs[$job->id] = $job;
        }

        foreach ($result->allocations as $allocation) {
            $poolNode = 'pool:'.($allocation->poolId ?? 'indirect_labor');
            $driverNode = 'driver:'.$allocation->driver->value;

            foreach ($allocation->amounts as $projectId => $amount) {
                if (bccomp($amount, '0', 2) <= 0 || ! isset($jobs[$projectId])) {
                    continue;
                }

                $nodes[$poolNode] ??= [
                    'id' => $poolNode,
                    'type' => 'pool',
                    'label' => $allocation->poolId === null ? null : $allocation->name,
                    'label_key' => $allocation->poolId === null ? 'JOBCOST.V.POOL.INDIRECT_LABOR' : null,
                    'tier' => $allocation->tier?->value,
                ];
                $nodes[$driverNode] ??= ['id' => $driverNode, 'type' => 'driver', 'label' => null, 'label_key' => 'JOBCOST.V.DRIVER.'.$allocation->driver->value, 'tier' => null];
                $nodes['job:'.$projectId] ??= ['id' => 'job:'.$projectId, 'type' => 'job', 'label' => $jobs[$projectId]->number.' — '.$jobs[$projectId]->name, 'label_key' => null, 'tier' => null];

                $flows[$poolNode.'>'.$driverNode] = bcadd($flows[$poolNode.'>'.$driverNode] ?? '0.00', $amount, 2);
                $flows[$driverNode.'>job:'.$projectId] = bcadd($flows[$driverNode.'>job:'.$projectId] ?? '0.00', $amount, 2);
            }
        }

        foreach ($flows as $key => $value) {
            [$source, $target] = explode('>', $key, 2);
            $links[] = ['source' => $source, 'target' => $target, 'value' => $value];
        }

        return new Sankey(array_values($nodes), $links);
    }
}
