<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Drivers;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;

/**
 * GitHub Models inference (the models of the Copilot platform: openai/gpt-4o, meta/llama-3.3-70b-instruct, ...). The key is a
 * GitHub token with the models scope. Models are named publisher/model; the catalog lists them.
 */
final class GitHubCopilotModelsDriver extends OpenAiCompatibleDriver
{
    private const string CATALOG_URL = 'https://models.github.ai/catalog/models';

    public function provider(): AiProvider
    {
        return AiProvider::GitHubCopilotModels;
    }

    protected function modelsUrl(ProviderEndpoint $endpoint): string
    {
        return rtrim($endpoint->baseUrl, '/') === AiProvider::GitHubCopilotModels->defaultBaseUrl() ? self::CATALOG_URL : parent::modelsUrl($endpoint);
    }
}
