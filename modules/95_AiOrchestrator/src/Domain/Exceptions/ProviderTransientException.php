<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Exceptions;

/**
 * A failure that may pass on its own (HTTP 429, 502, 503, 504, a timeout or a refused connection): the orchestrator retries on the
 * fallback provider. The message never carries the key or the body of the request.
 */
final class ProviderTransientException extends AiOrchestratorException
{
    public static function because503(string $provider, string $reason): self
    {
        return new self('provider_unavailable', ['provider' => $provider, 'reason' => $reason], 503);
    }
}
