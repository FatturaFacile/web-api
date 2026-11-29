<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\TechnicalRoomAsset;

/**
 * Reads of the technical registry.
 */
final class InstallationQueries
{
    /**
     * @param  array<string, mixed>  $filters  search (name, code, municipality), installation_type, zone, standard_profile, is_active
     * @return LengthAwarePaginator<int, Installation>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = Installation::query()->with(['customer', 'latestLog'])->withCount('assets')->orderBy('name');

        if (! empty($filters['search'])) {
            $term = '%'.mb_strtolower(trim((string) $filters['search'])).'%';
            $query->where(static function ($inner) use ($term): void {
                $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(municipality) LIKE ?', [$term]);
            });
        }

        foreach (['installation_type', 'zone', 'standard_profile'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (isset($filters['is_active']) && $filters['is_active'] !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws PoolWellnessException installation_not_found
     */
    public function find(string $id): Installation
    {
        return Installation::query()->with(['customer', 'latestLog'])->withCount('assets')->find($id)
            ?? throw PoolWellnessException::because('installation_not_found', [], 404);
    }

    /**
     * @return Collection<int, TechnicalRoomAsset>
     *
     * @throws PoolWellnessException installation_not_found
     */
    public function assets(string $installationId): Collection
    {
        Installation::query()->find($installationId) ?? throw PoolWellnessException::because('installation_not_found', [], 404);

        return TechnicalRoomAsset::query()->where('installation_id', $installationId)->orderBy('asset_type')->orderBy('name')->get();
    }
}
