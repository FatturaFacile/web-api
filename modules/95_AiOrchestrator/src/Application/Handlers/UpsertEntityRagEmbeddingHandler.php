<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Modules\AiOrchestrator\Application\Commands\UpsertEntityRagEmbeddingCommand;
use Modules\AiOrchestrator\Application\Validators\UpsertEntityRagEmbeddingValidator;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\Services\TextChunker;
use Modules\AiOrchestrator\Infrastructure\Services\RagVectorStore;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;

/**
 * Chunks the text of a record, embeds the chunks through the orchestrator (routing, residency, budget and PII guardrail apply), and
 * replaces the stored chunks of the record. The embeddings are computed before the transaction of the store opens.
 */
final readonly class UpsertEntityRagEmbeddingHandler
{
    public function __construct(
        private TenantRunner $runner,
        private IUnifiedAiOrchestrator $orchestrator,
        private RagVectorStore $store,
        private TextChunker $chunker,
        private UpsertEntityRagEmbeddingValidator $validator,
    ) {}

    /**
     * @return array{chunks: int, provider: string|null, model: string|null, input_tokens: int, cost: string, currency: string|null, pii_redacted_count: int}
     */
    public function handle(UpsertEntityRagEmbeddingCommand $command): array
    {
        $this->validator->validate($command);

        return $this->runner->run($command->tenantId, function () use ($command): array {
            $texts = $this->chunker->chunk($command->text);

            if (count($texts) > (int) config('ai_orchestrator.rag.max_chunks_per_entity', 200)) {
                throw AiOrchestratorException::because('rag_too_many_chunks', ['maximum' => (int) config('ai_orchestrator.rag.max_chunks_per_entity', 200)]);
            }

            if ($texts === []) {
                $this->store->replaceEntityChunks($command->tenantId, $command->sourceEntityType, $command->sourceEntityId, $command->requiredRbacPermission, [], []);

                return ['chunks' => 0, 'provider' => null, 'model' => null, 'input_tokens' => 0, 'cost' => '0.000000', 'currency' => null, 'pii_redacted_count' => 0];
            }

            $result = $this->orchestrator->generateEmbeddings($command->tenantId, $command->userId, $texts);

            if (count($result->embeddings) !== count($texts)) {
                throw AiOrchestratorException::because('provider_bad_response', [], 502);
            }

            $chunks = [];

            foreach ($texts as $index => $text) {
                $chunks[] = ['text' => $text, 'vector' => $this->store->pad($result->embeddings[$index])];
            }

            $this->store->replaceEntityChunks($command->tenantId, $command->sourceEntityType, $command->sourceEntityId, $command->requiredRbacPermission, $chunks, $command->metadata + [
                'embedding_provider' => $result->provider->value,
                'embedding_model' => $result->model,
            ]);

            return [
                'chunks' => count($chunks),
                'provider' => $result->provider->value,
                'model' => $result->model,
                'input_tokens' => $result->inputTokens,
                'cost' => $result->cost,
                'currency' => $result->currency,
                'pii_redacted_count' => $result->piiRedactedCount,
            ];
        });
    }
}
