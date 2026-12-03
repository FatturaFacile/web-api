<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Modules\AiOrchestrator\Application\Queries\SearchRagKnowledgeQuery;
use Modules\AiOrchestrator\Application\Services\RagAccessResolver;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Infrastructure\Services\RagVectorStore;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;

/**
 * Embeds the question and ranks the chunks of the company the user may read. The tenant and the permission filter are part of the SQL
 * query of the store; nothing is filtered after the ranking.
 */
final readonly class SearchRagKnowledgeHandler
{
    public function __construct(
        private TenantRunner $runner,
        private IUnifiedAiOrchestrator $orchestrator,
        private RagVectorStore $store,
        private RagAccessResolver $access,
    ) {}

    /**
     * @return list<array{id: string, source_entity_type: string, source_entity_id: string, chunk_index: int, chunk_text: string, metadata: array<string, mixed>|null, required_rbac_permission: string|null, score: float}>
     */
    public function handle(SearchRagKnowledgeQuery $query): array
    {
        if (trim($query->queryText) === '') {
            throw AiOrchestratorException::because('prompt_required');
        }

        return $this->runner->run($query->tenantId, function () use ($query): array {
            $userId = $query->user?->getKey();
            $result = $this->orchestrator->generateEmbeddings($query->tenantId, $userId === null ? null : (string) $userId, [$query->queryText]);

            if (! isset($result->embeddings[0])) {
                throw AiOrchestratorException::because('provider_bad_response', [], 502);
            }

            $limit = max(1, min($query->limit, (int) config('ai_orchestrator.rag.max_limit', 50)));

            return $this->store->search($query->tenantId, $this->store->pad($result->embeddings[0]), $this->access->forUser($query->user), $query->entityTypes, $limit);
        });
    }
}
