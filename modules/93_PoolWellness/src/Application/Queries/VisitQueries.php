<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Queries;

use App\Models\User;
use DateTimeImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Domain\Services\CampaignPlanner;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * Reads of the service visits and of the weekly route board.
 */
final class VisitQueries
{
    public function __construct(private readonly CampaignPlanner $planner) {}

    /**
     * @param  array<string, mixed>  $filters  status, visit_type, installation_id, from, to, zone
     * @return LengthAwarePaginator<int, ServiceVisit>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ServiceVisit::query()->with('installation')->orderBy('scheduled_date')->orderBy('number');

        foreach (['status', 'visit_type', 'installation_id'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (! empty($filters['from'])) {
            $query->where('scheduled_date', '>=', $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->where('scheduled_date', '<=', $filters['to']);
        }

        if (! empty($filters['zone'])) {
            $query->whereHas('installation', static fn ($installation) => $installation->where('zone', $filters['zone']));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws PoolWellnessException visit_not_found
     */
    public function find(string $id): ServiceVisit
    {
        return ServiceVisit::query()->with(['installation.customer', 'contract', 'consumables', 'chemistryLog'])->find($id)
            ?? throw PoolWellnessException::because('visit_not_found', [], 404);
    }

    /**
     * The visits of a week grouped by the zone of the installation.
     *
     * @return array{week_start: string, week_end: string, totals: array<string, int|float>, zones: list<array{zone: string|null, planned: int, completed: int, visits: Collection<int, ServiceVisit>}>}
     */
    public function weeklyRoute(string $weekStart, ?string $technicianId): array
    {
        $start = $this->planner->weekStart(new DateTimeImmutable($weekStart));
        $end = $start->modify('+6 days');
        $query = ServiceVisit::query()
            ->with('installation')
            ->whereBetween('scheduled_date', [$start->format('Y-m-d'), $end->format('Y-m-d')])
            ->where('status', '!=', VisitStatus::CANCELLED->value)
            ->orderBy('scheduled_date')
            ->orderBy('number');

        if ($technicianId !== null) {
            $query->where('technician_id', $technicianId);
        }

        $visits = $query->get();
        $groups = $visits->groupBy(static fn (ServiceVisit $visit): string => (string) $visit->installation->zone)->sortKeys();
        $zones = [];

        foreach ($groups as $zone => $group) {
            $zones[] = [
                'zone' => $zone === '' ? null : (string) $zone,
                'planned' => $group->count(),
                'completed' => $group->where('status', VisitStatus::COMPLETED)->count(),
                'visits' => $group->values(),
            ];
        }

        $planned = $visits->count();
        $completed = $visits->where('status', VisitStatus::COMPLETED)->count();

        return [
            'week_start' => $start->format('Y-m-d'),
            'week_end' => $end->format('Y-m-d'),
            'totals' => ['planned' => $planned, 'completed' => $completed, 'progress_percent' => $planned === 0 ? 0 : (int) round($completed / $planned * 100)],
            'zones' => $zones,
        ];
    }

    /**
     * Names of the technicians of the visits, by user id.
     *
     * @param  iterable<ServiceVisit>  $visits
     * @return array<string, string>
     */
    public function technicians(iterable $visits): array
    {
        $ids = [];

        foreach ($visits as $visit) {
            if ($visit->technician_id !== null) {
                $ids[] = $visit->technician_id;
            }
        }

        if ($ids === []) {
            return [];
        }

        return User::query()->whereIn('id', array_unique($ids))->pluck('name', 'id')->map(static fn ($name): string => (string) $name)->all();
    }
}
