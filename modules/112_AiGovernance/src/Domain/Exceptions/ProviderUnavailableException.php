<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

/**
 * The model endpoint failed, answered with an error or its circuit breaker is open.
 */
final class ProviderUnavailableException extends AiGovernanceException
{
    public function __construct(public readonly string $provider, public readonly string $reason = 'unavailable')
    {
        parent::__construct('provider_unavailable', 502, ['provider' => $provider]);
    }
}
