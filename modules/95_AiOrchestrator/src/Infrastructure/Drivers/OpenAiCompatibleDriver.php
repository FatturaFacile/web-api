<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Drivers;

use Modules\AiOrchestrator\Domain\Exceptions\ProviderFailedException;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderHealth;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderResponse;

/**
 * The chat completions / embeddings / models wire format shared by OpenAI, the GitHub Models inference endpoint and a vLLM server.
 */
abstract class OpenAiCompatibleDriver extends AbstractHttpDriver
{
    /**
     * Root of the API (the part before /chat/completions).
     */
    protected function apiRoot(ProviderEndpoint $endpoint): string
    {
        return rtrim($endpoint->baseUrl, '/');
    }

    /**
     * @return array<string, string>
     */
    protected function headers(ProviderEndpoint $endpoint): array
    {
        $key = $endpoint->apiKey();

        if ($key === null) {
            return [];
        }

        $headers = ['Authorization' => 'Bearer '.$key];

        // An Azure OpenAI resource also takes the key in its own header.
        if (str_contains(strtolower($endpoint->baseUrl), 'openai.azure.com')) {
            $headers['api-key'] = $key;
        }

        return $headers;
    }

    public function chat(ProviderEndpoint $endpoint, AiPrompt $prompt): ProviderResponse
    {
        $messages = [];

        if ($prompt->system !== null && $prompt->system !== '') {
            $messages[] = ['role' => 'system', 'content' => $prompt->system];
        }

        foreach ($prompt->history as $turn) {
            $messages[] = ['role' => $turn['role'] === 'assistant' ? 'assistant' : 'user', 'content' => $turn['content']];
        }

        $messages[] = ['role' => 'user', 'content' => $this->userContent($prompt)];

        $payload = ['model' => $endpoint->model, 'messages' => $messages, 'temperature' => $prompt->temperature];

        if ($prompt->maxOutputTokens !== null) {
            $payload['max_tokens'] = $prompt->maxOutputTokens;
        }

        $body = $this->postJson($endpoint, $this->apiRoot($endpoint).'/chat/completions', $payload, $this->headers($endpoint));
        $content = $body['choices'][0]['message']['content'] ?? null;

        if (! is_string($content)) {
            throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
        }

        return new ProviderResponse(
            $content,
            (int) ($body['usage']['prompt_tokens'] ?? $this->estimateTokens($prompt->userPrompt)),
            (int) ($body['usage']['completion_tokens'] ?? $this->estimateTokens($content)),
        );
    }

    /**
     * @return string|list<array<string, mixed>>
     */
    private function userContent(AiPrompt $prompt): string|array
    {
        if ($prompt->images === []) {
            return $prompt->userPrompt;
        }

        $parts = [['type' => 'text', 'text' => $prompt->userPrompt]];

        foreach ($prompt->images as $image) {
            $parts[] = ['type' => 'image_url', 'image_url' => ['url' => 'data:'.$image->mimeType.';base64,'.$image->base64]];
        }

        return $parts;
    }

    public function embed(ProviderEndpoint $endpoint, array $texts): ProviderResponse
    {
        $body = $this->postJson($endpoint, $this->apiRoot($endpoint).'/embeddings', ['model' => $endpoint->model, 'input' => $texts], $this->headers($endpoint));
        $vectors = [];

        foreach ($body['data'] ?? [] as $row) {
            $vector = is_array($row) ? ($row['embedding'] ?? null) : null;

            if (! is_array($vector)) {
                throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
            }

            $vectors[] = array_map('floatval', array_values($vector));
        }

        if (count($vectors) !== count($texts)) {
            throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
        }

        return new ProviderResponse('', (int) ($body['usage']['prompt_tokens'] ?? $this->estimateTokens(implode(' ', $texts))), 0, $vectors);
    }

    public function health(ProviderEndpoint $endpoint): ProviderHealth
    {
        return $this->probe($endpoint, $this->modelsUrl($endpoint), $this->headers($endpoint), static function (mixed $body): array {
            $rows = is_array($body) && isset($body['data']) && is_array($body['data']) ? $body['data'] : (is_array($body) ? $body : []);

            return array_values(array_filter(array_map(static fn (mixed $row): ?string => is_array($row) && is_string($row['id'] ?? null) ? $row['id'] : null, $rows)));
        });
    }

    protected function modelsUrl(ProviderEndpoint $endpoint): string
    {
        return $this->apiRoot($endpoint).'/models';
    }
}
