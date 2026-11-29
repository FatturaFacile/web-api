<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\ChemicalDosingRule;
use Modules\PoolWellness\Models\SeasonalContract;

/**
 * Reads of the seasonal contracts and of the dosing rules.
 */
final class ContractQueries
{
    /**
     * @param  array<string, mixed>  $filters  status, installation_id, contract_tier, season_year
     * @return LengthAwarePaginator<int, SeasonalContract>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = $this->base()->orderByDesc('season_year')->orderBy('number');

        foreach (['status', 'installation_id', 'contract_tier', 'season_year'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws PoolWellnessException contract_not_found
     */
    public function find(string $id): SeasonalContract
    {
        return $this->base()->find($id) ?? throw PoolWellnessException::because('contract_not_found', [], 404);
    }

    /**
     * Global and company dosing rules, company rules first.
     *
     * @return list<ChemicalDosingRule>
     */
    public function rules(): array
    {
        return ChemicalDosingRule::query()->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')->orderBy('target')->orderBy('priority')->get()->all();
    }

    /**
     * @return Builder<SeasonalContract>
     */
    private function base(): Builder
    {
        return SeasonalContract::query()->with('installation')->withCount([
            'visits as visits_planned_count' => static fn (Builder $visits) => $visits->where('status', VisitStatus::PLANNED->value),
            'visits as visits_completed_count' => static fn (Builder $visits) => $visits->where('status', VisitStatus::COMPLETED->value),
        ]);
    }
}
