<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;

final readonly class DeleteProjectCommand
{
    public function handle(Project $project): void
    {
        DB::transaction(static function () use ($project): void {
            $project->delete();
        });
    }
}
