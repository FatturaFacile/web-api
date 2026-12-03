<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Azure OpenAI deployment in Switzerland North (the model name is the deployment name).
 */
final class AzureOpenAiChAdapter extends OpenAiCompatibleAdapter
{
    public function provider(): LlmProvider
    {
        return LlmProvider::AZURE_OPENAI_CH_NORTH;
    }

    protected function defaultEndpoint(): ?string
    {
        return null;
    }

    protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array
    {
        $url = $endpoint.'/openai/deployments/'.rawurlencode($route->model).'/chat/completions?api-version='.config('ai_governance.azure_api_version');

        return $this->post($url, $route->apiKey !== null ? ['api-key' => $route->apiKey] : [], $this->chatPayload($request, $route, false));
    }
}
