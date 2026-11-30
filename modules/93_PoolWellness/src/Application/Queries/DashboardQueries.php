<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Queries;

use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\ContractStatus;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Enums\VisitType;
use Modules\PoolWellness\Domain\Services\CampaignPlanner;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\SeasonalContract;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * KPIs of the pool and wellness dashboard: active contracts, pending openings and winterizations, installations whose last water test is not
 * compliant and the progress of the weekly route.
 */
final class DashboardQueries
{
    public function __construct(private readonly CampaignPlanner $planner) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(): array
    {
        $today = now()->toDateString();
        $installations = Installation::query()->where('is_active', true)->with('latestLog')->get();
        $nonCompliant = $installations
            ->filter(static fn (Installation $installation): bool => $installation->latestLog !== null && $installation->latestLog->compliance_status !== null && $installation->latestLog->compliance_status !== ComplianceStatus::COMPLIANT)
            ->sortByDesc(static fn (Installation $installation): string => $installation->latestLog->logged_at->toIso8601String())
            ->map(static fn (Installation $installation): array => [
                'installation_id' => (string) $installation->id,
                'installation_name' => $installation->name,
                'compliance_status' => $installation->latestLog->compliance_status->value,
                'logged_at' => $installation->latestLog->logged_at->toIso8601String(),
            ])
            ->values();

        $weekStart = $this->planner->weekStart(now()->toDateTimeImmutable());
        $week = ServiceVisit::query()
            ->whereDate('scheduled_date', '>=', $weekStart->format('Y-m-d'))
            ->whereDate('scheduled_date', '<=', $weekStart->modify('+6 days')->format('Y-m-d'))
            ->where('status', '!=', VisitStatus::CANCELLED->value)
            ->get(['status']);
        $planned = $week->count();
        $completed = $week->where('status', VisitStatus::COMPLETED)->count();

        return [
            'active_contracts' => SeasonalContract::query()->where('status', ContractStatus::ACTIVE->value)->where('starts_on', '<=', $today)->where('ends_on', '>=', $today)->count(),
            'pending_openings' => $this->pending(VisitType::OPENING),
            'pending_winterizations' => $this->pending(VisitType::WINTERIZING),
            'non_compliant_count' => $nonCompliant->count(),
            'installations_total' => $installations->count(),
            'non_compliant_installations' => $nonCompliant->take(20)->all(),
            'weekly_route' => [
                'week_start' => $weekStart->format('Y-m-d'),
                'week_end' => $weekStart->modify('+6 days')->format('Y-m-d'),
                'planned' => $planned,
                'completed' => $completed,
                'progress_percent' => $planned === 0 ? 0 : (int) round($completed / $planned * 100),
            ],
        ];
    }

    private function pending(VisitType $type): int
    {
        return ServiceVisit::query()->where('visit_type', $type->value)->where('status', VisitStatus::PLANNED->value)->count();
    }
}
