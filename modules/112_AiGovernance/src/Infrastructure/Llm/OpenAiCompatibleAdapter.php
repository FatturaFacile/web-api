<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;

/**
 * Chat completions wire format shared by vLLM, OpenAI and Azure OpenAI.
 */
abstract class OpenAiCompatibleAdapter extends AbstractHttpLlmAdapter
{
    /**
     * @return array<string, mixed>
     */
    protected function chatPayload(LlmRequest $request, ResolvedRoute $route, bool $withModel): array
    {
        $messages = [];

        if ($request->systemPrompt !== null && $request->systemPrompt !== '') {
            $messages[] = ['role' => 'system', 'content' => $request->systemPrompt];
        }

        $messages[] = ['role' => 'user', 'content' => $request->prompt];

        $payload = [
            'messages' => $messages,
            'max_tokens' => min($request->maxTokens, $route->maxTokens),
            'temperature' => min($request->temperature, $route->temperatureCap),
        ];

        return $withModel ? ['model' => $route->model] + $payload : $payload;
    }

    /**
     * @param  array<string, mixed>  $json
     */
    protected function parse(array $json, ResolvedRoute $route, int $latencyMs): LlmCompletion
    {
        $content = (string) ($json['choices'][0]['message']['content'] ?? '');

        return new LlmCompletion(
            $content,
            (int) ($json['usage']['prompt_tokens'] ?? 0),
            (int) ($json['usage']['completion_tokens'] ?? $this->estimateTokens($content)),
            $latencyMs,
            isset($json['model']) ? (string) $json['model'] : $route->model,
        );
    }

    /**
     * @return array<string, string>
     */
    protected function bearer(ResolvedRoute $route): array
    {
        return $route->apiKey !== null && $route->apiKey !== '' ? ['Authorization' => 'Bearer '.$route->apiKey] : [];
    }
}
