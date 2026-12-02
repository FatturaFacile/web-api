<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Infrastructure\Knowledge;

use Enterprise\AiGateway\Contracts\EnterpriseAiGatewayInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Application\Dto\RetrievedPassage;
use Throwable;

/**
 * Chooses the retrieval by database driver. On PostgreSQL with the pgvector column and an embedding of the question the nearest chunks by cosine distance
 * are returned; on SQLite, without the extension, without an embedding or when the vector search fails or finds nothing, the portable lexical ranking
 * answers. The vector extension is therefore optional everywhere.
 */
final class DriverAwareKnowledgeRetriever implements KnowledgeRetriever
{
    public function __construct(
        private readonly LexicalKnowledgeRetriever $lexical,
        private readonly EnterpriseAiGatewayInterface $gateway,
    ) {}

    public function search(string $tenantId, string $locale, string $query, int $limit): array
    {
        if ($this->vectorAvailable()) {
            try {
                $passages = $this->vectorSearch($tenantId, $locale, $query, $limit);

                if ($passages !== []) {
                    return $passages;
                }
            } catch (Throwable $exception) {
                report($exception);
            }
        }

        return $this->lexical->search($tenantId, $locale, $query, $limit);
    }

    public function vectorAvailable(): bool
    {
        return DB::getDriverName() === 'pgsql' && Schema::hasColumn('chatbot_knowledge_chunks', 'embedding_vector');
    }

    /**
     * @return list<RetrievedPassage>
     */
    private function vectorSearch(string $tenantId, string $locale, string $query, int $limit): array
    {
        $embedding = $this->gateway->generateEmbeddings($query);

        if ($embedding === []) {
            return [];
        }

        $vector = '['.implode(',', array_map(static fn (mixed $value): string => (string) (float) $value, $embedding)).']';

        $rows = DB::select(
            'SELECT id, source_type, source_title, section_ref, page_ref, content, 1 - (embedding_vector <=> CAST(? AS vector)) AS score
             FROM chatbot_knowledge_chunks
             WHERE embedding_vector IS NOT NULL AND is_active = ? AND deleted_at IS NULL AND locale = ? AND (tenant_id = ? OR tenant_id IS NULL)
             ORDER BY embedding_vector <=> CAST(? AS vector)
             LIMIT '.max(1, $limit),
            [$vector, true, $locale, $tenantId, $vector],
        );

        return array_map(
            static fn (object $row): RetrievedPassage => new RetrievedPassage((string) $row->id, (string) $row->source_type, (string) $row->source_title, $row->section_ref, $row->page_ref, (string) $row->content, round((float) $row->score, 4)),
            $rows,
        );
    }
}
