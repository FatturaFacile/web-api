<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Pagination\LengthAwarePaginator as Paginator;
use Modules\Cmms\Application\Contracts\StockGateway;
use Modules\Cmms\Domain\Enums\StockHealth;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Domain\Services\StockHealthClassifier;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsSparePart;

/**
 * The bill of materials of the assets: the catalogue items kept as spare parts, with the thresholds that drive the reorder and the live stock availability of
 * the inventory behind each one (on hand, health).
 */
final class SparePartService
{
    public function __construct(private readonly StockGateway $stock, private readonly StockHealthClassifier $classifier) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CmmsSparePart>
     */
    public function paginate(array $filters, int $perPage, int $page = 1): LengthAwarePaginator
    {
        $query = $this->query($filters);

        if (! isset($filters['health'])) {
            $paginator = $query->paginate($perPage, page: $page);
            $this->withStock($paginator->getCollection());

            return $paginator;
        }

        $all = $this->withStock($query->get())->filter(static fn (CmmsSparePart $part): bool => $part->getAttribute('health') === $filters['health'])->values();

        return new Paginator($all->forPage($page, $perPage)->values(), $all->count(), $perPage, $page);
    }

    /**
     * @return Collection<int, CmmsSparePart>
     */
    public function forAsset(string $assetId): Collection
    {
        return $this->withStock(CmmsSparePart::query()->with(['asset:id,code,name', 'product:id,sku,name'])->where('asset_id', $assetId)->orderBy('created_at')->get());
    }

    public function find(string $id): CmmsSparePart
    {
        $part = CmmsSparePart::query()->with(['asset:id,code,name', 'product:id,sku,name'])->findOrFail($id);
        $this->withStock(new Collection([$part]));

        return $part;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $assetId, array $data, ?string $userId): CmmsSparePart
    {
        CmmsAsset::query()->findOrFail($assetId);

        if (CmmsSparePart::query()->where('asset_id', $assetId)->where('product_id', $data['product_id'])->exists()) {
            throw CmmsRuleViolation::because('SPARE_PART_DUPLICATE');
        }

        $part = CmmsSparePart::query()->create($data + ['asset_id' => $assetId, 'created_by' => $userId]);

        return $this->find((string) $part->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CmmsSparePart
    {
        $part = CmmsSparePart::query()->findOrFail($id);
        unset($data['asset_id'], $data['product_id']);
        $part->update($data);

        return $this->find($id);
    }

    public function delete(string $id): void
    {
        CmmsSparePart::query()->findOrFail($id)->delete();
    }

    /**
     * Sets `on_hand` and `health` on every part, with one stock query per warehouse.
     *
     * @param  Collection<int, CmmsSparePart>  $parts
     * @return Collection<int, CmmsSparePart>
     */
    public function withStock(Collection $parts): Collection
    {
        foreach ($parts->groupBy(static fn (CmmsSparePart $part): string => (string) $part->warehouse_id) as $warehouseId => $group) {
            $levels = $this->stock->onHand($group->pluck('product_id')->map(static fn ($id): string => (string) $id)->unique()->values()->all(), $warehouseId !== '' ? (string) $warehouseId : null);

            foreach ($group as $part) {
                $onHand = $levels[(string) $part->product_id] ?? 0.0;
                $part->setAttribute('on_hand', $onHand);
                $part->setAttribute('health', $this->health($part, $onHand)->value);
            }
        }

        return $parts;
    }

    public function health(CmmsSparePart $part, float $onHand): StockHealth
    {
        return $this->classifier->classify($onHand, (float) $part->reorder_point, (float) $part->min_stock, (float) $part->safety_stock);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<CmmsSparePart>
     */
    private function query(array $filters): Builder
    {
        return CmmsSparePart::query()
            ->with(['asset:id,code,name', 'product:id,sku,name'])
            ->when(isset($filters['asset_id']), static fn (Builder $query) => $query->where('asset_id', $filters['asset_id']))
            ->when(isset($filters['is_critical']), static fn (Builder $query) => $query->where('is_critical', filter_var($filters['is_critical'], FILTER_VALIDATE_BOOLEAN)))
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->whereHas('product', static fn (Builder $product) => $product->whereRaw('LOWER(sku) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
            })
            ->orderByDesc('is_critical')
            ->orderBy('created_at');
    }
}
