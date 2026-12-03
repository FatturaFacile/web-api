<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\DTOs;

use Modules\AiGovernance\Domain\Enums\FeatureCode;

/**
 * Who consumes: the scopes (user, department, feature, company) whose budgets apply to a call.
 */
final readonly class BudgetContext
{
    public function __construct(
        public string $tenantId,
        public FeatureCode $feature,
        public ?string $userId = null,
        public ?string $departmentId = null,
    ) {}
}
