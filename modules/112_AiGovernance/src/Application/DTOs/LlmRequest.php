<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\DTOs;

/**
 * What an adapter sends to the model: the (pseudonymised) prompt and the limits already capped by the route.
 */
final readonly class LlmRequest
{
    public function __construct(
        public string $prompt,
        public ?string $systemPrompt = null,
        public int $maxTokens = 1024,
        public float $temperature = 0.2,
    ) {}
}
