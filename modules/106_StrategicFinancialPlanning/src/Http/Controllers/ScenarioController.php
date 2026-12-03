<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StrategicFinancialPlanning\Application\Services\PlanService;
use Modules\StrategicFinancialPlanning\Application\Services\ScenarioService;
use Modules\StrategicFinancialPlanning\Http\Controllers\Concerns\InteractsWithPlanning;
use Modules\StrategicFinancialPlanning\Http\Requests\SaveScenarioRequest;
use Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Scenarios of a plan: list, creation (optionally cloned), driver / revenue mix updates and deletion of the custom ones.
 */
final class ScenarioController extends Controller
{
    use ApiResponse;
    use InteractsWithPlanning;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/financial-plans/{id}/scenarios', operationId: 'financialScenariosIndex', summary: 'Scenarios of a plan with their drivers', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Scenarios')])]
    public function index(string $id, PlanService $plans): JsonResponse
    {
        $plan = $plans->find($id);
        Gate::authorize('view', $plan);

        return $this->successResponse(ScenarioResource::collection($plan->scenarios), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/financial-plans/{id}/scenarios', operationId: 'financialScenariosStore', summary: 'Create a custom scenario (cloned from another one)', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 201, description: 'Scenario')])]
    public function store(string $id, SaveScenarioRequest $request, PlanService $plans, ScenarioService $service): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));
        $scenario = $service->create($id, $request->validated(), $this->userId());

        if ($request->has('drivers') || $request->has('overrides') || $request->has('revenue_mix')) {
            $scenario = $service->update($id, $scenario->id, $request->safe()->except(['name', 'copy_from']), $this->userId());
        }

        return $this->successResponse(new ScenarioResource($scenario), $this->message('scenario_saved'), Response::HTTP_CREATED);
    }

    #[OA\Put(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}', operationId: 'financialScenariosUpdate', summary: 'Change the name, revenue mix, drivers and month overrides of a scenario', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Scenario')])]
    public function update(string $id, string $scenarioId, SaveScenarioRequest $request, PlanService $plans, ScenarioService $service): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));

        return $this->successResponse(new ScenarioResource($service->update($id, $scenarioId, $request->validated(), $this->userId())), $this->message('scenario_saved'));
    }

    #[OA\Delete(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}', operationId: 'financialScenariosDestroy', summary: 'Delete a custom scenario', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, string $scenarioId, PlanService $plans, ScenarioService $service): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));
        $service->delete($id, $scenarioId);

        return $this->successResponse(null, $this->message('scenario_deleted'));
    }
}
