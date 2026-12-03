<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\AssetMeterReading;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Services\AssetLifecycleService;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;
use Modules\QualityMaintenance\Services\Views\PlantAssetView;

/**
 * Plant view of the fixed assets: criticality, operational status, position in the plant tree (site, line, machine, sub-assembly via parent_asset_id),
 * running hours and cycles (also written as meter readings of the asset module, which drive the meter based maintenance plans), spare parts and history.
 * An asset without profile is reported with the defaults: criticality medium, operational, machine.
 */
final readonly class PlantAssetService
{
    use ScopedToTenant;

    private const array ProfileDefaults = ['criticality' => 'medium', 'operational_status' => 'operational', 'node_type' => 'machine'];

    public function __construct(
        private MaintenanceManagementService $maintenance,
        private MaintenancePlanService $plans,
        private WorkOrderService $workOrders,
        private PlantStatusService $plantStatus,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, PlantAssetView>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = $this->query($filters)->paginate($perPage);

        return $page->setCollection($this->views($page->getCollection()));
    }

    /**
     * The matching assets (at most 2000) nested by parent: an asset whose parent is not in the result is a root.
     *
     * @param  array<string, mixed>  $filters
     * @return list<PlantAssetView>
     */
    public function tree(array $filters): array
    {
        $views = $this->views($this->query($filters)->limit(2000)->get())->keyBy(static fn (PlantAssetView $view): string => (string) $view->asset->id);
        $roots = [];

        foreach ($views as $view) {
            $parent = $view->asset->parent_asset_id;

            if ($parent !== null && $views->has($parent)) {
                $views->get($parent)->children[] = $view;
            } else {
                $roots[] = $view;
            }
        }

        return $roots;
    }

    public function profile(string $assetId): PlantAssetView
    {
        $asset = FixedAsset::query()->findOrFail($assetId);

        return $this->views(new Collection([$asset]))->first();
    }

    /**
     * Creates or changes the plant profile of an asset.
     *
     * @param  array<string, mixed>  $data
     */
    public function saveProfile(string $assetId, array $data): PlantAssetView
    {
        return DB::transaction(function () use ($assetId, $data): PlantAssetView {
            $asset = FixedAsset::query()->findOrFail($assetId);
            $profile = $this->plantStatus->ensureProfile((string) $asset->id);
            $profile->update(array_intersect_key($data, array_flip([
                'criticality', 'operational_status', 'node_type', 'manufacturer', 'model', 'operating_hours', 'cycle_count', 'hours_meter_code', 'spare_parts', 'technical_specs',
            ])));

            return $this->views(new Collection([$asset]))->first();
        });
    }

    /**
     * Updates the running hours and/or the cycle count (never downwards) and writes the matching meter readings of the asset module.
     *
     * @param  array<string, mixed>  $data
     */
    public function recordMeter(string $assetId, array $data, ?string $actorId): PlantAssetView
    {
        return DB::transaction(function () use ($assetId, $data, $actorId): PlantAssetView {
            $asset = FixedAsset::query()->findOrFail($assetId);
            $profile = $this->plantStatus->ensureProfile((string) $asset->id);
            $readAt = isset($data['read_at']) ? (string) $data['read_at'] : null;
            $notes = isset($data['notes']) ? (string) $data['notes'] : null;
            $changes = [];

            if (isset($data['operating_hours'])) {
                if ((float) $data['operating_hours'] < (float) $profile->operating_hours) {
                    throw $this->dictionary->invalid('operating_hours', 'meter_lower', ['current' => (float) $profile->operating_hours]);
                }

                $this->maintenance->recordMeterReading($asset, (string) $profile->hours_meter_code, $data['operating_hours'], $readAt, $notes, $actorId);
                $changes['operating_hours'] = $data['operating_hours'];
            }

            if (isset($data['cycle_count'])) {
                if ((int) $data['cycle_count'] < (int) $profile->cycle_count) {
                    throw $this->dictionary->invalid('cycle_count', 'meter_lower', ['current' => (int) $profile->cycle_count]);
                }

                $this->maintenance->recordMeterReading($asset, PlantAssetProfile::CyclesMeterCode, $data['cycle_count'], $readAt, $notes, $actorId);
                $changes['cycle_count'] = (int) $data['cycle_count'];
            }

            $profile->update($changes);

            return $this->views(new Collection([$asset]))->first();
        });
    }

    /**
     * Maintenance history of an asset: plans, latest work orders, meter readings, condition readings and the reliability summary of the asset module.
     *
     * @return array{asset: PlantAssetView, plans: Collection<int, mixed>, work_orders: Collection<int, mixed>, meter_readings: Collection<int, AssetMeterReading>, condition_readings: Collection<int, ConditionReading>, summary: array<string, mixed>}
     */
    public function history(string $assetId): array
    {
        $asset = FixedAsset::query()->findOrFail($assetId);

        return [
            'asset' => $this->views(new Collection([$asset]))->first(),
            'plans' => MaintenancePlan::query()->where('asset_id', $asset->id)->orderBy('plan_code')->get()->map(fn (MaintenancePlan $plan) => $this->plans->view($plan)),
            'work_orders' => $this->workOrders->paginate(['asset_id' => $asset->id], 50)->getCollection(),
            'meter_readings' => AssetMeterReading::query()->where('asset_id', $asset->id)->orderByDesc('read_at')->limit(100)->get(),
            'condition_readings' => ConditionReading::query()->where('asset_id', $asset->id)->orderByDesc('read_at')->limit(100)->get(),
            'summary' => $this->maintenance->maintenanceSummary($asset),
        ];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<FixedAsset>
     */
    private function query(array $filters): Builder
    {
        $query = FixedAsset::query()->select(['id', 'asset_number', 'name', 'serial_number', 'parent_asset_id', 'status', 'location_id', 'specifications']);

        if (empty($filters['include_closed'])) {
            $query->whereNotIn('status', AssetLifecycleService::ClosedStatuses);
        }

        foreach (self::ProfileDefaults as $column => $default) {
            $value = $filters[$column === 'operational_status' ? 'status' : $column] ?? null;

            if ($value !== null && $value !== '') {
                $matching = PlantAssetProfile::query()->select('asset_id')->where($column, $value);
                $query->where(static function ($inner) use ($matching, $value, $default): void {
                    $inner->whereIn('id', $matching);

                    if ($value === $default) {
                        $inner->orWhereNotIn('id', PlantAssetProfile::query()->select('asset_id'));
                    }
                });
            }
        }

        if (! empty($filters['parent_asset_id'])) {
            $query->where('parent_asset_id', $filters['parent_asset_id']);
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(asset_number) LIKE ?', [$term])->orWhereRaw('LOWER(serial_number) LIKE ?', [$term]));
        }

        return $query->orderBy('name');
    }

    /**
     * @param  Collection<int, FixedAsset>  $assets
     * @return Collection<int, PlantAssetView>
     */
    private function views(Collection $assets): Collection
    {
        $ids = $assets->pluck('id');
        $profiles = PlantAssetProfile::query()->whereIn('asset_id', $ids)->get()->keyBy('asset_id');
        $open = MaintenanceWorkOrder::query()->whereIn('asset_id', $ids)->whereIn('status', MaintenanceManagementService::OpenStatuses)
            ->selectRaw('asset_id, COUNT(*) as total')->groupBy('asset_id')->pluck('total', 'asset_id');

        return $assets->map(static fn (FixedAsset $asset): PlantAssetView => new PlantAssetView($asset, $profiles->get($asset->id), (int) ($open->get($asset->id) ?? 0)))->values();
    }
}
