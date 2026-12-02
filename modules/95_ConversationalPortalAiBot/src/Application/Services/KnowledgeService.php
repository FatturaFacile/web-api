<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Enterprise\AiGateway\Contracts\EnterpriseAiGatewayInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;
use Modules\ConversationalPortalAiBot\Domain\Enums\KnowledgeSourceType;
use Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\DriverAwareKnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\LexicalKnowledgeRetriever;
use Modules\ConversationalPortalAiBot\Models\ChatbotKnowledgeChunk;
use Throwable;

/**
 * The multilingual knowledge base of the company (manuals, warranty terms, FAQs): documents are split into chunks per language, normalized for the lexical
 * search and, when the AI gateway can embed them, given a vector for the similarity search (the pgvector column on PostgreSQL, a JSON column elsewhere).
 */
final class KnowledgeService
{
    public function __construct(
        private readonly EnterpriseAiGatewayInterface $gateway,
        private readonly DriverAwareKnowledgeRetriever $retriever,
    ) {}

    /**
     * Documents of the company, one row per source and language.
     *
     * @return list<array{source_type: string, source_id: string|null, locale: string, title: string, chunks: int, indexed_at: string|null, is_global: bool}>
     */
    public function documents(?string $locale = null, ?string $sourceType = null): array
    {
        $rows = ChatbotKnowledgeChunk::query()
            ->when($locale !== null, fn ($query) => $query->where('locale', $locale))
            ->when($sourceType !== null, fn ($query) => $query->where('source_type', $sourceType))
            ->orderBy('source_title')
            ->get(['id', 'tenant_id', 'locale', 'source_type', 'source_id', 'source_title', 'indexed_at']);

        $documents = [];

        foreach ($rows as $row) {
            $key = $row->source_type.'|'.$row->source_id.'|'.$row->locale.'|'.$row->source_title;
            $documents[$key] ??= [
                'source_type' => (string) $row->source_type,
                'source_id' => $row->source_id,
                'locale' => (string) $row->locale,
                'title' => (string) $row->source_title,
                'chunks' => 0,
                'indexed_at' => null,
                'is_global' => $row->tenant_id === null,
            ];
            $documents[$key]['chunks']++;
            $documents[$key]['indexed_at'] = $row->indexed_at === null ? $documents[$key]['indexed_at'] : $row->indexed_at->toIso8601String();
        }

        return array_values($documents);
    }

    /**
     * Stores a document, replacing the chunks of the same source and language.
     *
     * @param  array{source_type: string, source_id?: string|null, locale: string, title: string, content?: string|null, sections?: list<array{section_ref?: string|null, page_ref?: string|null, content: string}>|null}  $data
     * @return array{source_id: string, chunks: int}
     */
    public function upsertDocument(array $data): array
    {
        $sourceId = (string) ($data['source_id'] ?? Str::uuid7());
        $sections = $data['sections'] ?? [];

        if ($sections === [] && ($data['content'] ?? '') !== '') {
            $sections = [['section_ref' => null, 'page_ref' => null, 'content' => (string) $data['content']]];
        }

        $chunks = [];

        foreach ($sections as $section) {
            foreach ($this->split((string) $section['content']) as $piece) {
                $chunks[] = ['section_ref' => $section['section_ref'] ?? null, 'page_ref' => $section['page_ref'] ?? null, 'content' => $piece];
            }
        }

        DB::transaction(function () use ($data, $sourceId, $chunks): void {
            ChatbotKnowledgeChunk::query()->where('source_type', $data['source_type'])->where('source_id', $sourceId)->where('locale', $data['locale'])->forceDelete();

            foreach ($chunks as $chunk) {
                ChatbotKnowledgeChunk::query()->create([
                    'locale' => $data['locale'],
                    'source_type' => $data['source_type'],
                    'source_id' => $sourceId,
                    'source_title' => $data['title'],
                    'section_ref' => $chunk['section_ref'],
                    'page_ref' => $chunk['page_ref'],
                    'content' => $chunk['content'],
                    'content_normalized' => LexicalKnowledgeRetriever::normalize($chunk['content']),
                    'content_hash' => hash('sha256', $chunk['content']),
                    'is_active' => true,
                ]);
            }
        });

        // The embeddings call the AI gateway: outside the transaction.
        $this->embed(ChatbotKnowledgeChunk::query()->where('source_type', $data['source_type'])->where('source_id', $sourceId)->where('locale', $data['locale'])->get());

        return ['source_id' => $sourceId, 'chunks' => count($chunks)];
    }

