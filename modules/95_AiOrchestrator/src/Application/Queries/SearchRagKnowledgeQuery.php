<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Queries;

use App\Models\User;

/**
 * Similarity search over the indexed records, limited to what the user may read.
 */
final readonly class SearchRagKnowledgeQuery
{
    /**
     * @param  list<string>|null  $entityTypes
     */
    public function __construct(
        public string $tenantId,
        public ?User $user,
        public string $queryText,
        public ?array $entityTypes = null,
        public int $limit = 8,
    ) {}
}
