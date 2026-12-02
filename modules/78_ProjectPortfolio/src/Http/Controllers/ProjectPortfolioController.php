<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Modules\ProjectPortfolio\Commands\CreateProjectCommand;
use Modules\ProjectPortfolio\Commands\CreateProjectFromTemplateCommand;
use Modules\ProjectPortfolio\Commands\DeleteProjectCommand;
use Modules\ProjectPortfolio\Commands\RecalculateCriticalPathCommand;
use Modules\ProjectPortfolio\Commands\UpdateProjectCommand;
use Modules\ProjectPortfolio\Http\Requests\InstantiateTemplateRequest;
use Modules\ProjectPortfolio\Http\Requests\StoreProjectRequest;
use Modules\ProjectPortfolio\Http\Requests\UpdateProjectRequest;
use Modules\ProjectPortfolio\Http\Resources\ProjectBaselineResource;
use Modules\ProjectPortfolio\Http\Resources\ProjectResource;
use Modules\ProjectPortfolio\Http\Resources\TaskDependencyResource;
use Modules\ProjectPortfolio\Http\Resources\WbsNodeResource;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Queries\GetPortfolioOverviewQuery;
use Modules\ProjectPortfolio\Queries\GetProjectGanttTreeQuery;

final class ProjectPortfolioController extends Controller
{
    public function index(Request $request, GetPortfolioOverviewQuery $query): JsonResponse
    {
        $result = $query->handle($request->only(['status', 'project_type', 'search']));

        return response()->json([
            'success' => true,
            'message' => 'Portfolio overview retrieved.',
            'data' => [
                'kpis' => $result['kpis'],
                'projects' => ProjectResource::collection($result['projects']),
            ],
        ]);
    }

    public function templates(): JsonResponse
    {
        $templates = Project::query()->where('is_template', true)->orderBy('name')->get();

        return response()->json([
            'success' => true,
            'message' => 'Project templates retrieved.',
            'data' => ProjectResource::collection($templates),
        ]);
    }

    public function store(StoreProjectRequest $request, CreateProjectCommand $command): JsonResponse
    {
        // The tenant comes from the active tenant context (BelongsToTenant), never from the payload or the user row.
        $project = $command->handle($request->validated());

        return response()->json([
            'success' => true,
            'message' => 'Project created.',
            'data' => new ProjectResource($project),
        ], 201);
    }

    public function show(Project $project, GetProjectGanttTreeQuery $query): JsonResponse
    {
        $tree = $query->handle($project);

        return response()->json([
            'success' => true,
            'message' => 'Project Gantt tree retrieved.',
            'data' => [
                'project' => new ProjectResource($tree['project']),
                'nodes' => WbsNodeResource::collection($tree['nodes']),
                'dependencies' => TaskDependencyResource::collection($tree['dependencies']),
                'baselines' => ProjectBaselineResource::collection($tree['baselines']),
            ],
        ]);
    }

    public function update(UpdateProjectRequest $request, Project $project, UpdateProjectCommand $command): JsonResponse
    {
        $updated = $command->handle($project, $request->validated());

        return response()->json([
            'success' => true,
            'message' => 'Project updated.',
            'data' => new ProjectResource($updated),
        ]);
    }

    public function destroy(Project $project, DeleteProjectCommand $command): JsonResponse
    {
        $command->handle($project);

        return response()->json([
            'success' => true,
            'message' => 'Project deleted.',
            'data' => null,
        ]);
    }

    public function instantiateTemplate(
        InstantiateTemplateRequest $request,
        Project $template,
        CreateProjectFromTemplateCommand $command,
    ): JsonResponse {
        abort_unless($template->is_template, 404);

        $project = $command->handle($template, $request->validated());

        return response()->json([
            'success' => true,
            'message' => 'Project created from template.',
            'data' => new ProjectResource($project),
        ], 201);
    }

    public function recalculateCpm(Project $project, RecalculateCriticalPathCommand $command): JsonResponse
    {
        $command->handle($project);

        return response()->json([
            'success' => true,
            'message' => 'Critical path recalculated.',
            'data' => null,
        ]);
    }
}
