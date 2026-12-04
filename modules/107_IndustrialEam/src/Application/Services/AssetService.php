<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Models\EamAsset;

/**
 * The functional asset hierarchy: plant > department > line > machine > sub-assembly. A child sits strictly below its parent, the hierarchy has no cycle, and
 * an asset with children or open work orders is not deleted. The QR tag of an asset defaults to EAM:<code>.
 */
final class AssetService
{
    public function __construct(private readonly StrategyResolver $strategies, private readonly LookupService $lookups) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EamAsset>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = $this->query()
            ->when(isset($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(isset($filters['criticality_class']), static fn (Builder $query) => $query->where('criticality_class', $filters['criticality_class']))
            ->when(isset($filters['hierarchy_level']), static fn (Builder $query) => $query->where('hierarchy_level', $filters['hierarchy_level']))
            ->when(isset($filters['jurisdiction']), static fn (Builder $query) => $query->where('jurisdiction', $filters['jurisdiction']))
            ->when(isset($filters['parent_asset_id']), static fn (Builder $query) => $query->where('parent_asset_id', $filters['parent_asset_id']))
            ->when(isset($filters['q']) && $filters['q'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['q']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(asset_code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(serial_number) LIKE ?', [$term]));
            })
            ->orderBy('asset_code')
            ->paginate($perPage);

        $this->decorate($page->getCollection());

        return $page;
    }

    /**
     * The whole hierarchy as nested nodes (relation "children" set on every asset), roots first.
     *
     * @return Collection<int, EamAsset>
     */
    public function tree(): Collection
    {
        $all = $this->query()->orderBy('asset_code')->get();
        $this->decorate($all);
        $byParent = $all->groupBy(static fn (EamAsset $asset): string => (string) $asset->parent_asset_id);

        foreach ($all as $asset) {
            $asset->setRelation('children', $byParent->get((string) $asset->id, new Collection));
        }

        $ids = $all->pluck('id')->all();

        return $all->filter(static fn (EamAsset $asset): bool => $asset->parent_asset_id === null || ! in_array($asset->parent_asset_id, $ids, true))->values();
    }

    public function find(string $id): EamAsset
    {
        $asset = $this->query()->findOrFail($id);
        $this->decorate(new Collection([$asset]));

        return $asset;
    }

    /**
     * The asset behind a scanned QR tag (the stored tag, the "EAM:" payload or the plain asset code).
     */
    public function findByQr(string $tag): EamAsset
    {
        $tag = trim($tag);
        $asset = $this->query()->where(static fn (Builder $query) => $query->where('asset_tag_qr', $tag)->orWhereRaw('LOWER(asset_code) = ?', [mb_strtolower($tag)]))->first();

        if (! $asset instanceof EamAsset) {
            throw EamRuleViolation::because('asset_not_found', ['tag' => $tag], 404);
        }

        $this->decorate(new Collection([$asset]));

        return $asset;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): EamAsset
    {
        $this->assertPlacement(HierarchyLevel::from((string) ($data['hierarchy_level'] ?? HierarchyLevel::Machine->value)), $data['parent_asset_id'] ?? null, null);

        $asset = EamAsset::query()->create([
            'parent_asset_id' => $data['parent_asset_id'] ?? null,
            'hierarchy_level' => $data['hierarchy_level'] ?? HierarchyLevel::Machine->value,
            'work_center_id' => $data['work_center_id'] ?? null,
            'fixed_asset_id' => $data['fixed_asset_id'] ?? null,
            'asset_code' => $data['asset_code'],
            'asset_tag_qr' => $data['asset_tag_qr'] ?? 'EAM:'.$data['asset_code'],
            'name' => $data['name'],
            'manufacturer' => $data['manufacturer'] ?? null,
            'model' => $data['model'] ?? null,
            'serial_number' => $data['serial_number'] ?? null,
            'commissioning_date' => $data['commissioning_date'] ?? null,
            'status' => $data['status'] ?? AssetStatus::Operational->value,
            'criticality_class' => $data['criticality_class'] ?? 'C_Standard',
            'jurisdiction' => $data['jurisdiction'] ?? $this->strategies->defaultJurisdiction()->value,
            'equipment_class' => $data['equipment_class'] ?? null,
            'running_hours_counter' => $data['running_hours_counter'] ?? 0,
            'cycles_stroke_counter' => $data['cycles_stroke_counter'] ?? 0,
            'replacement_value' => $data['replacement_value'] ?? 0,
            'tax_credit_program' => $data['tax_credit_program'] ?? 'none',
            'sworn_appraisal_reference' => $data['sworn_appraisal_reference'] ?? null,
            'sworn_appraisal_date' => $data['sworn_appraisal_date'] ?? null,
            'responsible_user_id' => $data['responsible_user_id'] ?? null,
            'created_by' => $userId,
        ]);

        return $this->find((string) $asset->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): EamAsset
    {
        $asset = EamAsset::query()->findOrFail($id);
        $level = HierarchyLevel::from((string) ($data['hierarchy_level'] ?? $asset->hierarchy_level->value));
        $parentId = array_key_exists('parent_asset_id', $data) ? $data['parent_asset_id'] : $asset->parent_asset_id;

        if (array_key_exists('parent_asset_id', $data) || array_key_exists('hierarchy_level', $data)) {
            $this->assertPlacement($level, $parentId, $asset);
        }

        $fillable = [
            'parent_asset_id', 'hierarchy_level', 'work_center_id', 'fixed_asset_id', 'asset_code', 'asset_tag_qr', 'name', 'manufacturer', 'model', 'serial_number',
            'commissioning_date', 'status', 'criticality_class', 'jurisdiction', 'equipment_class', 'replacement_value', 'tax_credit_program',
            'sworn_appraisal_reference', 'sworn_appraisal_date', 'responsible_user_id',
        ];

        $asset->fill(array_intersect_key($data, array_flip($fillable)) + ['updated_by' => $userId])->save();

        return $this->find($id);
    }

    public function delete(string $id): void
    {
        $asset = EamAsset::query()->findOrFail($id);

        if ($asset->children()->exists()) {
            throw EamRuleViolation::because('asset_has_children');
        }

        $open = array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => ! $status->isFinal()));

        if ($asset->workOrders()->whereIn('status', $open)->exists()) {
            throw EamRuleViolation::because('asset_has_open_work_orders');
        }

        $asset->delete();
    }

    /**
     * @return Builder<EamAsset>
     */
    private function query(): Builder
    {
        $open = array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isOpen()));

