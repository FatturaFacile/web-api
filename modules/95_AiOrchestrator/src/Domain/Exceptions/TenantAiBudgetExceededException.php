<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Exceptions;

/**
 * The monthly AI budget of the company is spent and no local model can take over: HTTP 402 Payment Required.
 */
final class TenantAiBudgetExceededException extends AiOrchestratorException
{
    public static function forSpend(string $spent, string $cap, string $currency): self
    {
        return new self('budget_exceeded', ['spent' => $spent, 'cap' => $cap, 'currency' => $currency], 402);
    }
}
