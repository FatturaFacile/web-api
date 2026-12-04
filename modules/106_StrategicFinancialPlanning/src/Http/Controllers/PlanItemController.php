<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StrategicFinancialPlanning\Application\Services\PlanItemService;
use Modules\StrategicFinancialPlanning\Application\Services\PlanService;
use Modules\StrategicFinancialPlanning\Http\Controllers\Concerns\InteractsWithPlanning;
use Modules\StrategicFinancialPlanning\Http\Requests\ReplaceCapexRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\ReplaceCovenantsRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\ReplaceDebtsRequest;
use Modules\StrategicFinancialPlanning\Http\Requests\ReplaceHeadcountRequest;
use Modules\StrategicFinancialPlanning\Http\Resources\PlanResource;
use OpenApi\Attributes as OA;

/**
 * Headcount plan, capex and depreciation plan, debt and leasing schedule and bank covenants: each list is replaced as a whole and the
 * updated plan is returned.
 */
final class PlanItemController extends Controller
{
    use ApiResponse;
    use InteractsWithPlanning;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Put(path: '/api/v1/financial-plans/{id}/headcount', operationId: 'financialPlansHeadcount', summary: 'Replace the headcount plan (hires and exits)', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function headcount(string $id, ReplaceHeadcountRequest $request, PlanService $plans, PlanItemService $items): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));
        $items->replaceHeadcount($id, $request->validated('lines'), $this->userId());

        return $this->successResponse(new PlanResource($plans->find($id)), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/financial-plans/{id}/capex', operationId: 'financialPlansCapex', summary: 'Replace the capex and depreciation plan', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function capex(string $id, ReplaceCapexRequest $request, PlanService $plans, PlanItemService $items): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));
        $items->replaceCapex($id, $request->validated('items'), $this->userId());

        return $this->successResponse(new PlanResource($plans->find($id)), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/financial-plans/{id}/debts', operationId: 'financialPlansDebts', summary: 'Replace the debt and leasing schedule', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function debts(string $id, ReplaceDebtsRequest $request, PlanService $plans, PlanItemService $items): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));
        $items->replaceDebts($id, $request->validated('facilities'), $this->userId());

        return $this->successResponse(new PlanResource($plans->find($id)), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/financial-plans/{id}/covenants', operationId: 'financialPlansCovenants', summary: 'Replace the bank covenant thresholds', security: self::SECURITY, tags: ['Financial planning'], responses: [new OA\Response(response: 200, description: 'Plan')])]
    public function covenants(string $id, ReplaceCovenantsRequest $request, PlanService $plans, PlanItemService $items): JsonResponse
    {
        Gate::authorize('update', $plans->find($id));
        $items->replaceCovenants($id, $request->validated('thresholds'), $this->userId());

        return $this->successResponse(new PlanResource($plans->find($id)), $this->message('plan_saved'));
    }
}
