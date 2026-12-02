<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Queries;

use Illuminate\Database\Eloquent\Collection;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Models\Project;

final readonly class GetPortfolioOverviewQuery
{
    /**
     * @param  array<string, mixed>  $filters
     * @return array{kpis: array<string, float|int>, projects: Collection<int, Project>}
     */
    public function handle(array $filters = []): array
    {
        $query = Project::query()->where('is_template', false);

        if (isset($filters['status']) && is_string($filters['status']) && $filters['status'] !== '') {
            $query->where('status', $filters['status']);
        }
        if (isset($filters['project_type']) && is_string($filters['project_type']) && $filters['project_type'] !== '') {
            $query->where('project_type', $filters['project_type']);
        }
        if (isset($filters['search']) && is_string($filters['search']) && $filters['search'] !== '') {
            $term = mb_strtolower($filters['search']);
            $query->where(static function ($q) use ($term): void {
                $q->whereRaw('LOWER(name) LIKE ?', ["%{$term}%"])
                    ->orWhereRaw('LOWER(project_code) LIKE ?', ["%{$term}%"]);
            });
        }

        /** @var Collection<int, Project> $projects */
        $projects = $query->orderByDesc('created_at')->get();

        $activeCount = $projects->where('status', ProjectStatus::Active)->count();
        $totalPlannedRevenue = (float) $projects->sum('planned_revenue');
        $totalPlannedCost = (float) $projects->sum('planned_cost');
        $totalActualCost = (float) $projects->sum('actual_cost');
        $avgProgress = $projects->isNotEmpty()
            ? round((float) $projects->avg('percent_complete'), 2)
            : 0.0;

        return [
            'kpis' => [
                'total_projects' => $projects->count(),
                'active_projects' => $activeCount,
                'total_planned_revenue' => round($totalPlannedRevenue, 2),
                'total_planned_cost' => round($totalPlannedCost, 2),
                'total_actual_cost' => round($totalActualCost, 2),
                'average_percent_complete' => $avgProgress,
            ],
            'projects' => $projects,
        ];
    }
}
