<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\AiOrchestrator\Application\Handlers\DispatchUnifiedLlmPromptHandler;
use Modules\AiOrchestrator\Http\Requests\DispatchPromptRequest;
use OpenApi\Attributes as OA;

/**
 * Gateway of the copilot and of the ERP modules to the model routed for a capability. Open to every member who holds the invoke
 * permission (module access `ai_orchestrator_invoke`); the budget cap of the company bounds what it can cost.
 */
final class DispatchController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly TenantContext $tenant) {}

    #[OA\Post(path: '/api/v1/ai-orchestrator/dispatch', operationId: 'aiOrchestratorDispatch', summary: 'Send a prompt (or texts to embed) to the model routed for a capability', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Answer with provider, model, tokens, cost and redaction count')])]
    public function dispatch(DispatchPromptRequest $request, DispatchUnifiedLlmPromptHandler $handler): JsonResponse
    {
        $userId = $request->user()?->getKey();
        $result = $handler->handle($request->toCommand((string) $this->tenant->getTenantId(), $userId === null ? null : (string) $userId));

        return $this->successResponse($result->toArray(), __('ai_orchestrator.messages.dispatched'));
    }
}
