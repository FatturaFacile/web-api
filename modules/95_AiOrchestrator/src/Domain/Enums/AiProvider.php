<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Enums;

/**
 * The vendors (or servers) a task can be routed to. `LocalOllama` and `LocalVllm` run on the company's own hardware: nothing
 * leaves the network, which is what the strict data residency mode requires.
 */
enum AiProvider: string
{
    case GoogleGemini = 'GoogleGemini';
    case OpenAi = 'OpenAi';
    case GitHubCopilotModels = 'GitHubCopilotModels';
    case AnthropicClaude = 'AnthropicClaude';
    case LocalOllama = 'LocalOllama';
    case LocalVllm = 'LocalVllm';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function isLocal(): bool
    {
        return $this === self::LocalOllama || $this === self::LocalVllm;
    }

    public function isCloud(): bool
    {
        return ! $this->isLocal();
    }

    public function requiresApiKey(): bool
    {
        return $this->isCloud();
    }

    public function supportsEmbeddings(): bool
    {
        return $this !== self::AnthropicClaude;
    }

    /**
     * The endpoint used when the policy sets none. The local servers have a conventional port; the cloud vendors a public host.
     */
    public function defaultBaseUrl(): string
    {
        return match ($this) {
            self::GoogleGemini => 'https://generativelanguage.googleapis.com',
            self::OpenAi => 'https://api.openai.com/v1',
            self::GitHubCopilotModels => 'https://models.github.ai/inference',
            self::AnthropicClaude => 'https://api.anthropic.com',
            self::LocalOllama => 'http://localhost:11434',
            self::LocalVllm => 'http://localhost:8000',
        };
    }
}