    public function deleteDocument(string $sourceType, string $sourceId, ?string $locale = null): int
    {
        return (int) ChatbotKnowledgeChunk::query()
            ->where('source_type', $sourceType)
            ->where('source_id', $sourceId)
            ->when($locale !== null, fn ($query) => $query->where('locale', $locale))
            ->get()
            ->each(fn (ChatbotKnowledgeChunk $chunk) => $chunk->forceDelete())
            ->count();
    }

    /**
     * Rebuilds the normalized text and the embeddings of the company's chunks (all, or those of one source).
     *
     * @return array{chunks: int, embedded: int, vector_search: bool}
     */
    public function reindex(?string $sourceId = null): array
    {
        $chunks = ChatbotKnowledgeChunk::query()->whereNotNull('tenant_id')->when($sourceId !== null, fn ($query) => $query->where('source_id', $sourceId))->get();

        foreach ($chunks as $chunk) {
            $chunk->forceFill(['content_normalized' => LexicalKnowledgeRetriever::normalize($chunk->content), 'content_hash' => hash('sha256', $chunk->content)])->save();
        }

        return ['chunks' => $chunks->count(), 'embedded' => $this->embed($chunks), 'vector_search' => $this->retriever->vectorAvailable()];
    }

    /**
     * @return array{documents: int, chunks: int, by_locale: array<string, int>, last_indexed_at: string|null, vector_search: bool}
     */
    public function status(): array
    {
        $chunks = ChatbotKnowledgeChunk::query()->get(['locale', 'source_id', 'indexed_at']);
        $last = $chunks->max('indexed_at');

        return [
            'documents' => $chunks->pluck('source_id')->unique()->count(),
            'chunks' => $chunks->count(),
            'by_locale' => $chunks->countBy('locale')->all(),
            'last_indexed_at' => $last?->toIso8601String(),
            'vector_search' => $this->retriever->vectorAvailable(),
        ];
    }

    /**
     * Embeds the chunks through the AI gateway; a chunk the gateway cannot embed stays searchable lexically. Returns how many got a vector.
     *
     * @param  iterable<ChatbotKnowledgeChunk>  $chunks
     */
    private function embed(iterable $chunks): int
    {
        $embedded = 0;
        $vectorColumn = DB::getDriverName() === 'pgsql' && Schema::hasColumn('chatbot_knowledge_chunks', 'embedding_vector');

        foreach ($chunks as $chunk) {
            $vector = [];

            try {
                $vector = $this->gateway->generateEmbeddings($chunk->content);
            } catch (Throwable $exception) {
                report($exception);
            }

            $chunk->forceFill(['embedding' => $vector === [] ? null : $vector, 'indexed_at' => now()])->save();

            if ($vector !== []) {
                $embedded++;

                if ($vectorColumn) {
                    DB::update('UPDATE chatbot_knowledge_chunks SET embedding_vector = CAST(? AS vector) WHERE id = ?', ['['.implode(',', array_map('floatval', $vector)).']', $chunk->id]);
                }
            }
        }

        return $embedded;
    }

    /**
     * Paragraph-aware split into chunks of at most `chunk_characters`.
     *
     * @return list<string>
     */
    private function split(string $content): array
    {
        $limit = (int) config('portal_chatbot.knowledge.chunk_characters', 900);
        $paragraphs = preg_split('/\n{2,}/u', trim($content)) ?: [];
        $chunks = [];
        $current = '';

        foreach ($paragraphs as $paragraph) {
            $paragraph = trim($paragraph);

            if ($paragraph === '') {
                continue;
            }

            if ($current !== '' && mb_strlen($current) + mb_strlen($paragraph) + 2 > $limit) {
                $chunks[] = $current;
                $current = '';
            }

            while (mb_strlen($paragraph) > $limit) {
                $chunks[] = mb_substr($paragraph, 0, $limit);
                $paragraph = mb_substr($paragraph, $limit);
            }

            $current = $current === '' ? $paragraph : $current."\n\n".$paragraph;
        }

        if ($current !== '') {
            $chunks[] = $current;
        }

        return $chunks;
    }

    /**
     * @return list<string>
     */
    public static function sourceTypes(): array
    {
        return array_map(static fn (KnowledgeSourceType $type): string => $type->value, KnowledgeSourceType::cases());
    }
}
