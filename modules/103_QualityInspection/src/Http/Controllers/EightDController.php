<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityInspection\Application\Commands\ManageCapa8DWorkflowCommand;
use Modules\QualityInspection\Http\Controllers\Concerns\InteractsWithQualityInspection;
use Modules\QualityInspection\Http\Requests\EightDActionRequest;
use Modules\QualityInspection\Http\Requests\LinkNcrRequest;
use Modules\QualityInspection\Http\Requests\SaveEightDRequest;
use Modules\QualityInspection\Http\Requests\VerifyEightDRequest;
use Modules\QualityInspection\Http\Resources\EightDResource;
use Modules\QualityInspection\Models\QiEightD;
use Modules\QualityInspection\Services\EightDService;
use OpenApi\Attributes as OA;

/**
 * 8D / CAPA investigations: D1 team, D2 5W2H, D3 containment, D4 root cause (5 whys, Ishikawa), D5 corrective, D6 validation, D7 preventive
 * and D8 effectiveness verification.
 */
final class EightDController extends Controller
{
    use ApiResponse;
    use InteractsWithQualityInspection;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/quality/eight-d', operationId: 'qiEightDIndex', summary: '8D investigations (filter by status, discipline, ncr_id, lead_owner_id)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigations')])]
    public function index(EightDService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiEightD::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), EightDResource::class);
    }

    #[OA\Post(path: '/api/v1/quality/eight-d', operationId: 'qiEightDStore', summary: 'Open an 8D investigation for one or more NCRs', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: '8D investigation')])]
    public function store(SaveEightDRequest $request, EightDService $service): JsonResponse
    {
        Gate::authorize('create', QiEightD::class);

        return $this->createdResponse(new EightDResource($service->handle(new ManageCapa8DWorkflowCommand('create', null, $request->validated(), $this->userId()))), 'qi.saved');
    }

    #[OA\Get(path: '/api/v1/quality/eight-d/{id}', operationId: 'qiEightDShow', summary: 'An 8D investigation with its NCRs and tasks', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function show(string $id, EightDService $service): JsonResponse
    {
        $investigation = $service->find($id);
        Gate::authorize('view', $investigation);

        return $this->successResponse(new EightDResource($investigation), 'qi.loaded');
    }

    #[OA\Put(path: '/api/v1/quality/eight-d/{id}', operationId: 'qiEightDUpdate', summary: 'Change the content of the disciplines of an open 8D investigation', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function update(SaveEightDRequest $request, string $id, EightDService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('update', $id, $request->validated(), $this->userId()));
    }

    #[OA\Post(path: '/api/v1/quality/eight-d/{id}/ncrs', operationId: 'qiEightDLinkNcr', summary: 'Link one more NCR to an 8D investigation', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function linkNcr(LinkNcrRequest $request, string $id, EightDService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('link_ncr', $id, $request->validated(), $this->userId()));
    }

    #[OA\Post(path: '/api/v1/quality/eight-d/{id}/actions', operationId: 'qiEightDActionStore', summary: 'Add a containment (D3), corrective (D5) or preventive (D7) task', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function addAction(EightDActionRequest $request, string $id, EightDService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('add_action', $id, $request->validated(), $this->userId()));
    }

    #[OA\Put(path: '/api/v1/quality/eight-d/{id}/actions/{actionId}', operationId: 'qiEightDActionUpdate', summary: 'Change a task (owner, due date, status)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function updateAction(EightDActionRequest $request, string $id, string $actionId, EightDService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('update_action', $id, $request->validated() + ['action_id' => $actionId], $this->userId()));
    }

    #[OA\Delete(path: '/api/v1/quality/eight-d/{id}/actions/{actionId}', operationId: 'qiEightDActionDestroy', summary: 'Remove a task', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function removeAction(string $id, string $actionId, EightDService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('remove_action', $id, ['action_id' => $actionId], $this->userId()));
    }

    #[OA\Post(path: '/api/v1/quality/eight-d/{id}/advance', operationId: 'qiEightDAdvance', summary: 'Move to the next discipline once the current one is complete', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function advance(string $id, EightDService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('advance', $id, [], $this->userId()));
    }

    #[OA\Post(path: '/api/v1/quality/eight-d/{id}/verify', operationId: 'qiEightDVerify', summary: 'D8 effectiveness verification: effective signs off and closes, not effective returns to D4', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: '8D investigation')])]
    public function verify(VerifyEightDRequest $request, string $id, EightDService $service): JsonResponse
    {
        Gate::authorize('approve', $service->find($id));

        return $this->respond($service, new ManageCapa8DWorkflowCommand('verify', $id, $request->validated(), $this->userId()));
    }

    private function respond(EightDService $service, ManageCapa8DWorkflowCommand $command): JsonResponse
    {
        return $this->successResponse(new EightDResource($service->handle($command)), 'qi.saved');
    }
}