        return EamAsset::query()
            ->withCount(['children', 'workOrders as open_work_orders' => static fn (Builder $query) => $query->whereIn('status', $open)]);
    }

    /**
     * Adds the names of the linked work centers (read from the planning master data) to the assets.
     *
     * @param  Collection<int, EamAsset>  $assets
     */
    private function decorate(Collection $assets): void
    {
        $names = $this->lookups->workCenterNames($assets->pluck('work_center_id')->filter()->map(static fn (mixed $id): string => (string) $id)->all());

        foreach ($assets as $asset) {
            $asset->setAttribute('work_center_name', $asset->work_center_id !== null ? ($names[$asset->work_center_id] ?? null) : null);
        }
    }

    /**
     * A child sits strictly below its parent and the parent is not one of its own descendants.
     */
    private function assertPlacement(HierarchyLevel $level, mixed $parentId, ?EamAsset $self): void
    {
        if ($parentId === null) {
            return;
        }

        $parent = EamAsset::query()->find((string) $parentId);

        if (! $parent instanceof EamAsset) {
            throw EamRuleViolation::because('parent_not_found', [], 404);
        }

        if ($parent->hierarchy_level->depth() >= $level->depth()) {
            throw EamRuleViolation::because('parent_level_invalid', ['parent_level' => $parent->hierarchy_level->value, 'level' => $level->value]);
        }

        for ($cursor = $parent, $guard = 0; $cursor !== null && $guard < 20; $guard++) {
            if ($self !== null && (string) $cursor->id === (string) $self->id) {
                throw EamRuleViolation::because('parent_cycle');
            }

            $cursor = $cursor->parent_asset_id !== null ? EamAsset::query()->find($cursor->parent_asset_id) : null;
        }
    }
}
