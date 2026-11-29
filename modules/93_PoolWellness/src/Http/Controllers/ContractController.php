<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Handlers\ContractHandler;
use Modules\PoolWellness\Application\Handlers\DosingRuleHandler;
use Modules\PoolWellness\Application\Queries\ContractQueries;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\SaveContractRequest;
use Modules\PoolWellness\Http\Requests\SaveDosingRuleRequest;
use Modules\PoolWellness\Http\Resources\ContractResource;
use Modules\PoolWellness\Http\Resources\DosingRuleResource;
use Modules\PoolWellness\Models\ChemicalDosingRule;
use Modules\PoolWellness\Models\SeasonalContract;
use OpenApi\Attributes as OA;

/**
 * Seasonal contracts and the dosing rules the chemistry calculator uses.
 */
final class ContractController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/contracts', operationId: 'poolWellnessContractsIndex', summary: 'Seasonal contracts', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Contracts')])]
    public function index(ContractQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SeasonalContract::class);
        $page = $queries->search($this->filters(), $this->perPage());

        return $this->listed(ContractResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/contracts', operationId: 'poolWellnessContractsStore', summary: 'Create a seasonal contract', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Contract')])]
    public function store(SaveContractRequest $request, ContractHandler $handler, ContractQueries $queries): JsonResponse
    {
        Gate::authorize('create', SeasonalContract::class);
        $contract = $handler->create($request->validated());

        return $this->createdResponse(new ContractResource($queries->find((string) $contract->id)), $this->message('contract_saved'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/contracts/{id}', operationId: 'poolWellnessContractsShow', summary: 'One seasonal contract', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function show(string $id, ContractQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', SeasonalContract::class);

        return $this->successResponse(new ContractResource($queries->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/verticals/pool-wellness/contracts/{id}', operationId: 'poolWellnessContractsUpdate', summary: 'Replace a seasonal contract', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Contract')])]
    public function update(string $id, SaveContractRequest $request, ContractHandler $handler, ContractQueries $queries): JsonResponse
    {
        Gate::authorize('update', $queries->find($id));
        $handler->update($id, $request->validated());

        return $this->successResponse(new ContractResource($queries->find($id)), $this->message('contract_saved'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/dosing-rules', operationId: 'poolWellnessDosingRulesIndex', summary: 'Global and company chemical dosing rules', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function rules(ContractQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ChemicalDosingRule::class);

        return $this->successResponse(DosingRuleResource::collection($queries->rules())->resolve(), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/dosing-rules', operationId: 'poolWellnessDosingRulesStore', summary: 'Add a company dosing rule linked to a warehouse product', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function storeRule(SaveDosingRuleRequest $request, DosingRuleHandler $handler): JsonResponse
    {
        Gate::authorize('create', ChemicalDosingRule::class);

        return $this->createdResponse(new DosingRuleResource($handler->create($request->validated())), $this->message('rule_saved'));
    }

    #[OA\Put(path: '/api/v1/verticals/pool-wellness/dosing-rules/{id}', operationId: 'poolWellnessDosingRulesUpdate', summary: 'Replace a company dosing rule', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function updateRule(string $id, SaveDosingRuleRequest $request, DosingRuleHandler $handler): JsonResponse
    {
        Gate::authorize('update', ChemicalDosingRule::query()->findOrFail($id));

        return $this->successResponse(new DosingRuleResource($handler->update($id, $request->validated())), $this->message('rule_saved'));
    }
}
