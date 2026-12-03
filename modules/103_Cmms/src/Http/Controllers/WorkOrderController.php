<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Services\WorkOrderService;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\AddWorkOrderPartRequest;
use Modules\Cmms\Http\Requests\AssignWorkOrderRequest;
use Modules\Cmms\Http\Requests\ConsumeWorkOrderPartRequest;
use Modules\Cmms\Http\Requests\ListFilterRequest;
use Modules\Cmms\Http\Requests\ReportBreakdownRequest;
use Modules\Cmms\Http\Requests\SaveWorkOrderRequest;
use Modules\Cmms\Http\Requests\TaskResultRequest;
use Modules\Cmms\Http\Requests\TimeLogRequest;
use Modules\Cmms\Http\Requests\TransitionWorkOrderRequest;
use Modules\Cmms\Http\Resources\WorkOrderResource;
use Modules\Cmms\Models\CmmsWorkOrder;
use OpenApi\Attributes as OA;

/**
 * Work orders (preventive, predictive and corrective): lifecycle, assignment, checklist, labour time and spare part consumption.
 */
final class WorkOrderController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/cmms/work-orders', operationId: 'cmmsWorkOrdersIndex', summary: 'Work orders', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work orders')])]
    public function index(ListFilterRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsWorkOrder::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), WorkOrderResource::class);
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders', operationId: 'cmmsWorkOrdersStore', summary: 'Create a work order', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function store(SaveWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', CmmsWorkOrder::class);

        return $this->createdResponse(new WorkOrderResource($service->create($request->validated(), $this->userId())), $this->message('work_order_saved'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/breakdown', operationId: 'cmmsWorkOrdersBreakdown', summary: 'Report a breakdown (corrective work order with the failure stamp)', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function breakdown(ReportBreakdownRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', CmmsWorkOrder::class);

        return $this->createdResponse(new WorkOrderResource($service->reportBreakdown($request->validated(), $this->userId())), $this->message('breakdown_reported'));
    }

    #[OA\Get(path: '/api/v1/cmms/work-orders/{id}', operationId: 'cmmsWorkOrdersShow', summary: 'A work order with checklist, time logs and parts', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function show(string $id, WorkOrderService $service): JsonResponse
    {
        $workOrder = $service->find($id);
        Gate::authorize('view', $workOrder);

        return $this->successResponse(new WorkOrderResource($workOrder), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/cmms/work-orders/{id}', operationId: 'cmmsWorkOrdersUpdate', summary: 'Change a work order that is not completed', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function update(SaveWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new WorkOrderResource($service->update($id, $request->validated())), $this->message('work_order_saved'));
    }

    #[OA\Delete(path: '/api/v1/cmms/work-orders/{id}', operationId: 'cmmsWorkOrdersDestroy', summary: 'Delete a draft work order', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('work_order_deleted'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/transition', operationId: 'cmmsWorkOrdersTransition', summary: 'Move a work order to another status', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function transition(TransitionWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();

        return $this->successResponse(new WorkOrderResource($service->transition($id, WorkOrderStatus::from($data['to']), $data, $this->userId())), $this->message('work_order_transitioned'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/assign', operationId: 'cmmsWorkOrdersAssign', summary: 'Assign and schedule a work order', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function assign(AssignWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new WorkOrderResource($service->assign($id, $request->validated())), $this->message('work_order_assigned'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/tasks/{taskId}/result', operationId: 'cmmsWorkOrdersTaskResult', summary: 'Record the result of a checklist step', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function taskResult(TaskResultRequest $request, string $id, string $taskId, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->recordTaskResult($id, $taskId, $request->validated(), $this->userId());

        return $this->successResponse(new WorkOrderResource($service->find($id)), $this->message('task_result_saved'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/timer/start', operationId: 'cmmsWorkOrdersTimerStart', summary: 'Start the labour timer of the current user', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function timerStart(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->startTimer($id, $this->userId());

        return $this->successResponse(new WorkOrderResource($service->find($id)), $this->message('timer_started'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/timer/stop', operationId: 'cmmsWorkOrdersTimerStop', summary: 'Stop the labour timer of the current user', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function timerStop(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->stopTimer($id, $this->userId());

        return $this->successResponse(new WorkOrderResource($service->find($id)), $this->message('timer_stopped'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/time-logs', operationId: 'cmmsWorkOrdersTimeLogStore', summary: 'Book labour time by hand', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function timeLog(TimeLogRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $service->addTimeLog($id, $request->validated(), $this->userId());

        return $this->createdResponse(new WorkOrderResource($service->find($id)), $this->message('time_log_saved'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/parts', operationId: 'cmmsWorkOrdersPartsStore', summary: 'Plan a spare part on the work order', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function addPart(AddWorkOrderPartRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $data = $request->validated();
        $service->addPart($id, $data['product_id'], $data['warehouse_id'] ?? null, (float) $data['quantity']);

        return $this->createdResponse(new WorkOrderResource($service->find($id)), $this->message('part_saved'));
    }

    #[OA\Post(path: '/api/v1/cmms/work-orders/{id}/parts/{partId}/consume', operationId: 'cmmsWorkOrdersPartsConsume', summary: 'Consume a planned spare part (stock movement, cost and reorder check)', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function consumePart(ConsumeWorkOrderPartRequest $request, string $id, string $partId, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));
        $quantity = $request->validated('quantity');
        $service->consumePart($id, $partId, $quantity !== null ? (float) $quantity : null, $this->userId());

        return $this->successResponse(new WorkOrderResource($service->find($id)), $this->message('part_consumed'));
    }
}
