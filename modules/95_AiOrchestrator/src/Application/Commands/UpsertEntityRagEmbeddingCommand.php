<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Commands;

/**
 * Indexes (or re-indexes) a business record for the RAG search. An empty text removes the chunks of the record.
 */
final readonly class UpsertEntityRagEmbeddingCommand
{
    /**
     * @param  array<string, mixed>  $metadata
     */
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public string $sourceEntityType,
        public string $sourceEntityId,
        public string $text,
        public ?string $requiredRbacPermission = null,
        public array $metadata = [],
    ) {}
}
