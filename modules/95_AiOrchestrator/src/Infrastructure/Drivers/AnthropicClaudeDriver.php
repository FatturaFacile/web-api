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
 * Anthropic Claude (Messages API with image content blocks for vision). Claude has no embedding model: an embedding call is a final
 * error, and the routing policy refuses it on save.
 */
final class AnthropicClaudeDriver extends AbstractHttpDriver
{
    private const string API_VERSION = '2023-06-01';

    private const int DEFAULT_MAX_TOKENS = 4096;

    public function provider(): AiProvider
    {
        return AiProvider::AnthropicClaude;
    }

    public function chat(ProviderEndpoint $endpoint, AiPrompt $prompt): ProviderResponse
    {
        $messages = [];

        foreach ($prompt->history as $turn) {
            $messages[] = ['role' => $turn['role'] === 'assistant' ? 'assistant' : 'user', 'content' => $turn['content']];
        }

        $content = [];

        foreach ($prompt->images as $image) {
            $content[] = ['type' => 'image', 'source' => ['type' => 'base64', 'media_type' => $image->mimeType, 'data' => $image->base64]];
        }

        $content[] = ['type' => 'text', 'text' => $prompt->userPrompt];
        $messages[] = ['role' => 'user', 'content' => $content];

        $payload = [
            'model' => $endpoint->model,
            'max_tokens' => $prompt->maxOutputTokens ?? self::DEFAULT_MAX_TOKENS,
            'temperature' => min(1.0, max(0.0, $prompt->temperature)),
            'messages' => $messages,
        ];

        if ($prompt->system !== null && $prompt->system !== '') {
            $payload['system'] = $prompt->system;
        }

        $body = $this->postJson($endpoint, $this->joinUrl($endpoint->baseUrl, 'v1/messages'), $payload, $this->headers($endpoint));
        $text = '';

        foreach ($body['content'] ?? [] as $block) {
            if (is_array($block) && ($block['type'] ?? null) === 'text' && is_string($block['text'] ?? null)) {
                $text .= $block['text'];
            }
        }

        if (! isset($body['content'])) {
            throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
        }

        return new ProviderResponse(
            $text,
            (int) ($body['usage']['input_tokens'] ?? $this->estimateTokens($prompt->userPrompt)),
            (int) ($body['usage']['output_tokens'] ?? $this->estimateTokens($text)),
        );
    }

    public function embed(ProviderEndpoint $endpoint, array $texts): ProviderResponse
    {
        throw ProviderFailedException::forProvider('capability_not_supported', $endpoint->provider->value);
    }

    public function health(ProviderEndpoint $endpoint): ProviderHealth
    {
        return $this->probe($endpoint, $this->joinUrl($endpoint->baseUrl, 'v1/models'), $this->headers($endpoint), static function (mixed $body): array {
            $rows = is_array($body) && is_array($body['data'] ?? null) ? $body['data'] : [];

            return array_values(array_filter(array_map(static fn (mixed $row): ?string => is_array($row) && is_string($row['id'] ?? null) ? $row['id'] : null, $rows)));
        });
    }

    /**
     * @return array<string, string>
     */
    private function headers(ProviderEndpoint $endpoint): array
    {
        $headers = ['anthropic-version' => self::API_VERSION];
        $key = $endpoint->apiKey();

        if ($key !== null) {
            $headers['x-api-key'] = $key;
        }

        return $headers;
    }
}
