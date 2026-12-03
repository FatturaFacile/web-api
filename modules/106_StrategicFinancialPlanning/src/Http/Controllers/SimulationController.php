<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StrategicFinancialPlanning\Application\Services\PlanService;
use Modules\StrategicFinancialPlanning\Application\Services\SimulationService;
use Modules\StrategicFinancialPlanning\Http\Controllers\Concerns\InteractsWithPlanning;
use Modules\StrategicFinancialPlanning\Http\Requests\CompareRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\MonteCarloRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\SimulateRequest;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Instant recalculation of a scenario (statements, KPIs, covenant breaches, tornado), Monte Carlo bands, saved results and the
 * side by side scenario comparison.
 */
final class SimulationController extends Controller
{
    use ApiResponse;
    use InteractsWithPlanning;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}/simulate', operationId: 'financialScenariosSimulate', summary: 'Recalculate a scenario: three statements, KPIs, covenants and tornado data', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function simulate(string $id, string $scenarioId, SimulateRequest $request, PlanService $plans, SimulationService $service, ModuleAccessGate $access, TenantContext $tenants): JsonResponse
    {
        Gate::authorize(($request->boolean('persist') ? 'update' : 'view'), $plans->find($id));

        // The route only needs read access (a recalculation saves nothing); saving the scenario and its results needs write access.
        abort_if($request->boolean('persist') && ! $access->allows($request->user(), $tenants->getTenantId(), 'strategic_financial_planning', 'write'), Response::HTTP_FORBIDDEN, __('strategic_financial_planning.errors.write_required'));

        $options = $request->validated();
        $options['persist'] = $request->boolean('persist');
        $options['with_sensitivity'] = $request->boolean('with_sensitivity', true);

        return $this->successResponse($service->simulate($id, $scenarioId, $options, $this->userId()), $this->message($options['persist'] ? 'results_saved' : 'simulated'));
    }

    #[OA\Post(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}/monte-carlo', operationId: 'financialScenariosMonteCarlo', summary: 'Monte Carlo bands (P10 / P50 / P90) of the net cash and the DSCR', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Monte Carlo')])]
    public function monteCarlo(string $id, string $scenarioId, MonteCarloRequest $request, PlanService $plans, SimulationService $service): JsonResponse
    {
        Gate::authorize('view', $plans->find($id));

        return $this->successResponse($service->monteCarlo(
            $id, $scenarioId, (array) $request->validated('drivers', []), (int) $request->validated('iterations', 250), (int) $request->validated('seed', 20260101),
        ), $this->message('simulated'));
    }

    #[OA\Get(path: '/api/v1/financial-plans/{id}/scenarios/{scenarioId}/results', operationId: 'financialScenariosResults', summary: 'The saved statements and assessments of a scenario', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Saved results')])]
    public function results(string $id, string $scenarioId, PlanService $plans, SimulationService $service): JsonResponse
    {
        Gate::authorize('view', $plans->find($id));

        return $this->successResponse($service->persisted($id, $scenarioId), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/financial-plans/{id}/compare', operationId: 'financialPlansCompare', summary: 'Side by side comparison of the scenarios of a plan', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Comparison')])]
    public function compare(string $id, CompareRequest $request, PlanService $plans, SimulationService $service): JsonResponse
    {
        Gate::authorize('view', $plans->find($id));

        return $this->successResponse($service->compare($id, $request->validated('scenario_ids')), $this->message('loaded'));
    }
}
