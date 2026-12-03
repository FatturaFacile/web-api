<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Ollama server of the company (chat API without streaming).
 */
final class OllamaAdapter extends AbstractHttpLlmAdapter
{
    public function provider(): LlmProvider
    {
        return LlmProvider::OLLAMA;
    }

    protected function defaultEndpoint(): ?string
    {
        return 'http://localhost:11434';
    }

    protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array
    {
        $messages = [];

        if ($request->systemPrompt !== null && $request->systemPrompt !== '') {
            $messages[] = ['role' => 'system', 'content' => $request->systemPrompt];
        }

        $messages[] = ['role' => 'user', 'content' => $request->prompt];

        return $this->post($endpoint.'/api/chat', [], [
            'model' => $route->model,
            'messages' => $messages,
            'stream' => false,
            'options' => ['temperature' => min($request->temperature, $route->temperatureCap), 'num_predict' => min($request->maxTokens, $route->maxTokens)],
        ]);
    }

    protected function parse(array $json, ResolvedRoute $route, int $latencyMs): LlmCompletion
    {
        $content = (string) ($json['message']['content'] ?? '');

        return new LlmCompletion($content, (int) ($json['prompt_eval_count'] ?? 0), (int) ($json['eval_count'] ?? $this->estimateTokens($content)), $latencyMs, (string) ($json['model'] ?? $route->model));
    }
}
