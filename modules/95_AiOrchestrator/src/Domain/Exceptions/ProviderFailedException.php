<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Exceptions;

/**
 * A final provider failure (rejected key, unknown model, malformed request, unsupported operation): no failover, HTTP 502.
 */
final class ProviderFailedException extends AiOrchestratorException
{
    public static function forProvider(string $code, string $provider, int $upstreamStatus = 0): self
    {
        return new self($code, ['provider' => $provider, 'upstream_status' => $upstreamStatus], 502);
    }
}
