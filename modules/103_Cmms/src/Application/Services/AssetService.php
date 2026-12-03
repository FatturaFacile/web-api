<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Cmms\Domain\Enums\AssetLevel;
use Modules\Cmms\Domain\Enums\OperationalStatus;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsWorkOrder;

/**
 * The asset registry: five level hierarchy kept as an adjacency list (parent_id) plus a materialized path ("/root/child/…/") and depth, so subtrees and
 * ancestors are one indexed query. Levels may be skipped (a machine straight under a plant) but a child is always on a deeper level than its parent.
 */
final class AssetService
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CmmsAsset>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return CmmsAsset::query()
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner
                    ->whereRaw('LOWER(code) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(name) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(COALESCE(serial_number, \'\')) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(COALESCE(barcode, \'\')) LIKE ?', [$term]));
            })
            ->when(isset($filters['asset_level']), static fn (Builder $query) => $query->where('asset_level', $filters['asset_level']))
            ->when(isset($filters['operational_status']), static fn (Builder $query) => $query->where('operational_status', $filters['operational_status']))
            ->when(isset($filters['criticality']), static fn (Builder $query) => $query->where('criticality', $filters['criticality']))
            ->when(array_key_exists('parent_id', $filters) && $filters['parent_id'] !== null, static fn (Builder $query) => $query->where('parent_id', $filters['parent_id']))
            ->withCount('children')
            ->orderBy('path')
            ->paginate($perPage);
    }

    public function find(string $id): CmmsAsset
    {
        return CmmsAsset::query()->withCount('children')->findOrFail($id);
    }

    /**
     * Resolves the asset of a telemetry message by id, code or barcode.
     *
     * @param  array<string, mixed>  $identifier
     */
    public function resolve(array $identifier): CmmsAsset
    {
        $query = CmmsAsset::query();

        if (! empty($identifier['asset_id'])) {
            $query->whereKey($identifier['asset_id']);
        } elseif (! empty($identifier['asset_code'])) {
            $query->where('code', $identifier['asset_code']);
        } elseif (! empty($identifier['barcode'])) {
            $query->where('barcode', $identifier['barcode']);
        } else {
            throw CmmsRuleViolation::because('ASSET_IDENTIFIER_REQUIRED');
        }

        return $query->first() ?? throw CmmsRuleViolation::because('ASSET_NOT_FOUND', [], 404);
    }

    /**
     * Nested hierarchy for the tree view (one query for the assets, one for the open work order counters).
     *
     * @return list<array<string, mixed>>
     */
    public function tree(?string $rootId = null): array
    {
        $root = $rootId !== null ? CmmsAsset::query()->findOrFail($rootId) : null;

        $assets = CmmsAsset::query()
            ->when($root !== null, static fn (Builder $query) => $query->where('path', 'like', $root->path.'%'))
            ->orderBy('code')
            ->get(['id', 'parent_id', 'code', 'name', 'asset_level', 'operational_status', 'criticality', 'depth', 'path']);

        $open = CmmsWorkOrder::query()
            ->whereIn('status', WorkOrderStatus::openValues())
            ->select('asset_id', DB::raw('COUNT(*) as aggregate'))
            ->groupBy('asset_id')
            ->pluck('aggregate', 'asset_id');

        $known = $assets->pluck('id')->all();
        $byParent = [];

        foreach ($assets as $asset) {
            $parent = $asset->parent_id !== null && in_array($asset->parent_id, $known, true) && $asset->id !== $rootId ? (string) $asset->parent_id : '';
            $byParent[$parent][] = $asset;
        }

        $build = function (string $parent) use (&$build, $byParent, $open): array {
            $nodes = [];

            foreach ($byParent[$parent] ?? [] as $asset) {
                $nodes[] = [
                    'id' => $asset->id,
                    'parent_id' => $asset->parent_id,
                    'code' => $asset->code,
                    'name' => $asset->name,
                    'asset_level' => $asset->asset_level->value,
                    'operational_status' => $asset->operational_status->value,
                    'criticality' => $asset->criticality->value,
                    'depth' => $asset->depth,
                    'open_work_orders' => (int) ($open[$asset->id] ?? 0),
                    'children' => $build((string) $asset->id),
                ];
            }

            return $nodes;
        };

        return $build('');
    }

    /**
     * @return list<array{id: string, code: string, name: string, asset_level: string}>
     */
    public function breadcrumb(CmmsAsset $asset): array
    {
        $ids = array_values(array_filter(explode('/', $asset->path)));
        $found = CmmsAsset::query()->whereIn('id', $ids)->get(['id', 'code', 'name', 'asset_level'])->keyBy('id');
        $crumbs = [];

        foreach ($ids as $id) {
            $item = $found->get($id);

            if ($item !== null) {
                $crumbs[] = ['id' => (string) $item->id, 'code' => (string) $item->code, 'name' => (string) $item->name, 'asset_level' => $item->asset_level->value];
            }
        }

        return $crumbs;
    }

    /**
     * @return list<string> the asset and every asset below it
     */
    public function subtreeIds(CmmsAsset $asset): array
    {
        return CmmsAsset::query()->where('path', 'like', $asset->path.'%')->pluck('id')->map(static fn ($id): string => (string) $id)->all();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CmmsAsset
    {
        return DB::transaction(function () use ($data, $userId): CmmsAsset {
            $parent = isset($data['parent_id']) ? CmmsAsset::query()->findOrFail($data['parent_id']) : null;
            $level = AssetLevel::from((string) $data['asset_level']);
            $this->assertLevelUnderParent($level, $parent);

            $id = (string) Str::uuid7();
            $data['specs'] = $this->specs($data['specs'] ?? null);
            $data['barcode'] = ($data['barcode'] ?? null) ?: null;

            if (! empty($data['meter_type']) && empty($data['meter_unit'])) {
                $data['meter_unit'] = $this->defaultUnit((string) $data['meter_type']);
            }

            return CmmsAsset::query()->create($data + [
                'id' => $id,
                'path' => ($parent->path ?? '/').$id.'/',
                'depth' => ($parent->depth ?? 0) + 1,
                'created_by' => $userId,
            ])->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CmmsAsset
    {
        return DB::transaction(function () use ($id, $data): CmmsAsset {
            $asset = CmmsAsset::query()->findOrFail($id);

            if (isset($data['asset_level']) && $data['asset_level'] !== $asset->asset_level->value) {
                $level = AssetLevel::from((string) $data['asset_level']);
                $this->assertLevelUnderParent($level, $asset->parent_id !== null ? CmmsAsset::query()->find($asset->parent_id) : null);
                $deepestSibling = CmmsAsset::query()->where('parent_id', $asset->id)->get(['asset_level'])->map(static fn (CmmsAsset $child): int => $child->asset_level->rank())->min();

                if ($deepestSibling !== null && $deepestSibling <= $level->rank()) {
                    throw CmmsRuleViolation::because('ASSET_LEVEL_INVALID');
                }
            }

            if (array_key_exists('specs', $data)) {
                $data['specs'] = $this->specs($data['specs']);
            }

            if (array_key_exists('barcode', $data)) {
                $data['barcode'] = $data['barcode'] ?: null;
            }

            unset($data['parent_id'], $data['current_reading'], $data['last_reading_at']);
            $asset->update($data);

            return $asset->refresh();
        });
    }

    public function move(string $id, ?string $parentId): CmmsAsset
    {
        return DB::transaction(function () use ($id, $parentId): CmmsAsset {
            $asset = CmmsAsset::query()->lockForUpdate()->findOrFail($id);
            $parent = $parentId !== null ? CmmsAsset::query()->findOrFail($parentId) : null;

            if ($parent !== null && ($parent->id === $asset->id || str_starts_with($parent->path, $asset->path))) {
                throw CmmsRuleViolation::because('ASSET_MOVE_INTO_DESCENDANT');
            }

            $this->assertLevelUnderParent($asset->asset_level, $parent);

            $oldPath = $asset->path;
            $newPath = ($parent->path ?? '/').$asset->id.'/';
            $shift = (($parent->depth ?? 0) + 1) - $asset->depth;

            CmmsAsset::query()->where('path', 'like', $oldPath.'%')->get()->each(static function (CmmsAsset $row) use ($oldPath, $newPath, $shift): void {
                $row->forceFill(['path' => $newPath.substr($row->path, strlen($oldPath)), 'depth' => $row->depth + $shift])->save();
            });

            $asset->refresh()->forceFill(['parent_id' => $parent?->id])->save();

            return $asset->refresh();
        });
    }

    public function delete(string $id): void
    {
        $asset = CmmsAsset::query()->findOrFail($id);

        if (CmmsAsset::query()->where('parent_id', $asset->id)->exists()) {
            throw CmmsRuleViolation::because('ASSET_HAS_CHILDREN');
        }

        if (CmmsWorkOrder::query()->where('asset_id', $asset->id)->exists()) {
            throw CmmsRuleViolation::because('ASSET_HAS_HISTORY');
        }

        $asset->delete();
    }

    /** Marks the asset as under repair or running again, unless it was decommissioned or put on standby by hand. */
    public function setOperational(CmmsAsset $asset, OperationalStatus $status): void
    {
        if ($asset->operational_status === OperationalStatus::Decommissioned || $asset->operational_status === $status) {
            return;
        }

        $asset->update(['operational_status' => $status]);
    }

    /**
     * @return Collection<int, CmmsAsset>
     */
    public function children(string $id): Collection
    {
        return CmmsAsset::query()->where('parent_id', $id)->withCount('children')->orderBy('code')->get();
    }

    private function assertLevelUnderParent(AssetLevel $level, ?CmmsAsset $parent): void
    {
        if ($parent !== null && $level->rank() <= $parent->asset_level->rank()) {
            throw CmmsRuleViolation::because('ASSET_LEVEL_INVALID', ['level' => $level->value, 'parent_level' => $parent->asset_level->value]);
        }
    }

    /**
     * @return array<string, mixed>|null
     */
    private function specs(mixed $specs): ?array
    {
        if (! is_array($specs)) {
            return null;
        }

        $clean = [];

        foreach ($specs as $key => $value) {
            if (is_string($key) && trim($key) !== '') {
                $clean[trim($key)] = $value;
            }
        }

        return $clean === [] ? null : $clean;
    }

    private function defaultUnit(string $meterType): ?string
    {
        return match ($meterType) {
            'operating_hours' => 'h',
            'cycles' => 'cycles',
            'kilometers' => 'km',
            default => null,
        };
    }
}
