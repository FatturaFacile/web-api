<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Dto;

use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;

/**
 * One call to the language model: the system prompt, the transcript, the tools the actor may use, the tool results already read in this turn and whether
 * the answer must be grounded strictly in them (set when a first answer was rejected by the guardrail).
 */
final readonly class ChatCompletionRequest
{
    /**
     * @param  list<array{role: string, content: string}>  $messages
     * @param  list<array{name: string, description: string, parameters: array<string, mixed>}>  $tools
     * @param  list<array{call: ToolCall, result: ToolResult}>  $toolResults
     */
    public function __construct(
        public string $systemPrompt,
        public array $messages,
        public array $tools,
        public array $toolResults,
        public ActorSecurityContext $actor,
        public bool $strictGrounding = false,
    ) {}

    public function locale(): string
    {
        return $this->actor->locale;
    }
}
