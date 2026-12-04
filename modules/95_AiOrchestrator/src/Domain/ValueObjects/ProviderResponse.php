<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

/**
 * The answer of a provider to a chat or vision call, or the vectors of an embedding call.
 */
final readonly class ProviderResponse
{
    /**
     * @param  list<list<float>>  $embeddings
     */
    public function __construct(
        public string $content,
        public int $inputTokens,
        public int $outputTokens,
        public array $embeddings = [],
    ) {}
}
