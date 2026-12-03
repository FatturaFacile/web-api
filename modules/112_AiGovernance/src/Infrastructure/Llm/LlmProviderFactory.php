<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Closure;
use Illuminate\Contracts\Container\Container;
use Modules\AiGovernance\Application\Contracts\LlmProviderClientInterface;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Resolves the adapter of a provider. Tests and integrations replace an adapter with extend().
 */
final class LlmProviderFactory
{
    /** @var array<string, Closure(): LlmProviderClientInterface> */
    private array $overrides = [];

    public function __construct(private readonly Container $container) {}

    public function for(LlmProvider $provider): LlmProviderClientInterface
    {
        if (isset($this->overrides[$provider->value])) {
            return ($this->overrides[$provider->value])();
        }

        return $this->container->make(match ($provider) {
            LlmProvider::OLLAMA => OllamaAdapter::class,
            LlmProvider::VLLM => VllmAdapter::class,
            LlmProvider::AZURE_OPENAI_CH_NORTH => AzureOpenAiChAdapter::class,
            LlmProvider::VERTEX_AI_EU => VertexAiEuAdapter::class,
            LlmProvider::ANTHROPIC_EU => AnthropicAdapter::class,
            LlmProvider::OPENAI_ZDR => OpenAiAdapter::class,
        });
    }

    /**
     * @param  Closure(): LlmProviderClientInterface  $resolver
     */
    public function extend(LlmProvider $provider, Closure $resolver): void
    {
        $this->overrides[$provider->value] = $resolver;
    }
}
