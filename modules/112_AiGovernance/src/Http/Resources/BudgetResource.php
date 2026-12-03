<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AiGovernance\Models\AiTokenBudget;

/**
 * A budget with its consumption of the billing period: the resource wraps ['budget' => AiTokenBudget, 'usage' => array].
 *
 * @property array{budget: AiTokenBudget, usage: array<string, mixed>} $resource
 */
final class BudgetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $budget = $this->resource['budget'];

        return [
            'id' => $budget->id,
            'level' => $budget->level(),
            'user_id' => $budget->user_id,
            'department_id' => $budget->department_id,
            'feature_code' => $budget->feature_code,
            'period_type' => $budget->period_type,
            'currency' => $budget->currency,
            'monthly_token_limit' => $budget->monthly_token_limit,
            'monthly_cost_limit' => $budget->monthly_cost_limit,
            'alert_threshold_percent' => $budget->alert_threshold_percent,
            'hard_cap_enabled' => $budget->hard_cap_enabled,
            'last_alert_sent_at' => $budget->last_alert_sent_at?->toIso8601String(),
            'usage' => $this->resource['usage'],
        ];
    }
}
