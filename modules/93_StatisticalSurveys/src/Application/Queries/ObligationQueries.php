<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Carbon;
use Modules\StatisticalSurveys\Domain\Enums\ObligationStatus;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\Obligation;

/**
 * Reads of the obligations: the filtered list with deadline alerts, the latest run of each obligation and the dashboard counters.
 */
final class ObligationQueries
{
    private const int UPCOMING_DAYS = 30;

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, Obligation>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = Obligation::query();

        foreach (['authority', 'survey_code', 'reference_year', 'status'] as $column) {
            if (($filters[$column] ?? '') !== '') {
                $query->where($column, $filters[$column]);
            }
        }

        match ($filters['alert'] ?? null) {
            'overdue' => $this->overdue($query),
            'upcoming' => $this->upcoming($query),
            default => null,
        };

        return $query->orderBy('mandatory_deadline')->orderBy('survey_code')->paginate($perPage);
    }

    public function find(string $id): Obligation
    {
        return Obligation::query()->find($id) ?? throw StatisticalSurveysException::because('obligation_not_found', [], 404);
    }

    /**
     * The newest run of each obligation, keyed by obligation id.
     *
     * @param  list<string>  $obligationIds
     * @return array<string, DeclarationRun>
     */
    public function latestRuns(array $obligationIds): array
    {
        $latest = [];

        foreach (DeclarationRun::query()->whereIn('obligation_id', $obligationIds)->orderByDesc('run_number')->get() as $run) {
            $latest[$run->obligation_id] ??= $run;
        }

        return $latest;
    }

    /**
     * @return array{active: int, upcoming_30_days: int, sanctionable_alerts: int, submitted: int, overdue: int}
     */
    public function dashboard(?int $year): array
    {
        $base = fn (): Builder => Obligation::query()->when($year !== null, fn (Builder $q) => $q->where('reference_year', $year));
        $open = fn (): Builder => $this->open($base());

        return [
            'active' => $open()->count(),
            'upcoming_30_days' => $this->upcoming($open())->count(),
            'sanctionable_alerts' => $open()->where('is_sanctionable', true)->where('mandatory_deadline', '<=', Carbon::today()->addDays(self::UPCOMING_DAYS)->toDateString())->count(),
            'submitted' => $base()->whereIn('status', [ObligationStatus::SUBMITTED->value, ObligationStatus::ACKNOWLEDGED->value])->count(),
            'overdue' => $this->overdue($open())->count(),
        ];
    }

    /**
     * @param  Builder<Obligation>  $query
     * @return Builder<Obligation>
     */
    private function open(Builder $query): Builder
    {
        return $query->whereNotIn('status', [ObligationStatus::SUBMITTED->value, ObligationStatus::ACKNOWLEDGED->value]);
    }

    /**
     * @param  Builder<Obligation>  $query
     * @return Builder<Obligation>
     */
    private function overdue(Builder $query): Builder
    {
        return $this->open($query)->where('mandatory_deadline', '<', Carbon::today()->toDateString());
    }

    /**
     * @param  Builder<Obligation>  $query
     * @return Builder<Obligation>
     */
    private function upcoming(Builder $query): Builder
    {
        return $this->open($query)->whereBetween('mandatory_deadline', [Carbon::today()->toDateString(), Carbon::today()->addDays(self::UPCOMING_DAYS)->toDateString()]);
    }
}
