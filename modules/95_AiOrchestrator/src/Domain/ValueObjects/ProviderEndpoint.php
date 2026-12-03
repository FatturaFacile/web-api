<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use SensitiveParameter;

/**
 * A provider, a model and where to reach it. The key lives only in this object for the duration of a call: it is hidden from
 * dumps and stack traces, and never written to a log or a response.
 */
final readonly class ProviderEndpoint
{
    public function __construct(
        public AiProvider $provider,
        public string $model,
        public string $baseUrl,
        #[SensitiveParameter] private ?string $apiKey = null,
    ) {}

    public function apiKey(): ?string
    {
        return $this->apiKey === '' ? null : $this->apiKey;
    }

    public function withModel(string $model): self
    {
        return new self($this->provider, $model, $this->baseUrl, $this->apiKey);
    }

    /**
     * @return array<string, mixed>
     */
    public function __debugInfo(): array
    {
        return ['provider' => $this->provider->value, 'model' => $this->model, 'baseUrl' => $this->baseUrl, 'apiKey' => $this->apiKey === null ? null : '***'];
    }
}
