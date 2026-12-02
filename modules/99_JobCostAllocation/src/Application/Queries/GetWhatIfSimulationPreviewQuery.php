<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Queries;

use Modules\JobCostAllocation\Models\JobCostAllocationRun;

/** The stored preview of a run: the pool x job matrix, the hours reconciliation, the job margins and the Sankey nodes and links. */
final class GetWhatIfSimulationPreviewQuery
{
    /**
     * @return array<string, mixed>
     */
    public function execute(string $runId): array
    {
        $run = JobCostAllocationRun::query()->findOrFail($runId);

        return ['run_id' => $run->id, 'status' => $run->status->value, 'preview' => $run->preview ?? []];
    }
}
