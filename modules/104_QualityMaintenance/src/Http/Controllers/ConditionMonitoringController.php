<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\RecordConditionReadingsRequest;
use Modules\QualityMaintenance\Http\Requests\SaveConditionRuleRequest;
use Modules\QualityMaintenance\Http\Resources\ConditionReadingResource;
use Modules\QualityMaintenance\Http\Resources\ConditionRuleResource;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Services\ConditionMonitoringService;
use OpenApi\Attributes as OA;

/**
 * Condition monitoring rules and readings.
 */
final class ConditionMonitoringController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/condition-rules', operationId: 'qmcConditionRulesIndex', summary: 'Condition monitoring rules', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated rules')])]
    public function indexRules(FilterRequest $request, ConditionMonitoringService $service): JsonResponse
    {
        Gate::authorize('viewAny', ConditionRule::class);

        return $this->paged($service->paginateRules($request->validated(), $this->perPage()), ConditionRuleResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/condition-rules/{id}', operationId: 'qmcConditionRulesShow', summary: 'A condition monitoring rule', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function showRule(string $id, ConditionMonitoringService $service): JsonResponse
    {
        $rule = $service->findRule($id);
        Gate::authorize('view', $rule);

        return $this->successResponse(new ConditionRuleResource($rule), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/condition-rules', operationId: 'qmcConditionRulesStore', summary: 'Create a condition monitoring rule', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function storeRule(SaveConditionRuleRequest $request, ConditionMonitoringService $service): JsonResponse
    {
        Gate::authorize('create', ConditionRule::class);

        return $this->createdResponse(new ConditionRuleResource($service->createRule($request->validated())), $this->message('rule_saved'));
    }

    #[OA\Put(path: '/api/v1/qmc/condition-rules/{id}', operationId: 'qmcConditionRulesUpdate', summary: 'Change a condition monitoring rule', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function updateRule(SaveConditionRuleRequest $request, string $id, ConditionMonitoringService $service): JsonResponse
    {
        $rule = $service->findRule($id);
        Gate::authorize('update', $rule);

        return $this->successResponse(new ConditionRuleResource($service->updateRule($rule, $request->validated())), $this->message('rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/qmc/condition-rules/{id}', operationId: 'qmcConditionRulesDestroy', summary: 'Delete a condition monitoring rule', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyRule(string $id, ConditionMonitoringService $service): JsonResponse
    {
        $rule = $service->findRule($id);
        Gate::authorize('delete', $rule);
        $service->deleteRule($rule);

        return $this->successResponse(null, $this->message('rule_deleted'));
    }

    #[OA\Get(path: '/api/v1/qmc/readings', operationId: 'qmcReadingsIndex', summary: 'Condition readings', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated readings')])]
    public function indexReadings(FilterRequest $request, ConditionMonitoringService $service): JsonResponse
    {
        Gate::authorize('viewAny', ConditionReading::class);

        return $this->paged($service->paginateReadings($request->validated(), $this->perPage(50)), ConditionReadingResource::class);
    }

    #[OA\Post(path: '/api/v1/qmc/readings', operationId: 'qmcReadingsStore', summary: 'Record one condition reading or a batch', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Evaluated readings')])]
    public function storeReadings(RecordConditionReadingsRequest $request, ConditionMonitoringService $service): JsonResponse
    {
        Gate::authorize('create', ConditionReading::class);

        return $this->createdResponse(ConditionReadingResource::collection($service->record($request->validated()['readings'], $this->userId())), $this->message('readings_recorded'));
    }
}
