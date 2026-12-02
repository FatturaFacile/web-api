<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Models\InternalTransfer;
use Modules\TransferPricing\Models\ResponsibilityCenter;

/**
 * CRUD and hierarchy of the responsibility centers: the tree must stay acyclic and a center that has children or internal transfers is not deleted.
 */
final class ResponsibilityCenterService
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, ResponsibilityCenter>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return ResponsibilityCenter::query()
            ->when(! empty($filters['q']), function ($query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['q']).'%';
                $query->where(fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
            })
            ->when(! empty($filters['center_type']), fn ($query) => $query->where('center_type', (string) $filters['center_type']))
            ->when(isset($filters['is_active']) && $filters['is_active'] !== '', fn ($query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(! empty($filters['parent_id']), fn ($query) => $query->where('parent_id', (string) $filters['parent_id']))
            ->orderBy('code')
            ->paginate($perPage);
    }

    /**
     * The whole tree as nested arrays (children under `children`), ordered by code.
     *
     * @return list<array<string, mixed>>
     */
    public function tree(): array
    {
        $all = ResponsibilityCenter::query()->orderBy('code')->get();
        $byParent = [];

        foreach ($all as $center) {
            $byParent[(string) ($center->parent_id ?? '')][] = $center;
        }

        $known = $all->pluck('id')->map(static fn (mixed $id): string => (string) $id)->flip();
        $build = function (string $parentId) use (&$build, $byParent): array {
            return array_map(static fn (ResponsibilityCenter $center): array => ['model' => $center, 'children' => $build((string) $center->getKey())], $byParent[$parentId] ?? []);
        };

        $roots = $build('');

        // Centers whose parent is outside the visible set are shown as roots.
        foreach ($byParent as $parentId => $children) {
            if ($parentId !== '' && ! isset($known[$parentId])) {
                foreach ($children as $orphan) {
                    $roots[] = ['model' => $orphan, 'children' => $build((string) $orphan->getKey())];
                }
            }
        }

        return $roots;
    }

    public function find(string $id): ResponsibilityCenter
    {
        return ResponsibilityCenter::query()->find($id) ?? throw TransferPricingException::because('center_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): ResponsibilityCenter
    {
        $this->assertParent(null, $data['parent_id'] ?? null);

        return ResponsibilityCenter::query()->create($data + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): ResponsibilityCenter
    {
        $center = $this->find($id);

        if (array_key_exists('parent_id', $data)) {
            $this->assertParent($center, $data['parent_id']);
        }

        $center->fill($data + ['updated_by' => $userId])->save();

        return $center->refresh();
    }

    public function delete(string $id): void
    {
        $center = $this->find($id);

        if (ResponsibilityCenter::query()->where('parent_id', $id)->exists()) {
            throw TransferPricingException::because('center_has_children');
        }

        if (InternalTransfer::query()->where(fn ($query) => $query->where('from_center_id', $id)->orWhere('to_center_id', $id))->exists()) {
            throw TransferPricingException::because('center_has_transfers');
        }

        DB::transaction(static fn () => $center->delete());
    }

    /**
     * Ids of the center and of every descendant.
     *
     * @return list<string>
     */
    public function subtreeIds(string $id): array
    {
        $children = ResponsibilityCenter::query()->get(['id', 'parent_id'])->groupBy(static fn (ResponsibilityCenter $center): string => (string) ($center->parent_id ?? ''));
        $ids = [];
        $queue = [$id];

        while ($queue !== []) {
            $current = array_shift($queue);

            if (in_array($current, $ids, true)) {
                continue;
            }

            $ids[] = $current;

            foreach ($children->get($current, []) as $child) {
                $queue[] = (string) $child->getKey();
            }
        }

        return $ids;
    }

    private function assertParent(?ResponsibilityCenter $center, mixed $parentId): void
    {
        if ($parentId === null || $parentId === '') {
            return;
        }

        $parent = ResponsibilityCenter::query()->find((string) $parentId) ?? throw TransferPricingException::because('invalid_parent');

        if ($center !== null && in_array((string) $parent->getKey(), $this->subtreeIds((string) $center->getKey()), true)) {
            throw TransferPricingException::because('center_cycle');
        }
    }
}
