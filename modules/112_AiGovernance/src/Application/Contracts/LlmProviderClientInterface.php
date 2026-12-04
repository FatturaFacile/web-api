<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Contracts;

use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Unified client of a model provider. The prompt it receives is already pseudonymised; the adapter only speaks the wire protocol of the provider,
 * extracts the token usage and fails with ProviderUnavailableException (timeout, error status, open circuit breaker).
 */
interface LlmProviderClientInterface
{
    public function provider(): LlmProvider;

    public function complete(LlmRequest $request, ResolvedRoute $route): LlmCompletion;
}
