<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Support\Carbon;

/**
 * A passage of the multilingual knowledge base (manuals, warranty terms, FAQs). Rows without a tenant are global read-only knowledge.
 *
 * @property string $locale
 * @property string $source_type
 * @property string|null $source_id
 * @property string $source_title
 * @property string|null $section_ref
 * @property string|null $page_ref
 * @property string $content
 * @property string $content_normalized
 * @property string $content_hash
 * @property list<float>|null $embedding
 * @property bool $is_active
 * @property Carbon|null $indexed_at
 */
final class ChatbotKnowledgeChunk extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'chatbot_knowledge_chunks';

    protected $hidden = ['embedding'];

    protected function casts(): array
    {
        return [
            'embedding' => 'array',
            'is_active' => 'boolean',
            'indexed_at' => 'datetime',
        ];
    }
}
