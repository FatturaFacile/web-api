<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Vertex AI Gemini in an EU region. The endpoint is the models base of the project, for example
 * https://europe-west6-aiplatform.googleapis.com/v1/projects/PROJECT/locations/europe-west6/publishers/google/models, and the key an access token.
 */
final class VertexAiEuAdapter extends AbstractHttpLlmAdapter
{
    public function provider(): LlmProvider
    {
        return LlmProvider::VERTEX_AI_EU;
    }

    protected function defaultEndpoint(): ?string
    {
        return null;
    }

    protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array
    {
        $payload = [
            'contents' => [['role' => 'user', 'parts' => [['text' => $request->prompt]]]],
            'generationConfig' => ['temperature' => min($request->temperature, $route->temperatureCap), 'maxOutputTokens' => min($request->maxTokens, $route->maxTokens)],
        ];

        if ($request->systemPrompt !== null && $request->systemPrompt !== '') {
            $payload['systemInstruction'] = ['parts' => [['text' => $request->systemPrompt]]];
        }

        return $this->post($endpoint.'/'.rawurlencode($route->model).':generateContent', $route->apiKey !== null ? ['Authorization' => 'Bearer '.$route->apiKey] : [], $payload);
    }

    protected function parse(array $json, ResolvedRoute $route, int $latencyMs): LlmCompletion
    {
        $content = '';

        foreach ((array) ($json['candidates'][0]['content']['parts'] ?? []) as $part) {
            $content .= is_array($part) ? (string) ($part['text'] ?? '') : '';
        }

        return new LlmCompletion($content, (int) ($json['usageMetadata']['promptTokenCount'] ?? 0), (int) ($json['usageMetadata']['candidatesTokenCount'] ?? $this->estimateTokens($content)), $latencyMs, $route->model);
    }
}
