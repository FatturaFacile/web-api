<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\GenerateWorkOrderRequest;
use Modules\QualityMaintenance\Http\Requests\SaveMaintenancePlanRequest;
use Modules\QualityMaintenance\Http\Resources\MaintenancePlanResource;
use Modules\QualityMaintenance\Http\Resources\WorkOrderResource;
use Modules\QualityMaintenance\Models\PlanExtension;
use Modules\QualityMaintenance\Services\MaintenancePlanService;
use Modules\QualityMaintenance\Services\WorkOrderService;
use OpenApi\Attributes as OA;

/**
 * Maintenance plans (base plan of the asset module plus the quality-maintenance extension).
 */
final class MaintenancePlanController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/plans', operationId: 'qmcPlansIndex', summary: 'Maintenance plans with recurrence and due status', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated maintenance plans')])]
    public function index(FilterRequest $request, MaintenancePlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', PlanExtension::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), MaintenancePlanResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/plans/{id}', operationId: 'qmcPlansShow', summary: 'A maintenance plan', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Maintenance plan')])]
    public function show(string $id, MaintenancePlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', PlanExtension::class);

        return $this->successResponse(new MaintenancePlanResource($service->show($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/plans', operationId: 'qmcPlansStore', summary: 'Create a maintenance plan', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Maintenance plan')])]
    public function store(SaveMaintenancePlanRequest $request, MaintenancePlanService $service): JsonResponse
    {
        Gate::authorize('create', PlanExtension::class);

        return $this->createdResponse(new MaintenancePlanResource($service->create($request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/qmc/plans/{id}', operationId: 'qmcPlansUpdate', summary: 'Change a maintenance plan', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Maintenance plan')])]
    public function update(SaveMaintenancePlanRequest $request, string $id, MaintenancePlanService $service): JsonResponse
    {
        Gate::authorize('create', PlanExtension::class);

        return $this->successResponse(new MaintenancePlanResource($service->update($id, $request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Post(path: '/api/v1/qmc/plans/{id}/generate-work-order', operationId: 'qmcPlansGenerateWorkOrder', summary: 'Open the work order of a plan now', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function generateWorkOrder(GenerateWorkOrderRequest $request, string $id, MaintenancePlanService $service, WorkOrderService $workOrders): JsonResponse
    {
        Gate::authorize('create', PlanExtension::class);
        $workOrderId = $service->generateWorkOrder($id, $request->validated(), $this->userId());

        return $this->createdResponse(new WorkOrderResource($workOrders->show($workOrderId)), $this->message('work_order_created'));
    }
}
