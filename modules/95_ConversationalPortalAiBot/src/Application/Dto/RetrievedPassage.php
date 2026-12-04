<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Dto;

/**
 * A knowledge base passage with its relevance and the reference the answer must cite.
 */
final readonly class RetrievedPassage
{
    public function __construct(
        public string $chunkId,
        public string $sourceType,
        public string $documentTitle,
        public ?string $section,
        public ?string $page,
        public string $content,
        public float $score,
    ) {}

    /**
     * @return array{chunk_id: string, source_type: string, document_title: string, section: string|null, page: string|null, excerpt: string}
     */
    public function citation(int $excerptLength = 280): array
    {
        return [
            'chunk_id' => $this->chunkId,
            'source_type' => $this->sourceType,
            'document_title' => $this->documentTitle,
            'section' => $this->section,
            'page' => $this->page,
            'excerpt' => mb_strlen($this->content) > $excerptLength ? mb_substr($this->content, 0, $excerptLength - 1).'…' : $this->content,
        ];
    }
}
