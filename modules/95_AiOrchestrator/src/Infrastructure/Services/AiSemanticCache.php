<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Illuminate\Support\Facades\Cache;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;

/**
 * Cache of deterministic (low temperature) answers per company. The key is the tenant, the capability, the model and the hash of the
 * normalised outgoing prompt, i.e. the prompt after the PII guardrail: the cache holds the answer with its placeholders and never a
 * personal value, and two prompts that differ only by the identifiers they mention share an entry. Invalidation is a per tenant
 * version counter, so flushing a company never touches another one.
 */
final class AiSemanticCache
{
    public function enabled(): bool
    {
        return (bool) config('ai_orchestrator.cache.enabled', true);
    }

    public function cacheable(AiPrompt $prompt): bool
    {
        return $this->enabled() && $prompt->temperature <= (float) config('ai_orchestrator.cache.max_temperature', 0.3);
    }

    public function key(string $tenantId, TaskCapability $capability, ProviderEndpoint $endpoint, AiPrompt $outgoing): string
    {
        $normalised = mb_strtolower((string) preg_replace('/\s+/u', ' ', trim($outgoing->userPrompt)));
        $material = json_encode([
            'p' => $endpoint->provider->value,
            'm' => $endpoint->model,
            's' => $outgoing->system === null ? '' : trim($outgoing->system),
            'h' => $outgoing->history,
            'u' => $normalised,
            'i' => array_map(static fn ($image): string => md5($image->base64), $outgoing->images),
            't' => $outgoing->temperature,
            'x' => $outgoing->maxOutputTokens,
        ], JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES);

        return sprintf('ai-orch:%s:v%d:%s:%s', $tenantId, $this->version($tenantId), $capability->value, hash('sha256', (string) $material));
    }

    /**
     * @return array{content: string, input_tokens: int, output_tokens: int}|null
     */
    public function get(string $key): ?array
    {
        $hit = Cache::get($key);

        return is_array($hit) && isset($hit['content']) && is_string($hit['content']) ? [
            'content' => $hit['content'],
            'input_tokens' => (int) ($hit['input_tokens'] ?? 0),
            'output_tokens' => (int) ($hit['output_tokens'] ?? 0),
        ] : null;
    }

    public function put(string $key, string $content, int $inputTokens, int $outputTokens): void
    {
        Cache::put($key, ['content' => $content, 'input_tokens' => $inputTokens, 'output_tokens' => $outputTokens], (int) config('ai_orchestrator.cache.ttl_seconds', 3600));
    }

    /**
     * Drops every cached answer of a company (the old keys expire with their TTL).
     */
    public function flushTenant(string $tenantId): void
    {
        Cache::forever($this->versionKey($tenantId), $this->version($tenantId) + 1);
    }

    private function version(string $tenantId): int
    {
        return (int) Cache::get($this->versionKey($tenantId), 1);
    }

    private function versionKey(string $tenantId): string
    {
        return 'ai-orch:version:'.$tenantId;
    }
}
