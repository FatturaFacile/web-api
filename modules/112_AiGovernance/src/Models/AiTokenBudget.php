<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Monthly token and cost cap of the company, a department, a user or a feature (no user, no department and feature code all = the whole company).
 *
 * @property string|null $department_id
 * @property string|null $user_id
 * @property string $feature_code
 * @property string $period_type
 * @property string $currency
 * @property int|null $monthly_token_limit
 * @property string|null $monthly_cost_limit
 * @property int $alert_threshold_percent
 * @property bool $hard_cap_enabled
 * @property CarbonInterface|null $last_alert_sent_at
 */
final class AiTokenBudget extends BaseEnterpriseModel
{
    protected $table = 'ai_token_budgets';

    protected function casts(): array
    {
        return [
            'monthly_token_limit' => 'integer',
            'monthly_cost_limit' => 'decimal:4',
            'alert_threshold_percent' => 'integer',
            'hard_cap_enabled' => 'boolean',
            'last_alert_sent_at' => 'datetime',
        ];
    }

    /**
     * The most specific scope of the budget: user, department, feature or tenant.
     */
    public function level(): string
    {
        return match (true) {
            $this->user_id !== null => 'user',
            $this->department_id !== null => 'department',
            $this->feature_code !== 'all' => 'feature',
            default => 'tenant',
        };
    }
}
