<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\StatisticalSurveys\Application\Handlers\MappingRuleHandler;
use Modules\StatisticalSurveys\Application\Queries\CatalogQueries;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Http\Controllers\Concerns\InteractsWithSurveys;
use Modules\StatisticalSurveys\Http\Requests\SaveMappingRuleRequest;
use Modules\StatisticalSurveys\Http\Resources\MappingRuleResource;
use Modules\StatisticalSurveys\Models\MappingRule;
use OpenApi\Attributes as OA;

/**
 * Mapping rules from the chart of accounts, payroll wage types, sales and geographic zones to the survey fields.
 */
final class MappingRuleController extends Controller
{
    use ApiResponse;
    use InteractsWithSurveys;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/statistical-surveys/mapping-rules', operationId: 'statSurveyMappingRulesIndex', summary: 'Mapping rules, system defaults and company rules (filter authority, survey_code, source_domain)', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Mapping rules')])]
    public function index(CatalogQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', MappingRule::class);
        $page = $queries->rules($this->filters(), $this->perPage(50));

        return $this->paged(MappingRuleResource::collection($page->items()), $page);
    }

    #[OA\Post(path: '/api/v1/statistical-surveys/mapping-rules', operationId: 'statSurveyMappingRulesStore', summary: 'Create a company mapping rule that overrides the system default of a field', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 201, description: 'Mapping rule')])]
    public function store(SaveMappingRuleRequest $request, MappingRuleHandler $handler): JsonResponse
    {
        Gate::authorize('create', MappingRule::class);

        return $this->createdResponse(new MappingRuleResource($handler->create($request->validated(), $this->userId())), $this->message('rule_saved'));
    }

    #[OA\Put(path: '/api/v1/statistical-surveys/mapping-rules/{id}', operationId: 'statSurveyMappingRulesUpdate', summary: 'Change a company mapping rule', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Mapping rule')])]
    public function update(SaveMappingRuleRequest $request, string $id, MappingRuleHandler $handler): JsonResponse
    {
        Gate::authorize('update', $this->rule($id));

        return $this->successResponse(new MappingRuleResource($handler->update($id, $request->validated(), $this->userId())), $this->message('rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/statistical-surveys/mapping-rules/{id}', operationId: 'statSurveyMappingRulesDestroy', summary: 'Delete a company mapping rule (the system default applies again)', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, MappingRuleHandler $handler): JsonResponse
    {
        Gate::authorize('delete', $this->rule($id));
        $handler->delete($id);

        return $this->successResponse(null, $this->message('rule_deleted'));
    }

    private function rule(string $id): MappingRule
    {
        return MappingRule::query()->find($id) ?? throw StatisticalSurveysException::because('rule_not_found', [], 404);
    }
}
