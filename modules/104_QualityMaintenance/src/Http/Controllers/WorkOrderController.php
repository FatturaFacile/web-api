<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\ActionRequest;
use Modules\QualityMaintenance\Http\Requests\CompleteWorkOrderRequest;
use Modules\QualityMaintenance\Http\Requests\ConsumePartRequest;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\LogDowntimeRequest;
use Modules\QualityMaintenance\Http\Requests\ReasonRequest;
use Modules\QualityMaintenance\Http\Requests\SaveWorkOrderRequest;
use Modules\QualityMaintenance\Http\Requests\StartWorkOrderRequest;
use Modules\QualityMaintenance\Http\Resources\WorkOrderResource;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Services\WorkOrderService;
use OpenApi\Attributes as OA;

/**
 * Maintenance work orders for technicians (the asset module drives the base work order).
 */
final class WorkOrderController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/work-orders', operationId: 'qmcWorkOrdersIndex', summary: 'Work orders; group_by=status returns the board (status => work orders)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated work orders or the board')])]
    public function index(FilterRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('viewAny', WorkOrderDetail::class);
        $filters = $request->validated();

        if (($filters['group_by'] ?? null) === 'status') {
            return $this->successResponse(array_map(static fn ($views) => WorkOrderResource::collection($views), $service->board($filters)), $this->message('listed'));
        }

        return $this->paged($service->paginate($filters, $this->perPage()), WorkOrderResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/work-orders/{id}', operationId: 'qmcWorkOrdersShow', summary: 'A work order with details, tasks, parts, technicians and asset', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function show(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('viewAny', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->show($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders', operationId: 'qmcWorkOrdersStore', summary: 'Open a work order (tasks copied from the checklist of the plan)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function store(SaveWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->createdResponse(new WorkOrderResource($service->create($request->validated(), $this->userId())), $this->message('work_order_created'));
    }

    #[OA\Put(path: '/api/v1/qmc/work-orders/{id}/details', operationId: 'qmcWorkOrdersUpdateDetails', summary: 'Change the failure analysis, technicians and planning of an open work order', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function updateDetails(SaveWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->updateDetails($id, $request->validated())), $this->message('work_order_saved'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/start', operationId: 'qmcWorkOrdersStart', summary: 'Start a work order', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function start(StartWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->start($id, $request->validated(), $this->userId())), $this->message('work_order_started'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/tasks/{tid}/toggle', operationId: 'qmcWorkOrdersToggleTask', summary: 'Mark a task done or not done', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function toggleTask(ActionRequest $request, string $id, string $tid, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->toggleTask($id, $tid, $request->validated()['notes'] ?? null, $this->userId())), $this->message('task_toggled'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/parts', operationId: 'qmcWorkOrdersConsumePart', summary: 'Issue a spare part from the stock to the work order', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function consumePart(ConsumePartRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->createdResponse(new WorkOrderResource($service->consumePart($id, $request->validated(), $this->userId())), $this->message('part_consumed'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/downtime', operationId: 'qmcWorkOrdersLogDowntime', summary: 'Log minutes of measured downtime', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function logDowntime(LogDowntimeRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->logDowntime($id, (int) $request->validated()['minutes'])), $this->message('downtime_logged'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/wait-parts', operationId: 'qmcWorkOrdersWaitParts', summary: 'Put an in-progress work order on hold waiting for spare parts', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function waitParts(ActionRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->waitForParts($id)), $this->message('work_order_waiting_parts'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/complete', operationId: 'qmcWorkOrdersComplete', summary: 'Complete a work order (every required task must be done)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function complete(CompleteWorkOrderRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->complete($id, $request->validated(), $this->userId())), $this->message('work_order_completed'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/verify', operationId: 'qmcWorkOrdersVerify', summary: 'Verify a completed work order', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function verify(ActionRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->verify($id, $this->userId())), $this->message('work_order_verified'));
    }

    #[OA\Post(path: '/api/v1/qmc/work-orders/{id}/cancel', operationId: 'qmcWorkOrdersCancel', summary: 'Cancel a work order that has no issued spare parts', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function cancel(ReasonRequest $request, string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', WorkOrderDetail::class);

        return $this->successResponse(new WorkOrderResource($service->cancel($id, $request->validated()['reason'] ?? null, $this->userId())), $this->message('work_order_cancelled'));
    }
}
