<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Exceptions;

/**
 * A provider that the data residency mode of the company does not allow was configured or called: HTTP 403.
 */
final class DataResidencyViolationException extends AiOrchestratorException
{
    public static function forProvider(string $provider, string $mode): self
    {
        return new self('residency_blocked', ['provider' => $provider, 'mode' => $mode], 403);
    }
}
