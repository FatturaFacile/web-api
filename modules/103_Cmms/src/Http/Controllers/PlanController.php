<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Services\PlanEvaluator;
use Modules\Cmms\Application\Services\PlanService;
use Modules\Cmms\Application\Services\WorkOrderService;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\ListFilterRequest;
use Modules\Cmms\Http\Requests\SavePlanRequest;
use Modules\Cmms\Http\Resources\PlanResource;
use Modules\Cmms\Http\Resources\WorkOrderResource;
use Modules\Cmms\Models\CmmsMaintenancePlan;
use OpenApi\Attributes as OA;

/**
 * Preventive maintenance plans (calendar, usage and hybrid triggers), their schedule and the generation of the preventive work orders.
 */
final class PlanController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/cmms/plans', operationId: 'cmmsPlansIndex', summary: 'Maintenance plans', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Plans')])]
    public function index(ListFilterRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsMaintenancePlan::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), PlanResource::class);
    }

    #[OA\Get(path: '/api/v1/cmms/plans/calendar', operationId: 'cmmsPlansCalendar', summary: 'Schedule of the maintenance plans between two dates', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function calendar(ListFilterRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', CmmsMaintenancePlan::class);
        $from = $request->validated('from') !== null ? CarbonImmutable::parse($request->validated('from')) : CarbonImmutable::today()->startOfMonth();
        $to = $request->validated('to') !== null ? CarbonImmutable::parse($request->validated('to')) : $from->endOfMonth();

        return $this->successResponse($service->calendar($from, $to), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/cmms/plans/evaluate', operationId: 'cmmsPlansEvaluate', summary: 'Evaluate the plans now and generate the preventive work orders that are due', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Generated work orders')])]
    public function evaluate(PlanEvaluator $evaluator): JsonResponse
    {
        Gate::authorize('create', CmmsMaintenancePlan::class);
        $generated = $evaluator->evaluateAll();

        return $this->successResponse(['count' => count($generated), 'generated' => WorkOrderResource::collection($generated)], $this->message('plans_evaluated'));
    }

    #[OA\Post(path: '/api/v1/cmms/plans', operationId: 'cmmsPlansStore', summary: 'Create a maintenance plan', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Plan')])]
    public function store(SavePlanRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('create', CmmsMaintenancePlan::class);

        return $this->createdResponse(new PlanResource($service->create($request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Get(path: '/api/v1/cmms/plans/{id}', operationId: 'cmmsPlansShow', summary: 'A maintenance plan', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function show(string $id, PlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('view', $plan);

        return $this->successResponse(new PlanResource($plan), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/cmms/plans/{id}', operationId: 'cmmsPlansUpdate', summary: 'Change a maintenance plan', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function update(SavePlanRequest $request, string $id, PlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PlanResource($service->update($id, $request->validated())), $this->message('plan_saved'));
    }

    #[OA\Delete(path: '/api/v1/cmms/plans/{id}', operationId: 'cmmsPlansDestroy', summary: 'Delete a plan without open work orders', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PlanService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('plan_deleted'));
    }

    #[OA\Post(path: '/api/v1/cmms/plans/{id}/generate', operationId: 'cmmsPlansGenerate', summary: 'Generate the preventive work order of a plan now', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Work order')])]
    public function generate(string $id, PlanService $service, PlanEvaluator $evaluator, WorkOrderService $workOrders): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->createdResponse(new WorkOrderResource($evaluator->generateNow($id, $this->userId())), $this->message('work_order_saved'));
    }
}
