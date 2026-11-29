<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\WorkOrderStatusRequest;
use Modules\SolarOm\Http\Resources\WorkOrderResource;
use Modules\SolarOm\Models\WorkOrder;
use OpenApi\Attributes as OA;

final class WorkOrderController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    #[OA\Get(path: '/api/v1/solar-om/work-orders', operationId: 'solarOmWorkOrders', summary: 'Field work orders', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 200, description: 'Work orders')])]
    public function index(Request $request): JsonResponse
    {
        $this->authorizeRead();
        $query = WorkOrder::query()->orderByDesc('created_at');

        if ($request->query('plant_id') !== null) {
            $query->where('plant_id', (string) $request->query('plant_id'));
        }

        if ($request->query('status') !== null) {
            $query->where('status', (string) $request->query('status'));
        }

        return $this->successResponse(WorkOrderResource::collection($query->limit(500)->get()));
    }

    #[OA\Post(path: '/api/v1/solar-om/work-orders/{workOrderId}/status', operationId: 'solarOmWorkOrderStatus', summary: 'Move a work order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'workOrderId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function status(WorkOrderStatusRequest $request, string $workOrderId): JsonResponse
    {
        $workOrder = WorkOrder::query()->findOrFail($workOrderId);
        $status = (string) $request->validated('status');
        $workOrder->update([
            'status' => $status,
            'assigned_to' => $request->validated('assigned_to') ?? $workOrder->assigned_to,
            'completed_at' => $status === 'done' ? now() : null,
            'updated_by' => $this->userId($request),
        ]);

        return $this->successResponse(new WorkOrderResource($workOrder->refresh()), $this->message('saved'));
    }
}
