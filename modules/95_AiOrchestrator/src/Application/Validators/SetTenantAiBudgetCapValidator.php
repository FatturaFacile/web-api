<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Validators;

use Modules\AiOrchestrator\Application\Commands\SetTenantAiBudgetCapCommand;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;

/**
 * The cap is a positive amount with at most two decimals; no cap (null) means unlimited.
 */
final class SetTenantAiBudgetCapValidator
{
    private const float MAXIMUM = 999_999_999.99;

    public function validate(SetTenantAiBudgetCapCommand $command): void
    {
        if ($command->monthlyCap === null) {
            return;
        }

        if (! is_numeric($command->monthlyCap) || (float) $command->monthlyCap <= 0.0 || (float) $command->monthlyCap > self::MAXIMUM || preg_match('/^\d+(\.\d{1,2})?$/', $command->monthlyCap) !== 1) {
            throw AiOrchestratorException::because('budget_cap_invalid');
        }
    }
}
