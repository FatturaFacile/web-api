<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Services\PaCupCigPropagationService;

final readonly class UpdateProjectCommand
{
    public function __construct(
        private PaCupCigPropagationService $paPropagation,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function handle(Project $project, array $data): Project
    {
        return DB::transaction(function () use ($project, $data): Project {
            $project->update($data);
            $project->refresh();
            $this->paPropagation->propagate($project);

            return $project;
        });
    }
}
