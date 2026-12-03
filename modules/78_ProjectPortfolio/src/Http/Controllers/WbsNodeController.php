<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Controllers;

use Illuminate\Http\JsonResponse;
use Illuminate\Routing\Controller;
use Modules\ProjectPortfolio\Commands\CreateOrUpdateWbsNodeCommand;
use Modules\ProjectPortfolio\Commands\DeleteWbsNodeCommand;
use Modules\ProjectPortfolio\Commands\MoveOrReorderWbsNodeCommand;
use Modules\ProjectPortfolio\Http\Requests\MoveWbsNodeRequest;
use Modules\ProjectPortfolio\Http\Requests\StoreWbsNodeRequest;
use Modules\ProjectPortfolio\Http\Requests\UpdateWbsNodeRequest;
use Modules\ProjectPortfolio\Http\Resources\WbsNodeResource;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\WbsNode;

final class WbsNodeController extends Controller
{
    public function store(
        StoreWbsNodeRequest $request,
        Project $project,
        CreateOrUpdateWbsNodeCommand $command,
    ): JsonResponse {
        $node = $command->handle($project, $request->validated());

        return response()->json([
            'success' => true,
            'message' => 'WBS node created.',
            'data' => new WbsNodeResource($node),
        ], 201);
    }

    public function update(
        UpdateWbsNodeRequest $request,
        Project $project,
        WbsNode $node,
        CreateOrUpdateWbsNodeCommand $command,
    ): JsonResponse {
        $project->ensureOwns($node);

        $updated = $command->handle($project, $request->validated(), $node);

        return response()->json([
            'success' => true,
            'message' => 'WBS node updated.',
            'data' => new WbsNodeResource($updated),
        ]);
    }

    public function move(
        MoveWbsNodeRequest $request,
        Project $project,
        WbsNode $node,
        MoveOrReorderWbsNodeCommand $command,
    ): JsonResponse {
        $project->ensureOwns($node);

        $moved = $command->handle(
            $project,
            $node,
            $request->validated('parent_node_id'),
            (int) $request->validated('sort_order', $node->sort_order),
        );

        return response()->json([
            'success' => true,
            'message' => 'WBS node moved.',
            'data' => new WbsNodeResource($moved),
        ]);
    }

    public function destroy(Project $project, WbsNode $node, DeleteWbsNodeCommand $command): JsonResponse
    {
        $project->ensureOwns($node);

        $command->handle($project, $node);

        return response()->json([
            'success' => true,
            'message' => 'WBS node deleted.',
            'data' => null,
        ]);
    }
}
