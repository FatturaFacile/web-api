<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Dto;

use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;

/**
 * What a tool read for the authenticated account: the data handed to the model, the verified facts the output guardrail relies on, the interactive cards
 * and citations shown in the chat and the localized sentence (translation key and parameters) a deterministic driver uses to answer.
 */
final readonly class ToolResult
{
    /**
     * @param  array<string, mixed>  $data
     * @param  list<VerifiedFact>  $facts
     * @param  list<array<string, mixed>>  $cards
     * @param  list<array<string, mixed>>  $citations
     * @param  array{key: string, params: array<string, scalar|null>}  $message
     */
    public function __construct(
        public bool $found,
        public array $data,
        public array $facts,
        public array $cards,
        public array $citations,
        public array $message,
    ) {}

    /**
     * @param  array<string, scalar|null>  $params
     */
    public static function empty(string $key, array $params = []): self
    {
        return new self(false, [], [], [], [], ['key' => $key, 'params' => $params]);
    }
}
