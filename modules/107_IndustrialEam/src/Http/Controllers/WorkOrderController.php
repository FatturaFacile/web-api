<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialEam\Application\Commands\ReportMachineBreakdownAndDispatchTechCommand;
use Modules\IndustrialEam\Application\Commands\ReportMachineBreakdownAndDispatchTechHandler;
use Modules\IndustrialEam\Application\Services\WorkOrderService;
use Modules\IndustrialEam\Http\Controllers\Concerns\InteractsWithEam;
use Modules\IndustrialEam\Http\Requests\AssignWorkOrderRequest;
use Modules\IndustrialEam\Http\Requests\CancelWorkOrderRequest;
use Modules\IndustrialEam\Http\Requests\CompleteWorkOrderRequest;
use Modules\IndustrialEam\Http\Requests\ConsumePartsRequest;
use Modules\IndustrialEam\Http\Requests\ListFilterRequest;
use Modules\IndustrialEam\Http\Requests\ReportBreakdownRequest;
use Modules\IndustrialEam\Http\Requests\SaveWorkOrderRequest;
use Modules\IndustrialEam\Http\Requests\SignLotoRequest;
use Modules\IndustrialEam\Http\Resources\WorkOrderResource;
use Modules\IndustrialEam\Models\EamWorkOrder;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Maintenance work orders: the shop-floor breakdown trigger, the LOTO permit, the spare parts, the completion and the closure.
 */
final class WorkOrderController extends Controller
{
    use ApiResponse;
    use InteractsWithEam;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eam/work-orders', operationId: 'eamWorkOrdersIndex', summary: 'Work orders (filters: status, type, priority, asset, technician, period)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work orders')])]
    public function index(ListFilterRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamWorkOrder::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), WorkOrderResource::class);
    }

    #[OA\Post(path: '/api/v1/eam/work-orders', operationId: 'eamWorkOrdersStore', summary: 'Open a work order by hand', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function store(SaveWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->create($request->validated(), $this->userId())), $this->message('work_order_created'), Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/breakdown', operationId: 'eamWorkOrdersBreakdown', summary: 'Shop floor breakdown trigger (QR scan or terminal): stops the asset, blocks the work center, opens the urgent work order and dispatches the technicians', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function breakdown(ReportBreakdownRequest $request, ReportMachineBreakdownAndDispatchTechHandler $handler): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        $data = $request->validated();
        $workOrder = $handler->handle(new ReportMachineBreakdownAndDispatchTechCommand(
            assetId: $data['asset_id'] ?? null,
            assetTag: $data['asset_tag_qr'] ?? null,
            failureDescription: $data['failure_description'],
            failureCode: $data['failure_code_iso14224'] ?? null,
            priority: $data['priority'] ?? null,
            technicianId: $data['assigned_technician_id'] ?? null,
            vendorId: $data['external_vendor_id'] ?? null,
            reporterId: $this->userId(),
            via: isset($data['asset_tag_qr']) ? 'qr' : 'terminal',
        ));

        return $this->successResponse(new WorkOrderResource($workOrder), $this->message('breakdown_reported'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/eam/work-orders/{id}', operationId: 'eamWorkOrdersShow', summary: 'One work order', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function show(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/eam/work-orders/{id}', operationId: 'eamWorkOrdersUpdate', summary: 'Change the editable fields of an open work order', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function update(string $id, SaveWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new WorkOrderResource($service->update($id, $request->validated(), $this->userId())), $this->message('work_order_saved'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/assign', operationId: 'eamWorkOrdersAssign', summary: 'Assign the work order to a technician or an external vendor', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function assign(string $id, AssignWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->assign($id, $request->validated(), $this->userId())), $this->message('work_order_assigned'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/sign-loto', operationId: 'eamWorkOrdersSignLoto', summary: 'Sign the lockout / tagout safety permit (all the steps must be checked)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function signLoto(string $id, SignLotoRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->signLoto($id, $request->validated(), $this->userId())), $this->message('loto_signed'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/start', operationId: 'eamWorkOrdersStart', summary: 'Start the work (needs the signed LOTO permit when the order requires it)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function start(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->start($id, $this->userId())), $this->message('work_order_started'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/pending-parts', operationId: 'eamWorkOrdersPendingParts', summary: 'Put the work order on hold waiting for spare parts', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function pendingParts(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->pendingParts($id, $this->userId())), $this->message('work_order_pending_parts'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/consume-parts', operationId: 'eamWorkOrdersConsumeParts', summary: 'Record the MRO spare parts consumed by the work order', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function consumeParts(string $id, ConsumePartsRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->consumeParts($id, $request->validated('parts'), $this->userId())), $this->message('parts_recorded'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/complete', operationId: 'eamWorkOrdersComplete', summary: 'Complete the work order: downtime, costs, signatures, stock deduction, KPIs and the safety register entry', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function complete(string $id, CompleteWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->complete($id, $request->validated(), $this->userId(), $this->userName())), $this->message('work_order_completed'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/verify-close', operationId: 'eamWorkOrdersVerifyClose', summary: 'Verify and close a completed work order', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function verifyClose(string $id, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->verifyClose($id, $this->userId())), $this->message('work_order_closed'));
    }

    #[OA\Post(path: '/api/v1/eam/work-orders/{id}/cancel', operationId: 'eamWorkOrdersCancel', summary: 'Cancel a work order that is not finished', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Work order')])]
    public function cancel(string $id, CancelWorkOrderRequest $request, WorkOrderService $service): JsonResponse
    {
        Gate::authorize('create', EamWorkOrder::class);

        return $this->successResponse(new WorkOrderResource($service->cancel($id, $request->validated('reason'), $this->userId())), $this->message('work_order_cancelled'));
    }
}
