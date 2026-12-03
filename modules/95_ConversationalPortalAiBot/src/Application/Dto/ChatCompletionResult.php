<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Dto;

/**
 * Answer of the language model: either tool calls to run first, or the final text. `understood` is false when the model found no intent it can serve, which
 * counts as a fallback turn for the handoff rules.
 */
final readonly class ChatCompletionResult
{
    /**
     * @param  list<ToolCall>  $toolCalls
     */
    public function __construct(
        public ?string $text,
        public array $toolCalls = [],
        public int $tokensIn = 0,
        public int $tokensOut = 0,
        public bool $understood = true,
        public string $driver = 'mock',
    ) {}

    public function wantsTools(): bool
    {
        return $this->toolCalls !== [];
    }
}
