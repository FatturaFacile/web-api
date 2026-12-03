<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GroupConsolidation\Application\Services\NodeService;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use Modules\GroupConsolidation\Http\Requests\SaveNodeRequest;
use Modules\GroupConsolidation\Http\Resources\NodeResource;
use OpenApi\Attributes as OA;

/**
 * The ownership tree of the group (Albero delle Partecipazioni).
 */
final class NodeController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/nodes', operationId: 'groupConsolidationNodesIndex', summary: 'Nodes of the ownership tree as a flat list', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Nodes')])]
    public function index(string $id, PerimeterGuard $guard, NodeService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse(NodeResource::collection($service->list($perimeter)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/ownership-tree', operationId: 'groupConsolidationNodesTree', summary: 'Ownership tree with direct, effective and minority percentages and the consistency issues', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Tree')])]
    public function tree(string $id, PerimeterGuard $guard, NodeService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('view', $perimeter);

        $tree = $service->tree($perimeter);

        return $this->successResponse(NodeResource::collection($tree['roots']), $this->message('loaded'), 200, [
            'valid' => array_filter($tree['issues'], static fn (array $issue): bool => $issue['code'] !== 'below_significant_influence') === [],
            'issues' => $tree['issues'],
        ]);
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/nodes', operationId: 'groupConsolidationNodesStore', summary: 'Add a node to the ownership tree', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Node')])]
    public function store(SaveNodeRequest $request, string $id, PerimeterGuard $guard, NodeService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('update', $perimeter);

        return $this->createdResponse(new NodeResource($service->create($perimeter, $request->nodeData(), $this->userId())), $this->message('node_saved'));
    }

    #[OA\Put(path: '/api/v1/group-consolidation/nodes/{nodeId}', operationId: 'groupConsolidationNodesUpdate', summary: 'Change a node of the ownership tree', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Node')])]
    public function update(SaveNodeRequest $request, string $nodeId, PerimeterGuard $guard, NodeService $service): JsonResponse
    {
        $node = $guard->findNode($nodeId);
        Gate::authorize('update', $node);

        return $this->successResponse(new NodeResource($service->update($node, $request->nodeData(), $this->userId())), $this->message('node_saved'));
    }

    #[OA\Delete(path: '/api/v1/group-consolidation/nodes/{nodeId}', operationId: 'groupConsolidationNodesDestroy', summary: 'Remove a node without children from the ownership tree', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $nodeId, PerimeterGuard $guard, NodeService $service): JsonResponse
    {
        $node = $guard->findNode($nodeId);
        Gate::authorize('delete', $node);
        $service->delete($node, $this->userId());

        return $this->successResponse(null, $this->message('node_deleted'));
    }
}
