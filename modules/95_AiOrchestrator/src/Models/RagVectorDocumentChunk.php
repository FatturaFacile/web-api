<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * A chunk of a business record (invoice, customer, product, knowledge article) with its embedding. The vector column is not an
 * attribute of the model: RagVectorStore reads and writes it (native pgvector on PostgreSQL, JSON text elsewhere).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $source_entity_type
 * @property string $source_entity_id
 * @property string|null $required_rbac_permission
 * @property int $chunk_index
 * @property string $chunk_text
 * @property array<string, mixed>|null $metadata_json
 * @property Carbon|null $created_at
 * @property Carbon|null $updated_at
 */
final class RagVectorDocumentChunk extends Model
{
    use BelongsToTenant, HasUuidV7;

    protected $table = 'rag_vector_document_chunks';

    protected $guarded = ['id', 'created_at', 'updated_at'];

    /** @var list<string> */
    protected $hidden = ['embedding_vector'];

    protected function casts(): array
    {
        return [
            'chunk_index' => 'integer',
            'metadata_json' => 'array',
        ];
    }
}
