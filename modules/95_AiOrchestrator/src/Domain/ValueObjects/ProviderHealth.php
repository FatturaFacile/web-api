<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

/**
 * Result of a handshake with a provider. `errorCode` is a stable code (unreachable, timeout, unauthorized, model_not_found,
 * http_error), never the text of the upstream body, which may echo a key.
 */
final readonly class ProviderHealth
{
    /**
     * @param  list<string>  $availableModels  at most a few dozen names, to help the administrator pick one
     */
    public function __construct(
        public bool $reachable,
        public bool $modelAvailable,
        public int $latencyMs,
        public ?string $errorCode = null,
        public array $availableModels = [],
    ) {}

    public function ok(): bool
    {
        return $this->reachable && $this->modelAvailable && $this->errorCode === null;
    }
}
