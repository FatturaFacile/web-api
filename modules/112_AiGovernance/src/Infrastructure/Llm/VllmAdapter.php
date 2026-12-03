<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * vLLM server of the company (OpenAI compatible API).
 */
final class VllmAdapter extends OpenAiCompatibleAdapter
{
    public function provider(): LlmProvider
    {
        return LlmProvider::VLLM;
    }

    protected function defaultEndpoint(): ?string
    {
        return null;
    }

    protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array
    {
        return $this->post($endpoint.'/v1/chat/completions', $this->bearer($route), $this->chatPayload($request, $route, true));
    }
}
