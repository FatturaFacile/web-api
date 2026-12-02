<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Services\ReorderService;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\ApproveReorderRequest;
use Modules\Cmms\Http\Requests\CreateReorderRequestRequest;
use Modules\Cmms\Http\Requests\ListFilterRequest;
use Modules\Cmms\Http\Requests\RejectReorderRequest;
use Modules\Cmms\Http\Resources\ReorderRequestResource;
use Modules\Cmms\Models\CmmsReorderRequest;
use OpenApi\Attributes as OA;

/**
 * Reorder requests of the critical spare parts: raised by the stock thresholds or by hand, approved into a draft purchase requisition or rejected.
 */
final class ReorderRequestController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/cmms/reorder-requests', operationId: 'cmmsReorderRequestsIndex', summary: 'Reorder requests of the spare parts', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Reorder requests')])]
    public function index(ListFilterRequest $request, ReorderService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsReorderRequest::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), ReorderRequestResource::class);
    }

    #[OA\Post(path: '/api/v1/cmms/reorder-requests', operationId: 'cmmsReorderRequestsStore', summary: 'Ask for the reorder of a spare part', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Reorder request')])]
    public function store(CreateReorderRequestRequest $request, ReorderService $service): JsonResponse
    {
        Gate::authorize('create', CmmsReorderRequest::class);

        return $this->createdResponse(new ReorderRequestResource($service->create($request->validated(), $this->userId())), $this->message('reorder_saved'));
    }

    #[OA\Post(path: '/api/v1/cmms/reorder-requests/evaluate', operationId: 'cmmsReorderRequestsEvaluate', summary: 'Check the stock of every spare part and raise the missing reorder requests', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Created requests')])]
    public function evaluate(ReorderService $service): JsonResponse
    {
        Gate::authorize('create', CmmsReorderRequest::class);
        $created = $service->evaluate();

        return $this->successResponse(['count' => count($created), 'created' => ReorderRequestResource::collection($created)], $this->message('reorders_evaluated'));
    }

    #[OA\Post(path: '/api/v1/cmms/reorder-requests/{id}/approve', operationId: 'cmmsReorderRequestsApprove', summary: 'Approve a reorder request and create the draft purchase requisition', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Reorder request')])]
    public function approve(ApproveReorderRequest $request, string $id, ReorderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ReorderRequestResource($service->approve($id, (string) $this->userId(), (bool) ($request->validated('convert') ?? true))), $this->message('reorder_approved'));
    }

    #[OA\Post(path: '/api/v1/cmms/reorder-requests/{id}/reject', operationId: 'cmmsReorderRequestsReject', summary: 'Reject a reorder request', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Reorder request')])]
    public function reject(RejectReorderRequest $request, string $id, ReorderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ReorderRequestResource($service->reject($id, (string) $this->userId(), $request->validated('reason'))), $this->message('reorder_rejected'));
    }
}
