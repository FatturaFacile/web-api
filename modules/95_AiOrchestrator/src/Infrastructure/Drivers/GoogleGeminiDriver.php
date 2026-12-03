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
 * Google Gemini (Generative Language REST API): generateContent with inline images (multimodal vision) and batchEmbedContents. The key
 * goes in the x-goog-api-key header, never in the URL, so it cannot end up in a proxy or access log.
 */
final class GoogleGeminiDriver extends AbstractHttpDriver
{
    public function provider(): AiProvider
    {
        return AiProvider::GoogleGemini;
    }

    public function chat(ProviderEndpoint $endpoint, AiPrompt $prompt): ProviderResponse
    {
        $contents = [];

        foreach ($prompt->history as $turn) {
            $contents[] = ['role' => $turn['role'] === 'assistant' ? 'model' : 'user', 'parts' => [['text' => $turn['content']]]];
        }

        $parts = [['text' => $prompt->userPrompt]];

        foreach ($prompt->images as $image) {
            $parts[] = ['inlineData' => ['mimeType' => $image->mimeType, 'data' => $image->base64]];
        }

        $contents[] = ['role' => 'user', 'parts' => $parts];

        $generation = ['temperature' => $prompt->temperature];

        if ($prompt->maxOutputTokens !== null) {
            $generation['maxOutputTokens'] = $prompt->maxOutputTokens;
        }

        $payload = ['contents' => $contents, 'generationConfig' => $generation];

        if ($prompt->system !== null && $prompt->system !== '') {
            $payload['systemInstruction'] = ['parts' => [['text' => $prompt->system]]];
        }

        $body = $this->postJson($endpoint, $this->modelUrl($endpoint).':generateContent', $payload, $this->headers($endpoint));
        $text = '';

        foreach ($body['candidates'][0]['content']['parts'] ?? [] as $part) {
            if (is_array($part) && is_string($part['text'] ?? null)) {
                $text .= $part['text'];
            }
        }

        if ($text === '' && ! isset($body['candidates'][0])) {
            throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
        }

        return new ProviderResponse(
            $text,
            (int) ($body['usageMetadata']['promptTokenCount'] ?? $this->estimateTokens($prompt->userPrompt)),
            (int) ($body['usageMetadata']['candidatesTokenCount'] ?? $this->estimateTokens($text)),
        );
    }

    public function embed(ProviderEndpoint $endpoint, array $texts): ProviderResponse
    {
        $requests = array_map(fn (string $text): array => [
            'model' => 'models/'.$this->modelName($endpoint),
            'content' => ['parts' => [['text' => $text]]],
        ], $texts);

        $body = $this->postJson($endpoint, $this->modelUrl($endpoint).':batchEmbedContents', ['requests' => $requests], $this->headers($endpoint));
        $vectors = [];

        foreach ($body['embeddings'] ?? [] as $row) {
            $values = is_array($row) ? ($row['values'] ?? null) : null;

            if (! is_array($values)) {
                throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
            }

            $vectors[] = array_map('floatval', array_values($values));
        }

        if (count($vectors) !== count($texts)) {
            throw ProviderFailedException::forProvider('provider_bad_response', $endpoint->provider->value);
        }

        // The embedding API reports no usage: the cost uses the usual four characters per token.
        return new ProviderResponse('', $this->estimateTokens(implode(' ', $texts)), 0, $vectors);
    }

    public function health(ProviderEndpoint $endpoint): ProviderHealth
    {
        return $this->probe($endpoint, $this->modelUrl($endpoint), $this->headers($endpoint), static fn (mixed $body): array => is_array($body) && is_string($body['name'] ?? null) ? [$body['name']] : []);
    }

    /**
     * @return array<string, string>
     */
    private function headers(ProviderEndpoint $endpoint): array
    {
        $key = $endpoint->apiKey();

        return $key === null ? [] : ['x-goog-api-key' => $key];
    }

    private function modelName(ProviderEndpoint $endpoint): string
    {
        return preg_replace('#^models/#', '', $endpoint->model) ?? $endpoint->model;
    }

    private function modelUrl(ProviderEndpoint $endpoint): string
    {
        return $this->joinUrl($endpoint->baseUrl, 'v1beta/models/'.rawurlencode($this->modelName($endpoint)));
    }
}
