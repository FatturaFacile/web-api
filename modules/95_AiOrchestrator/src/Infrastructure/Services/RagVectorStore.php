<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\ValueObjects\RagAccess;
use Modules\AiOrchestrator\Models\RagVectorDocumentChunk;

/**
 * Storage and similarity search of the RAG chunks.
 *
 * The tenant and the required permission are conditions of the SQL query itself, evaluated before the ranking and the LIMIT, so a
 * chunk the caller may not read is never even a candidate:
 *
 *  - PostgreSQL with the vector extension: `embedding_vector <=> query` (cosine distance, HNSW index) ordered and limited in SQL;
 *  - SQLite, or PostgreSQL without the extension: the same WHERE in SQL, the cosine similarity of the (newest, capped) candidates is
 *    computed here.
 *
 * Vectors shorter than the column (a 768 dimension local embedding) are zero padded, which keeps the cosine similarity; longer ones are
 * refused.
 */
final class RagVectorStore
{
    private ?bool $native = null;

    public function dimension(): int
    {
        return (int) config('ai_orchestrator.rag.dimension', 1536);
    }

    /**
     * @param  list<float>  $vector
     * @return list<float>
     */
    public function pad(array $vector): array
    {
        $dimension = $this->dimension();
        $length = count($vector);

        if ($length === 0) {
            throw AiOrchestratorException::because('embedding_empty');
        }

        if ($length > $dimension) {
            throw AiOrchestratorException::because('embedding_dimension_exceeded', ['dimension' => $length, 'maximum' => $dimension]);
        }

        return $length === $dimension ? $vector : array_merge($vector, array_fill(0, $dimension - $length, 0.0));
    }

    public function usesNativeVector(): bool
    {
        if ($this->native !== null) {
            return $this->native;
        }

        if (DB::getDriverName() !== 'pgsql') {
            return $this->native = false;
        }

        $column = DB::selectOne("SELECT udt_name FROM information_schema.columns WHERE table_name = 'rag_vector_document_chunks' AND column_name = 'embedding_vector'");

        return $this->native = $column !== null && $column->udt_name === 'vector';
    }

    /**
     * Replaces every chunk of a record (same company, type and id) in one transaction. The embeddings are computed before: no HTTP
     * call runs inside the transaction.
     *
     * @param  list<array{text: string, vector: list<float>}>  $chunks
     * @param  array<string, mixed>  $metadata
     */
    public function replaceEntityChunks(string $tenantId, string $type, string $entityId, ?string $permission, array $chunks, array $metadata): int
    {
        return DB::transaction(function () use ($tenantId, $type, $entityId, $permission, $chunks, $metadata): int {
            DB::table('rag_vector_document_chunks')
                ->where('tenant_id', $tenantId)
                ->where('source_entity_type', $type)
                ->where('source_entity_id', $entityId)
                ->delete();

            foreach ($chunks as $index => $chunk) {
                $row = RagVectorDocumentChunk::query()->create([
                    'tenant_id' => $tenantId,
                    'source_entity_type' => $type,
                    'source_entity_id' => $entityId,
                    'required_rbac_permission' => $permission,
                    'chunk_index' => $index,
                    'chunk_text' => $chunk['text'],
                    'metadata_json' => $metadata === [] ? null : $metadata,
                ]);

                $this->writeVector((string) $row->getKey(), $chunk['vector']);
            }

            return count($chunks);
        });
    }

    /**
     * @param  list<float>  $queryVector  already padded
     * @param  list<string>|null  $entityTypes
     * @return list<array{id: string, source_entity_type: string, source_entity_id: string, chunk_index: int, chunk_text: string, metadata: array<string, mixed>|null, required_rbac_permission: string|null, score: float}>
     */
    public function search(string $tenantId, array $queryVector, RagAccess $access, ?array $entityTypes, int $limit): array
    {
        return $this->usesNativeVector()
            ? $this->searchNative($tenantId, $queryVector, $access, $entityTypes, $limit)
            : $this->searchPortable($tenantId, $queryVector, $access, $entityTypes, $limit);
    }

    /**
     * @param  list<float>  $queryVector
     * @param  list<string>|null  $entityTypes
     * @return list<array{id: string, source_entity_type: string, source_entity_id: string, chunk_index: int, chunk_text: string, metadata: array<string, mixed>|null, required_rbac_permission: string|null, score: float}>
     */
    private function searchNative(string $tenantId, array $queryVector, RagAccess $access, ?array $entityTypes, int $limit): array
    {
        $literal = $this->literal($queryVector);
        $query = $this->filtered($tenantId, $access, $entityTypes)
            ->select(['id', 'source_entity_type', 'source_entity_id', 'chunk_index', 'chunk_text', 'metadata_json', 'required_rbac_permission'])
            ->selectRaw('(embedding_vector <=> CAST(? AS vector)) AS distance', [$literal])
            ->orderByRaw('embedding_vector <=> CAST(? AS vector)', [$literal])
            ->limit($limit);

        $hits = [];

        foreach ($query->get() as $row) {
            $hits[] = $this->hit($row, 1.0 - (float) $row->distance);
        }

        return $hits;
    }

