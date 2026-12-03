<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Drivers;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderFailedException;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderHealth;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderResponse;

/**
 * An Ollama server on the company's own hardware (Llama 3, Mistral, Qwen, nomic-embed-text): /api/chat (images included for the vision
 * models), /api/embeddings and /api/tags for the handshake. Zero cloud: the only network hop is the one to the configured endpoint.
 */
final class LocalOllamaDriver extends AbstractHttpDriver
{
    public function provider(): AiProvider
    {
        return AiProvider::LocalOllama;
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

        $user = ['role' => 'user', 'content' => $prompt->userPrompt];

        if ($prompt->images !== []) {
            $user['images'] = array_map(static fn ($image): string => $image->base64, $prompt->images);
        }

        $messages[] = $user;

        $options = ['temperature' => $prompt->temperature];

        if ($prompt->maxOutputTokens !== null) {
            $options['num_predict'] = $prompt->maxOutputTokens;
        }

        $body = $this->postJson($endpoint, $this->joinUrl($endpoint->baseUrl, 'api/chat'), ['model' => $endpoint->model, 'messages' => $messages, 'stream' => false, 'options' => $options], $this->headers($endpoint));
        $content = $body['message']['content'] ?? null;

        if (! is_string($content)) {
            throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
        }

        return new ProviderResponse(
            $content,
            (int) ($body['prompt_eval_count'] ?? $this->estimateTokens($prompt->userPrompt)),
            (int) ($body['eval_count'] ?? $this->estimateTokens($content)),
        );
    }

    public function embed(ProviderEndpoint $endpoint, array $texts): ProviderResponse
    {
        $vectors = [];

        foreach ($texts as $text) {
            $body = $this->postJson($endpoint, $this->joinUrl($endpoint->baseUrl, 'api/embeddings'), ['model' => $endpoint->model, 'prompt' => $text], $this->headers($endpoint));
            $vector = $body['embedding'] ?? null;

            if (! is_array($vector) || $vector === []) {
                throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
            }

            $vectors[] = array_map('floatval', array_values($vector));
        }

        return new ProviderResponse('', $this->estimateTokens(implode(' ', $texts)), 0, $vectors);
    }

    public function health(ProviderEndpoint $endpoint): ProviderHealth
    {
        return $this->probe($endpoint, $this->joinUrl($endpoint->baseUrl, 'api/tags'), $this->headers($endpoint), static function (mixed $body): array {
            $rows = is_array($body) && is_array($body['models'] ?? null) ? $body['models'] : [];

            return array_values(array_filter(array_map(static fn (mixed $row): ?string => is_array($row) && is_string($row['name'] ?? null) ? $row['name'] : null, $rows)));
        });
    }

    /**
     * @return array<string, string>
     */
    private function headers(ProviderEndpoint $endpoint): array
    {
        $key = $endpoint->apiKey();

        // Ollama has no key of its own; a reverse proxy in front of it may ask for one.
        return $key === null ? [] : ['Authorization' => 'Bearer '.$key];
    }
}
