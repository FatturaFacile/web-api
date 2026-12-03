<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Anthropic Messages API in an EU region.
 */
final class AnthropicAdapter extends AbstractHttpLlmAdapter
{
    public function provider(): LlmProvider
    {
        return LlmProvider::ANTHROPIC_EU;
    }

    protected function defaultEndpoint(): ?string
    {
        return 'https://api.anthropic.com';
    }

    protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array
    {
        $payload = [
            'model' => $route->model,
            'max_tokens' => min($request->maxTokens, $route->maxTokens),
            'temperature' => min($request->temperature, $route->temperatureCap),
            'messages' => [['role' => 'user', 'content' => $request->prompt]],
        ];

        if ($request->systemPrompt !== null && $request->systemPrompt !== '') {
            $payload['system'] = $request->systemPrompt;
        }

        return $this->post($endpoint.'/v1/messages', ['x-api-key' => (string) $route->apiKey, 'anthropic-version' => (string) config('ai_governance.anthropic_version')], $payload);
    }

    protected function parse(array $json, ResolvedRoute $route, int $latencyMs): LlmCompletion
    {
        $content = '';

        foreach ((array) ($json['content'] ?? []) as $block) {
            if (is_array($block) && ($block['type'] ?? 'text') === 'text') {
                $content .= (string) ($block['text'] ?? '');
            }
        }

        return new LlmCompletion($content, (int) ($json['usage']['input_tokens'] ?? 0), (int) ($json['usage']['output_tokens'] ?? $this->estimateTokens($content)), $latencyMs, (string) ($json['model'] ?? $route->model));
    }
}
