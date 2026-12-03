<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Commands;

use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;

/**
 * Monthly AI spend cap of a company, applied to the routing of every capability. A null cap removes the limit.
 */
final readonly class SetTenantAiBudgetCapCommand
{
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public ?string $monthlyCap,
        public BudgetCurrency $currency = BudgetCurrency::CHF,
        public bool $degradeToLocalOnBudgetExceeded = true,
    ) {}
}
