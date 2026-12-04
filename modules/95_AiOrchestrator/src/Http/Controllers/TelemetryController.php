<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\AiOrchestrator\Application\Handlers\GetTenantAiTokenConsumptionAndCostHandler;
use Modules\AiOrchestrator\Http\Requests\ConsumptionRequest;
use OpenApi\Attributes as OA;

/**
 * Token consumption, cost and privacy telemetry of the company for the AI control plane dashboard.
 */
final class TelemetryController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly TenantContext $tenant) {}

    #[OA\Get(path: '/api/v1/ai-orchestrator/telemetry/consumption', operationId: 'aiOrchestratorConsumption', summary: 'Tokens, cost, latency, cache and PII redactions by capability, provider, model and day', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Consumption')])]
    public function consumption(ConsumptionRequest $request, GetTenantAiTokenConsumptionAndCostHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle($request->toQuery((string) $this->tenant->getTenantId())), __('ai_orchestrator.messages.consumption'));
    }
}
