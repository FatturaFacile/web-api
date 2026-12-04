<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Controllers;

use DomainException;
use Illuminate\Http\JsonResponse;
use Illuminate\Routing\Controller;
use Modules\ProjectPortfolio\Commands\LinkTaskDependencyCommand;
use Modules\ProjectPortfolio\Commands\UnlinkTaskDependencyCommand;
use Modules\ProjectPortfolio\Commands\UpdateTaskDependencyCommand;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Http\Requests\LinkDependencyRequest;
use Modules\ProjectPortfolio\Http\Requests\UpdateDependencyRequest;
use Modules\ProjectPortfolio\Http\Resources\TaskDependencyResource;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;

final class TaskDependencyController extends Controller
{
    public function store(
        LinkDependencyRequest $request,
        Project $project,
        LinkTaskDependencyCommand $command,
    ): JsonResponse {
        $data = $request->validated();
        try {
            $dep = $command->handle(
                $project,
                (string) $data['predecessor_node_id'],
                (string) $data['successor_node_id'],
                DependencyType::from((string) ($data['dependency_type'] ?? 'FS')),
                (int) ($data['lag_days'] ?? 0),
            );
        } catch (DomainException $e) {
            return response()->json([
                'success' => false,
                'message' => $e->getMessage(),
                'data' => null,
            ], 422);
        }

        return response()->json([
            'success' => true,
            'message' => 'Task dependency linked.',
            'data' => new TaskDependencyResource($dep),
        ], 201);
    }

    public function update(
        UpdateDependencyRequest $request,
        Project $project,
        TaskDependency $dependency,
        UpdateTaskDependencyCommand $command,
    ): JsonResponse {
        $project->ensureOwns($dependency);

        $updated = $command->handle(
            $project,
            $dependency,
            DependencyType::from((string) $request->validated('dependency_type', $dependency->dependency_type->value)),
            (int) $request->validated('lag_days', $dependency->lag_days),
        );

        return response()->json([
            'success' => true,
            'message' => 'Task dependency updated.',
            'data' => new TaskDependencyResource($updated),
        ]);
    }

    public function destroy(
        Project $project,
        TaskDependency $dependency,
        UnlinkTaskDependencyCommand $command,
    ): JsonResponse {
        $project->ensureOwns($dependency);

        $command->handle($project, $dependency);

        return response()->json([
            'success' => true,
            'message' => 'Task dependency unlinked.',
            'data' => null,
        ]);
    }
}
