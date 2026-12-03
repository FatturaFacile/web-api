<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\AiOrchestrator\Application\Handlers\ConfigureTenantAiRoutingPolicyHandler;
use Modules\AiOrchestrator\Application\Handlers\SetTenantAiBudgetCapHandler;
use Modules\AiOrchestrator\Application\Handlers\SetTenantAiDataResidencyHandler;
use Modules\AiOrchestrator\Application\Handlers\TestAiProviderConnectivityHandler;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Http\Requests\ConfigureRoutingPolicyRequest;
use Modules\AiOrchestrator\Http\Requests\SetBudgetCapRequest;
use Modules\AiOrchestrator\Http\Requests\SetResidencyRequest;
use Modules\AiOrchestrator\Http\Requests\TestConnectivityRequest;
use Modules\AiOrchestrator\Http\Resources\RoutingPolicyResource;
use Modules\AiOrchestrator\Infrastructure\Services\RoutingPolicyRepository;
use OpenApi\Attributes as OA;

/**
 * Administration of the AI routing of a company: the policy of every capability, the connectivity test, the residency mode and the
 * monthly budget. The module access rule `ai_orchestrator` (read for GET, write otherwise) guards every route.
 */
final class RoutingPolicyController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly TenantContext $tenant) {}

    #[OA\Get(path: '/api/v1/ai-orchestrator/routing-policies', operationId: 'aiOrchestratorRoutingPoliciesIndex', summary: 'Routing policies of the company and the provider catalogue', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Policies')])]
    public function index(RoutingPolicyRepository $policies): JsonResponse
    {
        $stored = $policies->all($this->tenantId());

        return $this->successResponse(
            RoutingPolicyResource::collection($stored),
            __('ai_orchestrator.messages.listed'),
            200,
            [
                'capabilities' => TaskCapability::values(),
                'missing_capabilities' => array_values(array_diff(TaskCapability::values(), $stored->map(fn ($policy): string => $policy->task_capability->value)->all())),
                'providers' => $this->catalog(),
                'residency_modes' => DataResidencyMode::values(),
                'currencies' => BudgetCurrency::values(),
            ],
        );
    }

    #[OA\Put(path: '/api/v1/ai-orchestrator/routing-policies/{capability}', operationId: 'aiOrchestratorRoutingPoliciesUpdate', summary: 'Configure the routing of one task capability', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Policy')])]
    public function update(ConfigureRoutingPolicyRequest $request, string $capability, ConfigureTenantAiRoutingPolicyHandler $handler): JsonResponse
    {
        $policy = $handler->handle($request->toCommand($this->tenantId(), $this->userId(), TaskCapability::from($capability)));

        return $this->successResponse(new RoutingPolicyResource($policy), __('ai_orchestrator.messages.policy_saved'));
    }

    #[OA\Post(path: '/api/v1/ai-orchestrator/routing-policies/test-connectivity', operationId: 'aiOrchestratorTestConnectivity', summary: 'Handshake with the provider of a capability', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Handshake result')])]
    public function testConnectivity(TestConnectivityRequest $request, TestAiProviderConnectivityHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle($request->toQuery($this->tenantId())), __('ai_orchestrator.messages.connectivity_tested'));
    }

    #[OA\Put(path: '/api/v1/ai-orchestrator/residency', operationId: 'aiOrchestratorResidency', summary: 'Set the data residency mode of the company', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Policies')])]
    public function residency(SetResidencyRequest $request, SetTenantAiDataResidencyHandler $handler): JsonResponse
    {
        $policies = $handler->handle($request->toCommand($this->tenantId(), $this->userId()));

        return $this->successResponse(RoutingPolicyResource::collection($policies), __('ai_orchestrator.messages.residency_saved'));
    }

    #[OA\Put(path: '/api/v1/ai-orchestrator/budget-cap', operationId: 'aiOrchestratorBudgetCap', summary: 'Set the monthly AI budget cap of the company', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Policies')])]
    public function budgetCap(SetBudgetCapRequest $request, SetTenantAiBudgetCapHandler $handler): JsonResponse
    {
        $policies = $handler->handle($request->toCommand($this->tenantId(), $this->userId()));

        return $this->successResponse(RoutingPolicyResource::collection($policies), __('ai_orchestrator.messages.budget_saved'));
    }

    /**
     * Provider catalogue for the console: what each provider needs and the model identifiers to suggest (the technical names of the
     * vendors, not texts to translate).
     *
     * @return list<array<string, mixed>>
     */
    private function catalog(): array
    {
        return array_map(static fn (AiProvider $provider): array => [
            'provider' => $provider->value,
            'is_local' => $provider->isLocal(),
            'requires_api_key' => $provider->requiresApiKey(),
            'supports_embeddings' => $provider->supportsEmbeddings(),
            'default_base_url' => $provider->defaultBaseUrl(),
            'model_presets' => array_values((array) config('ai_orchestrator.model_presets.'.$provider->value, [])),
        ], AiProvider::cases());
    }

    private function tenantId(): string
    {
        return (string) $this->tenant->getTenantId();
    }

    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }
}
