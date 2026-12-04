<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * OpenAI with a zero data retention agreement.
 */
final class OpenAiAdapter extends OpenAiCompatibleAdapter
{
    public function provider(): LlmProvider
    {
        return LlmProvider::OPENAI_ZDR;
    }

    protected function defaultEndpoint(): ?string
    {
        return 'https://api.openai.com';
    }

    protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array
    {
        return $this->post($endpoint.'/v1/chat/completions', $this->bearer($route), $this->chatPayload($request, $route, true));
    }
}
