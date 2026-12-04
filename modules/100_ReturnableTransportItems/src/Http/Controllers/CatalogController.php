<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ReturnableTransportItems\Application\Queries\DashboardQuery;
use Modules\ReturnableTransportItems\Application\Services\CatalogService;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Controllers\Concerns\InteractsWithRti;
use Modules\ReturnableTransportItems\Http\Requests\ListFilterRequest;
use Modules\ReturnableTransportItems\Http\Requests\SaveContainerTypeRequest;
use Modules\ReturnableTransportItems\Http\Requests\SaveRuleRequest;
use Modules\ReturnableTransportItems\Http\Resources\ContainerTypeResource;
use Modules\ReturnableTransportItems\Http\Resources\RuleResource;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiDemurrageRule;
use OpenApi\Attributes as OA;

/**
 * Dashboard, catalog of container types and free-days / demurrage rules.
 */
final class CatalogController extends Controller
{
    use ApiResponse;
    use InteractsWithRti;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/rti/dashboard', operationId: 'rtiDashboard', summary: 'KPIs: serialized assets by state, pool balances, overdue custody, accrued demurrage, pickups', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(DashboardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', RtiContainerType::class);

        return $this->successResponse($query->run(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/rti/container-types', operationId: 'rtiContainerTypesIndex', summary: 'Container types', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Container types')])]
    public function types(ListFilterRequest $request, CatalogService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiContainerType::class);

        return $this->paged($service->paginateTypes($request->validated(), $this->perPage()), ContainerTypeResource::class);
    }

    #[OA\Post(path: '/api/v1/rti/container-types', operationId: 'rtiContainerTypesStore', summary: 'Create a container type', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Container type')])]
    public function storeType(SaveContainerTypeRequest $request, CatalogService $service): JsonResponse
    {
        Gate::authorize('create', RtiContainerType::class);

        return $this->createdResponse(new ContainerTypeResource($service->createType($request->validated())), $this->message('type_saved'));
    }

    #[OA\Get(path: '/api/v1/rti/container-types/{id}', operationId: 'rtiContainerTypesShow', summary: 'A container type', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Container type')])]
    public function showType(string $id, CatalogService $service): JsonResponse
    {
        $type = $service->findType($id);
        Gate::authorize('view', $type);

        return $this->successResponse(new ContainerTypeResource($type), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/rti/container-types/{id}', operationId: 'rtiContainerTypesUpdate', summary: 'Change a container type', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Container type')])]
    public function updateType(SaveContainerTypeRequest $request, string $id, CatalogService $service): JsonResponse
    {
        Gate::authorize('update', $service->findType($id));

        return $this->successResponse(new ContainerTypeResource($service->updateType($id, $request->validated())), $this->message('type_saved'));
    }

    #[OA\Delete(path: '/api/v1/rti/container-types/{id}', operationId: 'rtiContainerTypesDestroy', summary: 'Delete a container type that was never used', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyType(string $id, CatalogService $service): JsonResponse
    {
        Gate::authorize('delete', $service->findType($id));
        $service->deleteType($id);

        return $this->successResponse(null, $this->message('type_deleted'));
    }

    #[OA\Get(path: '/api/v1/rti/rules', operationId: 'rtiRulesIndex', summary: 'Free-days and demurrage rules', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function rules(ListFilterRequest $request, CatalogService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiDemurrageRule::class);

        return $this->paged($service->paginateRules($request->validated(), $this->perPage()), RuleResource::class);
    }

    #[OA\Get(path: '/api/v1/rti/rules/resolve', operationId: 'rtiRulesResolve', summary: 'The terms that apply to a counterparty and a container type (which rule wins)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Resolved terms')])]
    public function resolve(ListFilterRequest $request, CatalogService $service): JsonResponse
    {
        Gate::authorize('viewAny', RtiDemurrageRule::class);
        $data = $request->validated();
        $resolved = $service->resolveTerms((string) ($data['rti_container_type_id'] ?? ''), CounterpartyType::from((string) ($data['counterparty_type'] ?? 'customer')), $data['counterparty_id'] ?? null, $data['on'] ?? null);

        return $this->successResponse([
            'container_type_id' => (string) $resolved['type']->getKey(),
            'free_days' => $resolved['terms']->freeDays,
            'grace_period_days' => $resolved['terms']->graceDays,
            'exempt_days' => $resolved['terms']->exemptDays(),
            'daily_demurrage_rate' => $resolved['terms']->dailyRate,
            'buyout_threshold_days' => $resolved['terms']->buyoutThresholdDays,
            'replacement_unit_price' => $resolved['terms']->replacementPrice,
            'currency' => $resolved['terms']->currency,
            'source' => $resolved['terms']->source,
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/rti/rules', operationId: 'rtiRulesStore', summary: 'Create a rule', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function storeRule(SaveRuleRequest $request, CatalogService $service): JsonResponse
    {
        Gate::authorize('create', RtiDemurrageRule::class);

        return $this->createdResponse(new RuleResource($service->createRule($request->validated())), $this->message('rule_saved'));
    }

    #[OA\Get(path: '/api/v1/rti/rules/{id}', operationId: 'rtiRulesShow', summary: 'A rule', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function showRule(string $id, CatalogService $service): JsonResponse
    {
        $rule = $service->findRule($id);
        Gate::authorize('view', $rule);

        return $this->successResponse(new RuleResource($rule), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/rti/rules/{id}', operationId: 'rtiRulesUpdate', summary: 'Change a rule', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function updateRule(SaveRuleRequest $request, string $id, CatalogService $service): JsonResponse
    {
        Gate::authorize('update', $service->findRule($id));

        return $this->successResponse(new RuleResource($service->updateRule($id, $request->validated())), $this->message('rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/rti/rules/{id}', operationId: 'rtiRulesDestroy', summary: 'Delete a rule (movements already posted keep the terms they were posted with)', security: self::SECURITY, tags: ['Returnable transport items'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyRule(string $id, CatalogService $service): JsonResponse
    {
        Gate::authorize('delete', $service->findRule($id));
        $service->deleteRule($id);

        return $this->successResponse(null, $this->message('rule_deleted'));
    }
}
