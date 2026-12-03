<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Contracts;

use Modules\ConversationalPortalAiBot\Application\Dto\RetrievedPassage;

/**
 * Retrieval over the knowledge base. The implementation is driver aware: vector similarity on PostgreSQL with pgvector, portable lexical ranking elsewhere
 * (SQLite for development and tests), so the bot never depends on the `vector` extension.
 */
interface KnowledgeRetriever
{
    /**
     * Passages of the tenant (and the global ones) in the language, best first.
     *
     * @return list<RetrievedPassage>
     */
    public function search(string $tenantId, string $locale, string $query, int $limit): array;
}
