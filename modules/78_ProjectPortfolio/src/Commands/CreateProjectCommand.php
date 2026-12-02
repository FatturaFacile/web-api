<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Commands;

use Illuminate\Support\Facades\DB;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Services\PaCupCigPropagationService;

final readonly class CreateProjectCommand
{
    public function __construct(
        private PaCupCigPropagationService $paPropagation,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function handle(array $data): Project
    {
        return DB::transaction(function () use ($data): Project {
            /** @var Project $project */
            $project = Project::query()->create($data);
            $this->paPropagation->propagate($project);

            return $project;
        });
    }
}