    /**
     * @param  list<float>  $queryVector
     * @param  list<string>|null  $entityTypes
     * @return list<array{id: string, source_entity_type: string, source_entity_id: string, chunk_index: int, chunk_text: string, metadata: array<string, mixed>|null, required_rbac_permission: string|null, score: float}>
     */
    private function searchPortable(string $tenantId, array $queryVector, RagAccess $access, ?array $entityTypes, int $limit): array
    {
        $rows = $this->filtered($tenantId, $access, $entityTypes)
            ->select(['id', 'source_entity_type', 'source_entity_id', 'chunk_index', 'chunk_text', 'metadata_json', 'required_rbac_permission', 'embedding_vector'])
            ->orderByDesc('updated_at')
            ->limit((int) config('ai_orchestrator.rag.candidate_limit', 5000))
            ->get();

        $hits = [];

        foreach ($rows as $row) {
            $vector = json_decode((string) $row->embedding_vector, true);

            if (is_array($vector)) {
                $hits[] = $this->hit($row, $this->cosine($queryVector, $vector));
            }
        }

        usort($hits, static fn (array $a, array $b): int => $b['score'] <=> $a['score']);

        return array_slice($hits, 0, $limit);
    }

    /**
     * The WHERE of every search: the company, a stored embedding, the entity types asked for, and the permission filter.
     *
     * @param  list<string>|null  $entityTypes
     */
    private function filtered(string $tenantId, RagAccess $access, ?array $entityTypes): Builder
    {
        $query = DB::table('rag_vector_document_chunks')
            ->where('tenant_id', $tenantId)
            ->whereNotNull('embedding_vector');

        if ($entityTypes !== null && $entityTypes !== []) {
            $query->whereIn('source_entity_type', $entityTypes);
        }

        if (! $access->unrestricted) {
            $query->where(function (Builder $permission) use ($access): void {
                $permission->whereNull('required_rbac_permission');

                if ($access->permissions !== []) {
                    $permission->orWhereIn('required_rbac_permission', $access->permissions);
                }

                foreach ($access->permissionPrefixes as $prefix) {
                    $escaped = str_replace(['!', '%', '_'], ['!!', '!%', '!_'], $prefix);
                    $permission->orWhereRaw("required_rbac_permission LIKE ? ESCAPE '!'", [$escaped.'%']);
                }
            });
        }

        return $query;
    }

    /**
     * @param  list<float>  $vector
     */
    private function writeVector(string $id, array $vector): void
    {
        $vector = $this->pad($vector);

        if ($this->usesNativeVector()) {
            DB::update('UPDATE rag_vector_document_chunks SET embedding_vector = CAST(? AS vector) WHERE id = ?', [$this->literal($vector), $id]);

            return;
        }

        DB::table('rag_vector_document_chunks')->where('id', $id)->update(['embedding_vector' => json_encode($vector)]);
    }

    /**
     * @param  list<float>  $vector
     */
    private function literal(array $vector): string
    {
        return '['.implode(',', array_map(static fn (float $value): string => sprintf('%.8F', $value), $vector)).']';
    }

    /**
     * @param  list<float>  $a
     * @param  array<int, mixed>  $b
     */
    private function cosine(array $a, array $b): float
    {
        $dot = 0.0;
        $normA = 0.0;
        $normB = 0.0;

        foreach ($a as $index => $value) {
            $other = (float) ($b[$index] ?? 0.0);
            $dot += $value * $other;
            $normA += $value * $value;
            $normB += $other * $other;
        }

        return $normA > 0.0 && $normB > 0.0 ? $dot / (sqrt($normA) * sqrt($normB)) : 0.0;
    }

    /**
     * @return array{id: string, source_entity_type: string, source_entity_id: string, chunk_index: int, chunk_text: string, metadata: array<string, mixed>|null, required_rbac_permission: string|null, score: float}
     */
    private function hit(object $row, float $score): array
    {
        $metadata = is_string($row->metadata_json) ? json_decode($row->metadata_json, true) : null;

        return [
            'id' => (string) $row->id,
            'source_entity_type' => (string) $row->source_entity_type,
            'source_entity_id' => (string) $row->source_entity_id,
            'chunk_index' => (int) $row->chunk_index,
            'chunk_text' => (string) $row->chunk_text,
            'metadata' => is_array($metadata) ? $metadata : null,
            'required_rbac_permission' => $row->required_rbac_permission === null ? null : (string) $row->required_rbac_permission,
            'score' => round($score, 6),
        ];
    }
}
