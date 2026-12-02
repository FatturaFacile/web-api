<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Models\BenchmarkCorridor;

/**
 * Benchmark studies (OECD interquartile ranges). The global reference corridors (no tenant) are read-only; a tenant keeps its own studies next to them.
 */
final class BenchmarkService
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, BenchmarkCorridor>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return BenchmarkCorridor::query()
            ->when(! empty($filters['fiscal_year']), fn ($query) => $query->where('fiscal_year', (int) $filters['fiscal_year']))
            ->when(! empty($filters['service_category']), fn ($query) => $query->where('service_category', (string) $filters['service_category']))
            ->when(! empty($filters['profit_level_indicator']), fn ($query) => $query->where('profit_level_indicator', (string) $filters['profit_level_indicator']))
            ->when(! empty($filters['jurisdiction_axis']), fn ($query) => $query->where('jurisdiction_axis', (string) $filters['jurisdiction_axis']))
            ->orderByDesc('fiscal_year')
            ->orderBy('service_category')
            ->orderBy('profit_level_indicator')
            ->paginate($perPage);
    }

    public function find(string $id): BenchmarkCorridor
    {
        return BenchmarkCorridor::query()->find($id) ?? throw TransferPricingException::because('no_corridor', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): BenchmarkCorridor
    {
        return BenchmarkCorridor::query()->create($data + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): BenchmarkCorridor
    {
        $corridor = $this->editable($id);
        $corridor->fill($data + ['updated_by' => $userId])->save();

        return $corridor->refresh();
    }

    public function delete(string $id): void
    {
        $this->editable($id)->delete();
    }

    private function editable(string $id): BenchmarkCorridor
    {
        $corridor = $this->find($id);

        if ($corridor->isGlobal()) {
            throw TransferPricingException::because('global_read_only', [], 403);
        }

        return $corridor;
    }
}
