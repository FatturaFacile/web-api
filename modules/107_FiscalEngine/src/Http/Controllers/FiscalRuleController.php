<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\FiscalEngine\Http\Requests\LookupFiscalRulesRequest;
use Modules\FiscalEngine\Http\Requests\StoreFiscalRuleRequest;
use Modules\FiscalEngine\Http\Requests\UpdateFiscalRuleRequest;
use Modules\FiscalEngine\Http\Resources\FiscalRuleResource;
use Modules\FiscalEngine\Models\FiscalRule;
use Modules\FiscalEngine\Repositories\FiscalRuleRepository;
use Modules\FiscalEngine\Services\FiscalRuleService;
use OpenApi\Attributes as OA;

/**
 * The effective-dated fiscal rule table: read for every member, create / change / delete for the rows of the company.
 */
final class FiscalRuleController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly FiscalRuleRepository $rules, private readonly FiscalRuleService $service) {}

    #[OA\Get(path: '/api/v1/fiscal-engine/rules', operationId: 'fiscalEngineRulesIndex', summary: 'List the fiscal rules (global and company), optionally valid on a date', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function index(LookupFiscalRulesRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', FiscalRule::class);

        $page = $this->rules->paginate($request->validated(), (int) $request->validated('per_page', 50));

        return $this->successResponse(FiscalRuleResource::collection($page->items()), __('fiscal_engine.messages.listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    #[OA\Get(path: '/api/v1/fiscal-engine/rules/{id}', operationId: 'fiscalEngineRulesShow', summary: 'A fiscal rule', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function show(string $id): JsonResponse
    {
        $rule = $this->rules->findOrFail($id);
        Gate::authorize('view', $rule);

        return $this->successResponse(new FiscalRuleResource($rule), __('fiscal_engine.messages.loaded'));
    }

    #[OA\Post(path: '/api/v1/fiscal-engine/rules', operationId: 'fiscalEngineRulesStore', summary: 'Add a company fiscal rule', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 201, description: 'Rule created'), new OA\Response(response: 409, description: 'The period overlaps another rule')])]
    public function store(StoreFiscalRuleRequest $request): JsonResponse
    {
        Gate::authorize('create', FiscalRule::class);

        $rule = $this->service->create($request->validated(), $this->userId());

        return $this->createdResponse(new FiscalRuleResource($rule), __('fiscal_engine.messages.created'));
    }

    #[OA\Put(path: '/api/v1/fiscal-engine/rules/{id}', operationId: 'fiscalEngineRulesUpdate', summary: 'Change a company fiscal rule', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Rule updated'), new OA\Response(response: 403, description: 'Global rules are read-only')])]
    public function update(string $id, UpdateFiscalRuleRequest $request): JsonResponse
    {
        $rule = $this->rules->findOrFail($id);
        Gate::authorize('update', $rule);

        return $this->successResponse(new FiscalRuleResource($this->service->update($rule, $request->validated(), $this->userId())), __('fiscal_engine.messages.updated'));
    }

    #[OA\Delete(path: '/api/v1/fiscal-engine/rules/{id}', operationId: 'fiscalEngineRulesDestroy', summary: 'Delete a company fiscal rule', security: self::SECURITY, tags: ['Fiscal engine'], responses: [new OA\Response(response: 200, description: 'Rule deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $rule = $this->rules->findOrFail($id);
        Gate::authorize('delete', $rule);
        $this->service->delete($rule);

        return $this->successResponse(null, __('fiscal_engine.messages.deleted'));
    }

    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }
}
