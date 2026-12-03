<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\UniversalBankStatementImporter\Application\Queries\ImportQueries;
use Modules\UniversalBankStatementImporter\Application\Services\RegexTesterService;
use Modules\UniversalBankStatementImporter\Application\Services\RuleLearningService;
use Modules\UniversalBankStatementImporter\Application\Services\RuleService;
use Modules\UniversalBankStatementImporter\Http\Controllers\Concerns\InteractsWithBankImport;
use Modules\UniversalBankStatementImporter\Http\Requests\LearnRuleRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\ReorderRulesRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\SaveRuleRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\TestRuleRequest;
use Modules\UniversalBankStatementImporter\Http\Resources\RuleResource;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;
use OpenApi\Attributes as OA;

/**
 * Regex rules: the ordered rule list of a profile, the live tester and the auto-learning memory.
 */
final class RuleController extends Controller
{
    use ApiResponse;
    use InteractsWithBankImport;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/treasury/bank-regex-rules', operationId: 'bankRegexRulesIndex', summary: 'Regex rules in execution order (filter by profile)', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function index(Request $request, RuleService $service): JsonResponse
    {
        Gate::authorize('viewAny', BankRegexRule::class);

        return $this->successResponse(RuleResource::collection($service->list($request->query())), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-regex-rules', operationId: 'bankRegexRulesStore', summary: 'Create a regex rule', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function store(SaveRuleRequest $request, RuleService $service): JsonResponse
    {
        Gate::authorize('create', BankRegexRule::class);

        return $this->createdResponse(new RuleResource($service->create($request->validated())), $this->message('rule_saved'));
    }

    #[OA\Put(path: '/api/v1/treasury/bank-regex-rules/{id}', operationId: 'bankRegexRulesUpdate', summary: 'Change a regex rule', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Rule')])]
    public function update(SaveRuleRequest $request, string $id, RuleService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new RuleResource($service->update($id, $request->validated())), $this->message('rule_saved'));
    }

    #[OA\Delete(path: '/api/v1/treasury/bank-regex-rules/{id}', operationId: 'bankRegexRulesDestroy', summary: 'Delete a regex rule', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, RuleService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('rule_deleted'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-regex-rules/reorder', operationId: 'bankRegexRulesReorder', summary: 'Set the execution order of the rules', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Rules')])]
    public function reorder(ReorderRulesRequest $request, RuleService $service): JsonResponse
    {
        Gate::authorize('update', BankRegexRule::class);

        return $this->successResponse(RuleResource::collection($service->reorder($request->validated('ids'))), $this->message('rules_reordered'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-regex-rules/test', operationId: 'bankRegexRulesTest', summary: 'Live regex tester: runs a draft rule on sample lines (matches, groups, extracted references, simulated action)', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Test results')])]
    public function test(TestRuleRequest $request, RegexTesterService $tester): JsonResponse
    {
        Gate::authorize('viewAny', BankRegexRule::class);

        return $this->successResponse($tester->test($request->validated('rule'), $request->validated('samples')), $this->message('rule_tested'));
    }

    #[OA\Post(path: '/api/v1/treasury/bank-regex-rules/learn', operationId: 'bankRegexRulesLearn', summary: 'Remember a choice made on an imported line as a learned rule of the profile', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 201, description: 'Rule')])]
    public function learn(LearnRuleRequest $request, RuleLearningService $learning, ImportQueries $queries): JsonResponse
    {
        Gate::authorize('create', BankRegexRule::class);

        $line = $queries->line((string) $request->validated('line_id'));
        $rule = $learning->learn($request->validated('profile_id'), $line, $request->validated());

        return $this->createdResponse(new RuleResource($rule), $this->message('rule_learned'));
    }
}
