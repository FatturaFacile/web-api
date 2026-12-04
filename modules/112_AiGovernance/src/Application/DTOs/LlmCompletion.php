<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\DTOs;

/**
 * The answer of a model with the usage reported by the provider.
 */
final readonly class LlmCompletion
{
    public function __construct(
        public string $content,
        public int $inputTokens,
        public int $outputTokens,
        public int $latencyMs,
        public ?string $model = null,
    ) {}

    public function totalTokens(): int
    {
        return $this->inputTokens + $this->outputTokens;
    }
}
