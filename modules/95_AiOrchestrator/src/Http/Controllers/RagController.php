<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Modules\AiOrchestrator\Application\Handlers\SearchRagKnowledgeHandler;
use Modules\AiOrchestrator\Application\Handlers\UpsertEntityRagEmbeddingHandler;
use Modules\AiOrchestrator\Http\Requests\SearchRagRequest;
use Modules\AiOrchestrator\Http\Requests\UpsertRagEmbeddingRequest;
use OpenApi\Attributes as OA;

/**
 * Multi-tenant RAG: indexing of business records (company administrators and API keys with the write scope) and the permission-aware
 * similarity search (every member who holds the invoke permission).
 */
final class RagController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly TenantContext $tenant) {}

    #[OA\Post(path: '/api/v1/ai-orchestrator/rag/embeddings/upsert', operationId: 'aiOrchestratorRagUpsert', summary: 'Index (or re-index) a business record for the RAG search', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Chunks stored')])]
    public function upsert(UpsertRagEmbeddingRequest $request, UpsertEntityRagEmbeddingHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle($request->toCommand($this->tenantId(), $this->userId())), __('ai_orchestrator.messages.rag_indexed'));
    }

    #[OA\Post(path: '/api/v1/ai-orchestrator/rag/search', operationId: 'aiOrchestratorRagSearch', summary: 'Similarity search over the records the user may read', security: self::SECURITY, tags: ['AI Orchestrator'], responses: [new OA\Response(response: 200, description: 'Ranked chunks')])]
    public function search(SearchRagRequest $request, SearchRagKnowledgeHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->handle($request->toQuery($this->tenantId())), __('ai_orchestrator.messages.rag_searched'));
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
