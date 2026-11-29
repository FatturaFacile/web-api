<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Modules\CuttingOptimizer\Domain\Exceptions\CuttingException;
use Modules\CuttingOptimizer\Models\DemandItem;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;

/**
 * Read side of the cutting optimizer: filtered pages of jobs, stock profiles and remnant lots, a job with its solution.
 */
final class CuttingQueries
{
    /**
     * @param  array<string, mixed>  $filters  status, optimization_type, search
     * @return LengthAwarePaginator<int, OptimizationJob>
     */
    public function jobs(array $filters, int $perPage): LengthAwarePaginator
    {
        return OptimizationJob::query()
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->when($filters['optimization_type'] ?? null, static fn (Builder $q, string $v) => $q->where('optimization_type', $v))
            ->when($filters['search'] ?? null, static fn (Builder $q, string $v) => $q->where(static fn (Builder $w) => $w
                ->whereRaw('LOWER(job_code) LIKE ?', ['%'.mb_strtolower($v).'%'])->orWhereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower($v).'%'])))
            ->latest('created_at')
            ->paginate($perPage);
    }

    public function job(string $id, bool $withSolution = true): OptimizationJob
    {
        $query = OptimizationJob::query()->with('demandItems');

        if ($withSolution) {
            $query->with(['patterns.placements.demandItem']);
        }

        return $query->find($id) ?? throw CuttingException::because('job_not_found', [], 404);
    }

    /**
     * @return Collection<int, DemandItem>
     */
    public function items(string $jobId): Collection
    {
        return $this->job($jobId, false)->demandItems;
    }

    public function pattern(string $jobId, string $patternId): Pattern
    {
        return Pattern::query()->with('placements.demandItem')->where('job_id', $jobId)->find($patternId) ?? throw CuttingException::because('pattern_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $filters  kind, material, search, active
     * @return LengthAwarePaginator<int, StockProfile>
     */
    public function profiles(array $filters, int $perPage): LengthAwarePaginator
    {
        return StockProfile::query()
            ->when($filters['kind'] ?? null, static fn (Builder $q, string $v) => $q->where('kind', $v))
            ->when($filters['material'] ?? null, static fn (Builder $q, string $v) => $q->whereRaw('LOWER(material) = ?', [mb_strtolower($v)]))
            ->when(isset($filters['active']), static fn (Builder $q) => $q->where('is_active', filter_var($filters['active'], FILTER_VALIDATE_BOOLEAN)))
            ->when($filters['search'] ?? null, static fn (Builder $q, string $v) => $q->where(static fn (Builder $w) => $w
                ->whereRaw('LOWER(code) LIKE ?', ['%'.mb_strtolower($v).'%'])->orWhereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower($v).'%'])))
            ->orderBy('material')->orderBy('thickness_mm')->orderBy('length_mm')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters  status, kind, material, location, min_length, search
     * @return LengthAwarePaginator<int, RemnantLot>
     */
    public function remnants(array $filters, int $perPage): LengthAwarePaginator
    {
        return RemnantLot::query()
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->when($filters['kind'] ?? null, static fn (Builder $q, string $v) => $q->where('kind', $v))
            ->when($filters['material'] ?? null, static fn (Builder $q, string $v) => $q->whereRaw('LOWER(material) = ?', [mb_strtolower($v)]))
            ->when($filters['location'] ?? null, static fn (Builder $q, string $v) => $q->whereRaw('LOWER(location) LIKE ?', ['%'.mb_strtolower($v).'%']))
            ->when($filters['min_length'] ?? null, static fn (Builder $q, mixed $v) => $q->where('length_mm', '>=', (float) $v))
            ->when($filters['search'] ?? null, static fn (Builder $q, string $v) => $q->where(static fn (Builder $w) => $w
                ->whereRaw('LOWER(barcode) LIKE ?', ['%'.mb_strtolower($v).'%'])->orWhereRaw('LOWER(sku) LIKE ?', ['%'.mb_strtolower($v).'%'])))
            ->latest('created_at')
            ->paginate($perPage);
    }

    public function remnant(string $id): RemnantLot
    {
        return RemnantLot::query()->find($id) ?? throw CuttingException::because('remnant_not_found', [], 404);
    }

    public function profile(string $id): StockProfile
    {
        return StockProfile::query()->find($id) ?? throw CuttingException::because('profile_not_found', [], 404);
    }
}
