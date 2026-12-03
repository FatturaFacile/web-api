<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialEam\Application\Commands\EvaluateCountersAndTriggerPreventiveMaintenanceCommand;
use Modules\IndustrialEam\Application\Commands\EvaluateCountersAndTriggerPreventiveMaintenanceHandler;
use Modules\IndustrialEam\Application\Services\PlanService;
use Modules\IndustrialEam\Http\Controllers\Concerns\InteractsWithEam;
use Modules\IndustrialEam\Http\Requests\ListFilterRequest;
use Modules\IndustrialEam\Http\Requests\SavePlanRequest;
use Modules\IndustrialEam\Http\Resources\PlanResource;
use Modules\IndustrialEam\Http\Resources\WorkOrderResource;
use Modules\IndustrialEam\Models\EamPreventivePlan;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Preventive maintenance plans (calendar days, running hours, production strokes, IoT threshold) and their manual evaluation.
 */
final class PlanController extends Controller
{
    use ApiResponse;
    use InteractsWithEam;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eam/preventive-plans', operationId: 'eamPlansIndex', summary: 'Preventive plans (filters: asset, trigger, active, overdue)', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Plans')])]
    public function index(ListFilterRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamPreventivePlan::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), PlanResource::class);
    }

    #[OA\Post(path: '/api/v1/eam/preventive-plans', operationId: 'eamPlansStore', summary: 'Create a preventive plan', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 201, description: 'Plan')])]
    public function store(SavePlanRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('create', EamPreventivePlan::class);

        return $this->successResponse(new PlanResource($service->create($request->validated(), $this->userId())), $this->message('plan_saved'), Response::HTTP_CREATED);
    }

    #[OA\Post(path: '/api/v1/eam/preventive-plans/evaluate', operationId: 'eamPlansEvaluate', summary: 'Evaluate the plans now against date, hours, strokes and IoT metrics and open the work orders that are due', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Evaluation')])]
    public function evaluate(EvaluateCountersAndTriggerPreventiveMaintenanceHandler $handler): JsonResponse
    {
        Gate::authorize('create', EamPreventivePlan::class);

        $result = $handler->handle(new EvaluateCountersAndTriggerPreventiveMaintenanceCommand);

        return $this->successResponse([
            'evaluated' => $result['evaluated'],
            'generated' => WorkOrderResource::collection($result['generated']),
            'skipped' => $result['skipped'],
        ], $this->message('plans_evaluated'));
    }

    #[OA\Get(path: '/api/v1/eam/preventive-plans/{id}', operationId: 'eamPlansShow', summary: 'One preventive plan', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function show(string $id, PlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', EamPreventivePlan::class);

        return $this->successResponse(new PlanResource($service->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/eam/preventive-plans/{id}', operationId: 'eamPlansUpdate', summary: 'Change a preventive plan', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function update(string $id, SavePlanRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PlanResource($service->update($id, $request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Delete(path: '/api/v1/eam/preventive-plans/{id}', operationId: 'eamPlansDestroy', summary: 'Delete a preventive plan without open work orders', security: self::SECURITY, tags: ['Industrial EAM'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PlanService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('plan_deleted'));
    }
}
