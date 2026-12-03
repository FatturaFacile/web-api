<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\StrategicFinancialPlanning\Application\Services\PlanService;
use Modules\StrategicFinancialPlanning\Http\Controllers\Concerns\InteractsWithPlanning;
use Modules\StrategicFinancialPlanning\Http\Requests\SetOpeningRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\StorePlanRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\UpdatePlanRequest;
use Modules\StrategicFinancialPlanning\Http\Resources\PlanResource;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Multi-year financial plans: list, creation (ledger import or manual opening balance), update, opening balance and deletion.
 */
final class PlanController extends Controller
{
    use ApiResponse;
    use InteractsWithPlanning;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/financial-plans', operationId: 'financialPlansIndex', summary: 'List the financial plans of the company', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plans')])]
    public function index(Request $request, PlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', FinancialPlan::class);
        $page = $service->paginate($request->query(), $this->perPage());

        return $this->successResponse(PlanResource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    #[OA\Post(path: '/api/v1/financial-plans', operationId: 'financialPlansStore', summary: 'Create a plan with its preset scenarios and default covenants', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 201, description: 'Plan')])]
    public function store(StorePlanRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('create', FinancialPlan::class);

        return $this->successResponse(new PlanResource($service->create($request->validated(), $this->userId())), $this->message('plan_created'), Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/financial-plans/{id}', operationId: 'financialPlansShow', summary: 'A plan with scenarios, headcount, capex, debts and covenants', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function show(string $id, PlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('view', $plan);

        return $this->successResponse(new PlanResource($plan), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/financial-plans/{id}', operationId: 'financialPlansUpdate', summary: 'Change the basics of a plan', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function update(string $id, UpdatePlanRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PlanResource($service->update($id, $request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/financial-plans/{id}/opening', operationId: 'financialPlansOpening', summary: 'Replace the opening balance sheet (ledger re-import or manual)', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function opening(string $id, SetOpeningRequest $request, PlanService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PlanResource($service->setOpening($id, $request->validated(), $this->userId())), $this->message('opening_saved'));
    }

    #[OA\Delete(path: '/api/v1/financial-plans/{id}', operationId: 'financialPlansDestroy', summary: 'Delete a plan with its scenarios and results', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PlanService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('plan_deleted'));
    }
}
