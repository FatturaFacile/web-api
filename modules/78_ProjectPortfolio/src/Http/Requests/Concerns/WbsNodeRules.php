<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests\Concerns;

use Illuminate\Validation\Rule;
use Modules\ProjectPortfolio\Enums\KanbanStatus;
use Modules\ProjectPortfolio\Enums\WbsNodeType;

trait WbsNodeRules
{
    use ValidatesProjectReferences;

    /**
     * @return array<string, list<mixed>>
     */
    protected function wbsNodeRules(bool $partial): array
    {
        $required = $partial ? ['sometimes'] : ['required'];

        return [
            'parent_node_id' => ['nullable', 'uuid', $this->projectNodeExists()],
            'sort_order' => ['sometimes', 'integer', 'min:0'],
            'title' => [...$required, 'string', 'max:255'],
            'description' => ['nullable', 'string'],
            'assigned_role' => ['nullable', 'string', 'max:100'],
            'assignee_id' => ['nullable', 'uuid', $this->tenantMember()],
            'node_type' => [...$required, Rule::enum(WbsNodeType::class)],
            'duration_days' => ['sometimes', 'integer', 'min:0'],
            'planned_hours' => ['sometimes', 'numeric', 'min:0'],
            'actual_hours' => ['sometimes', 'numeric', 'min:0'],
            'planned_cost' => ['sometimes', 'numeric', 'min:0'],
            'actual_cost' => ['sometimes', 'numeric', 'min:0'],
            'planned_revenue' => ['sometimes', 'numeric', 'min:0'],
            'start_date' => ['nullable', 'date'],
            'end_date' => ['nullable', 'date', 'after_or_equal:start_date'],
            'percent_complete' => ['sometimes', 'numeric', 'min:0', 'max:100'],
            'kanban_status' => ['sometimes', Rule::enum(KanbanStatus::class)],
        ];
    }
}
