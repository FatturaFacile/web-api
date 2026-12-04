<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Events;

/**
 * A budget crossed its alert threshold (80% by default). Emitted once per budget and billing period; listeners notify the owners and the DPO.
 */
final readonly class TokenBudgetThresholdReachedEvent
{
    public function __construct(
        public string $tenantId,
        public string $budgetId,
        public string $level,
        public float $percent,
        public string $measure,
        public string $billingPeriod,
    ) {}
}
