<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

/**
 * A hard capped budget (user, department, feature or company) is used up for the billing period.
 */
final class TokenBudgetExceededException extends AiGovernanceException
{
    public function __construct(public readonly string $budgetId, public readonly string $level)
    {
        parent::__construct('budget_exceeded', 429, ['level' => $level]);
    }
}
