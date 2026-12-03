<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Drivers;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;

/**
 * A vLLM server on the company's own hardware (OpenAI compatible /v1/chat/completions, /v1/embeddings, /v1/models). Nothing leaves the
 * network; a key is optional (vLLM --api-key).
 */
final class LocalVllmDriver extends OpenAiCompatibleDriver
{
    public function provider(): AiProvider
    {
        return AiProvider::LocalVllm;
    }

    protected function apiRoot(ProviderEndpoint $endpoint): string
    {
        $base = rtrim($endpoint->baseUrl, '/');

        return str_ends_with($base, '/v1') ? $base : $base.'/v1';
    }
}
