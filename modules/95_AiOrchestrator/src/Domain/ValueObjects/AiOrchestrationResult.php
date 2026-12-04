<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\InvocationStatus;

/**
 * What every ERP module gets back from the orchestrator, whatever vendor answered.
 */
final readonly class AiOrchestrationResult
{
    /**
     * @param  list<list<float>>  $embeddings
     */
    public function __construct(
        public string $content,
        public AiProvider $provider,
        public string $model,
        public int $inputTokens,
        public int $outputTokens,
        public string $cost,
        public string $currency,
        public int $latencyMs,
        public int $piiRedactedCount,
        public bool $cacheHit,
        public InvocationStatus $status,
        public bool $fallbackUsed = false,
        public array $embeddings = [],
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'content' => $this->content,
            'provider' => $this->provider->value,
            'model' => $this->model,
            'input_tokens' => $this->inputTokens,
            'output_tokens' => $this->outputTokens,
            'cost' => $this->cost,
            'currency' => $this->currency,
            'latency_ms' => $this->latencyMs,
            'pii_redacted_count' => $this->piiRedactedCount,
            'cache_hit' => $this->cacheHit,
            'status' => $this->status->value,
            'fallback_used' => $this->fallbackUsed,
        ];
    }
}
