<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;
use Modules\ProjectPortfolio\Services\WbsRollupCalculator;

final readonly class RecalculateCriticalPathCommand
{
    public function __construct(
        private WbsRollupCalculator $rollup,
        private CriticalPathEngine $cpm,
    ) {}

    public function handle(Project $project): void
    {
        DB::transaction(function () use ($project): void {
            $this->rollup->recalculate($project);
            $this->cpm->recalculate($project);
        });
    }
}
