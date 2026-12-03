<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AiGovernance\Application\Queries\FinOpsSummaryQuery;
use Modules\AiGovernance\Application\Services\BudgetService;
use Modules\AiGovernance\Http\Controllers\Concerns\InteractsWithAiGovernance;
use Modules\AiGovernance\Http\Requests\SaveBudgetRequest;
use Modules\AiGovernance\Http\Resources\BudgetResource;
use OpenApi\Attributes as OA;

/**
 * Token budgets (company, department, user, feature) and the FinOps summary.
 */
final class BudgetController extends Controller
{
    use ApiResponse;
    use InteractsWithAiGovernance;

    #[OA\Get(path: '/api/v1/ai-governance/budgets', operationId: 'aiGovernanceBudgetsIndex', summary: 'Token budgets with the consumption of the billing period (period=YYYY-MM)', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Budgets')])]
    public function index(BudgetService $service): JsonResponse
    {
        $this->can('view');

        return $this->successResponse(BudgetResource::collection($service->list($this->tenantId(), request()->query('period') ? (string) request()->query('period') : null)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ai-governance/budgets', operationId: 'aiGovernanceBudgetsStore', summary: 'Create a monthly token and cost budget', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 201, description: 'Budget')])]
    public function store(SaveBudgetRequest $request, BudgetService $service): JsonResponse
    {
        $this->can('manageBudgets');

        return $this->createdResponse(new BudgetResource($service->withUsage($service->create($this->tenantId(), $request->validated(), $this->userId()))), $this->message('budget_saved'));
    }

    #[OA\Put(path: '/api/v1/ai-governance/budgets/{id}', operationId: 'aiGovernanceBudgetsUpdate', summary: 'Change a budget', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Budget')])]
    public function update(SaveBudgetRequest $request, string $id, BudgetService $service): JsonResponse
    {
        $this->can('manageBudgets');

        return $this->successResponse(new BudgetResource($service->withUsage($service->update($this->tenantId(), $id, $request->validated()))), $this->message('budget_saved'));
    }

    #[OA\Delete(path: '/api/v1/ai-governance/budgets/{id}', operationId: 'aiGovernanceBudgetsDestroy', summary: 'Remove a budget', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, BudgetService $service): JsonResponse
    {
        $this->can('manageBudgets');
        $service->delete($this->tenantId(), $id);

        return $this->successResponse(null, $this->message('budget_deleted'));
    }

    #[OA\Get(path: '/api/v1/ai-governance/finops/summary', operationId: 'aiGovernanceFinopsSummary', summary: 'Consumption, cost, redactions, sovereign traffic and pending reviews of a billing period', security: self::SECURITY, tags: ['AI Governance'], responses: [new OA\Response(response: 200, description: 'Summary')])]
    public function summary(FinOpsSummaryQuery $query): JsonResponse
    {
        $this->can('view');

        return $this->successResponse($query->run($this->tenantId(), request()->query('period') ? (string) request()->query('period') : null), $this->message('loaded'));
    }
}
