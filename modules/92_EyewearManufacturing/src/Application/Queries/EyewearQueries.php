<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Model;
use Modules\EyewearManufacturing\Application\Services\ContactLabel;
use Modules\EyewearManufacturing\Domain\Enums\BagItemStatus;
use Modules\EyewearManufacturing\Domain\Enums\BagStatus;
use Modules\EyewearManufacturing\Domain\Enums\BomComponentType;
use Modules\EyewearManufacturing\Domain\Enums\ComplianceFramework;
use Modules\EyewearManufacturing\Domain\Enums\FrameMaterial;
use Modules\EyewearManufacturing\Domain\Enums\GalvanicFinish;
use Modules\EyewearManufacturing\Domain\Enums\LensType;
use Modules\EyewearManufacturing\Domain\Enums\LotStatus;
use Modules\EyewearManufacturing\Domain\Enums\PopDisplayType;
use Modules\EyewearManufacturing\Domain\Enums\ProductionStage;
use Modules\EyewearManufacturing\Domain\Enums\RegulatoryClass;
use Modules\EyewearManufacturing\Domain\Enums\StageStatus;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\BomExplosionCalculator;
use Modules\EyewearManufacturing\Models\BomRule;
use Modules\EyewearManufacturing\Models\Caliber;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\Colorway;
use Modules\EyewearManufacturing\Models\ComplianceRecord;
use Modules\EyewearManufacturing\Models\LotStage;
use Modules\EyewearManufacturing\Models\PopDisplayRule;
use Modules\EyewearManufacturing\Models\ProductionLot;
use Modules\EyewearManufacturing\Models\SampleBag;
use Modules\EyewearManufacturing\Models\SampleBagItem;
use Modules\EyewearManufacturing\Models\StageTransfer;
use Modules\EyewearManufacturing\Models\TradeOrder;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * Read models of the module: the lists, the details, the colorway x caliber bill of materials matrix, the work in progress of the
 * subcontractors, the dashboard figures and the catalogue codes of the screens.
 *
 * @phpstan-type Filters array<string, mixed>
 */
final class EyewearQueries
{
    public function __construct(private readonly BomExplosionCalculator $bom) {}

    /**
     * @param  Filters  $filters  search, regulatory_class, material, is_active
     * @return LengthAwarePaginator<int, CollectionModel>
     */
    public function models(array $filters, int $perPage): LengthAwarePaginator
    {
        return CollectionModel::query()->withCount(['calibers', 'colorways', 'variants'])
            ->when($filters['regulatory_class'] ?? null, static fn (Builder $q, string $v) => $q->where('regulatory_class', $v))
            ->when($filters['material'] ?? null, static fn (Builder $q, string $v) => $q->where('material', $v))
            ->when(isset($filters['is_active']) && $filters['is_active'] !== '', static fn (Builder $q) => $q->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['code', 'name', 'brand', 'collection'], $v))
            ->orderBy('brand')->orderBy('name')->paginate($perPage);
    }

    /**
     * @throws EyewearException model_not_found
     */
    public function model(string $id): CollectionModel
    {
        return CollectionModel::query()->with(['calibers', 'colorways'])->withCount('variants')->find($id) ?? throw EyewearException::because('model_not_found', [], 404);
    }

    /**
     * @param  Filters  $filters  model_id, colorway_id, caliber_id, lens_type, availability, search
     * @return LengthAwarePaginator<int, Variant>
     */
    public function variants(array $filters, int $perPage): LengthAwarePaginator
    {
        $threshold = (int) config('eyewear.ready_to_ship_threshold');

        return Variant::query()->with(['colorway', 'caliber'])
            ->when($filters['model_id'] ?? null, static fn (Builder $q, string $v) => $q->where('model_id', $v))
            ->when($filters['colorway_id'] ?? null, static fn (Builder $q, string $v) => $q->where('colorway_id', $v))
            ->when($filters['caliber_id'] ?? null, static fn (Builder $q, string $v) => $q->where('caliber_id', $v))
            ->when($filters['lens_type'] ?? null, static fn (Builder $q, string $v) => $q->where('lens_type', $v))
            ->when(($filters['availability'] ?? null) === 'READY_TO_SHIP', static fn (Builder $q) => $q->where('stock_on_hand', '>=', $threshold))
            ->when(($filters['availability'] ?? null) === 'IN_PRODUCTION', static fn (Builder $q) => $q->where('stock_on_hand', '<', $threshold)->whereNotNull('next_lot_eta'))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['sku', 'ean13', 'hangtag_barcode'], $v))
            ->orderBy('sku')->paginate($perPage);
    }

    /**
     * @return Collection<int, BomRule>
     *
     * @throws EyewearException model_not_found
     */
    public function bomRules(string $modelId): Collection
    {
        $this->model($modelId);

        return BomRule::query()->where('model_id', $modelId)->orderBy('component_type')->orderBy('component_code')->get();
    }

    /**
     * The colorway x caliber matrix of the bill of materials: for every combination the components that apply to it.
     *
     * @return array{colorways: list<array<string, mixed>>, calibers: list<array<string, mixed>>, cells: list<array<string, mixed>>}
     *
     * @throws EyewearException model_not_found
     */
    public function bomMatrix(string $modelId): array
    {
        $this->model($modelId);
        $colorways = Colorway::query()->where('model_id', $modelId)->orderBy('code')->get();
        $calibers = Caliber::query()->where('model_id', $modelId)->orderBy('lens_width')->orderBy('bridge')->get();
        $rules = BomRule::query()->where('model_id', $modelId)->get()->map(static fn (BomRule $rule): array => [
            'id' => (string) $rule->id,
            'colorway_id' => $rule->colorway_id,
            'caliber_id' => $rule->caliber_id,
            'component_type' => $rule->component_type->value,
            'component_code' => $rule->component_code,
            'description' => $rule->description,
            'thickness_mm' => $rule->thickness_mm,
            'quantity_per_unit' => $rule->quantity_per_unit,
            'yield_factor' => $rule->yield_factor,
            'unit' => $rule->unit,
            'galvanic_finish' => $rule->galvanic_finish,
            'stock_on_hand' => $rule->stock_on_hand,
        ])->all();
        $cells = [];

        foreach ($colorways as $colorway) {
            foreach ($calibers as $caliber) {
                $cells[] = [
                    'colorway_id' => (string) $colorway->id,
                    'caliber_id' => (string) $caliber->id,
                    'components' => array_map(static fn (array $rule): array => [
                        'rule_id' => $rule['id'],
                        'component_type' => $rule['component_type'],
                        'component_code' => $rule['component_code'],
                        'thickness_mm' => $rule['thickness_mm'],
                        'yield_factor' => $rule['yield_factor'],
                        'galvanic_finish' => $rule['galvanic_finish'],
                        'mapped' => $rule['colorway_id'] !== null || $rule['caliber_id'] !== null,
                    ], $this->bom->applicable($rules, (string) $colorway->id, (string) $caliber->id)),
                ];
            }
        }

        return [
            'colorways' => $colorways->map(static fn (Colorway $colorway): array => ['id' => (string) $colorway->id, 'code' => $colorway->code, 'name' => $colorway->name])->all(),
            'calibers' => $calibers->map(static fn (Caliber $caliber): array => ['id' => (string) $caliber->id, 'label' => $caliber->label])->all(),
            'cells' => $cells,
        ];
    }

    /**
     * @param  Filters  $filters  status, model_id, search
     * @return LengthAwarePaginator<int, ProductionLot>
     */
    public function lots(array $filters, int $perPage): LengthAwarePaginator
    {
        return ProductionLot::query()->with(['model', 'colorway', 'caliber', 'stages.subcontractor'])
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->when($filters['model_id'] ?? null, static fn (Builder $q, string $v) => $q->where('model_id', $v))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['reference'], $v))
            ->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @throws EyewearException lot_not_found
     */
    public function lot(string $id): ProductionLot
    {
        return ProductionLot::query()->with(['model', 'colorway', 'caliber', 'stages.subcontractor', 'transfers.fromContact', 'transfers.toContact'])->find($id) ?? throw EyewearException::because('lot_not_found', [], 404);
    }

    /**
     * @throws EyewearException transfer_not_found
     */
    public function transfer(string $id): StageTransfer
    {
        return StageTransfer::query()->find($id) ?? throw EyewearException::because('transfer_not_found', [], 404);
    }

    /**
     * Work in progress at every external workshop: the open stages with their pieces.
     *
     * @return list<array<string, mixed>>
     */
    public function workInProgress(): array
    {
        $rows = LotStage::query()->with(['lot', 'subcontractor'])->where('status', StageStatus::IN_PROGRESS->value)->get();

        return $rows->groupBy(static fn (LotStage $stage): string => (string) $stage->subcontractor_contact_id)->map(static fn ($stages, string $contactId): array => [
            'subcontractor_id' => $contactId === '' ? null : $contactId,
            'subcontractor_name' => ContactLabel::of($stages->first()?->subcontractor),
            'pieces' => (int) $stages->sum('quantity_in'),
            'stages' => $stages->map(static fn (LotStage $stage): array => ['lot_id' => (string) $stage->lot_id, 'lot_reference' => $stage->lot?->reference, 'stage' => $stage->stage->value, 'quantity' => $stage->quantity_in, 'expected_end' => $stage->expected_end?->toDateString()])->values()->all(),
        ])->values()->all();
    }

    /**
     * @param  Filters  $filters  status, campaign, search
     * @return LengthAwarePaginator<int, SampleBag>
     */
    public function bags(array $filters, int $perPage): LengthAwarePaginator
    {
        return SampleBag::query()->withCount(['items', 'items as open_items_count' => static fn (Builder $q) => $q->where('status', BagItemStatus::IN_CONSIGNMENT->value)])
            ->when($filters['status'] ?? null, static fn (Builder $q, string $v) => $q->where('status', $v))
            ->when($filters['campaign'] ?? null, static fn (Builder $q, string $v) => $q->where('campaign', $v))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['reference', 'agent_name'], $v))
            ->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @throws EyewearException bag_not_found
     */
    public function bag(string $id): SampleBag
    {
        return SampleBag::query()->with(['items' => static fn ($q) => $q->orderBy('tray_number')->orderBy('barcode'), 'items.variant'])->find($id) ?? throw EyewearException::because('bag_not_found', [], 404);
    }

    /**
     * @param  Filters  $filters  campaign, search
     * @return LengthAwarePaginator<int, TradeOrder>
     */
    public function orders(array $filters, int $perPage): LengthAwarePaginator
    {
        return TradeOrder::query()->with('customer')->withCount('lines')
            ->when($filters['campaign'] ?? null, static fn (Builder $q, string $v) => $q->where('campaign', $v))
            ->when($filters['search'] ?? null, fn (Builder $q, string $v) => $this->like($q, ['reference'], $v))
            ->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @throws EyewearException order_not_found
     */
    public function order(string $id): TradeOrder
    {
        return TradeOrder::query()->with(['customer', 'lines.variant'])->find($id) ?? throw EyewearException::because('order_not_found', [], 404);
    }

    /**
     * @return Collection<int, PopDisplayRule>
     */
    public function popRules(): Collection
    {
        return PopDisplayRule::query()->orderBy('min_quantity')->orderBy('code')->get();
    }

    /**
     * @param  Filters  $filters  model_id, framework
     * @return Collection<int, ComplianceRecord>
     */
    public function compliance(array $filters): Collection
    {
        return ComplianceRecord::query()->with('model')
            ->when($filters['model_id'] ?? null, static fn (Builder $q, string $v) => $q->where('model_id', $v))
            ->when($filters['framework'] ?? null, static fn (Builder $q, string $v) => $q->where('framework', $v))
            ->orderByDesc('issued_on')->orderByDesc('created_at')->get();
    }

    /**
     * @throws EyewearException compliance_not_found
     */
    public function complianceRecord(string $id): ComplianceRecord
    {
        return ComplianceRecord::query()->with('model')->find($id) ?? throw EyewearException::because('compliance_not_found', [], 404);
    }

    /**
     * @return array<string, mixed>
     */
    public function stats(): array
    {
        $threshold = (int) config('eyewear.ready_to_ship_threshold');
        $alert = (float) config('eyewear.scrap_variance_alert_points');
        $overScrap = LotStage::query()->where('status', StageStatus::DONE->value)->get()->filter(static fn (LotStage $stage): bool => (float) $stage->scrap_percent - (float) $stage->expected_scrap_percent > $alert)->count();

        return [
            'models' => CollectionModel::query()->where('is_active', true)->count(),
            'variants' => Variant::query()->where('is_active', true)->count(),
            'ready_variants' => Variant::query()->where('is_active', true)->where('stock_on_hand', '>=', $threshold)->count(),
            'in_production_variants' => Variant::query()->where('is_active', true)->where('stock_on_hand', '<', $threshold)->whereNotNull('next_lot_eta')->count(),
            'open_lots' => ProductionLot::query()->where('status', LotStatus::IN_PRODUCTION->value)->count(),
            'pieces_in_progress' => (int) LotStage::query()->where('status', StageStatus::IN_PROGRESS->value)->sum('quantity_in'),
            'over_scrap_stages' => $overScrap,
            'open_bags' => SampleBag::query()->where('status', BagStatus::OPEN->value)->count(),
            'frames_in_consignment' => SampleBagItem::query()->where('status', BagItemStatus::IN_CONSIGNMENT->value)->count(),
            'orders' => TradeOrder::query()->count(),
            'compliance_records' => ComplianceRecord::query()->count(),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function reference(): array
    {
        return [
            'regulatory_classes' => RegulatoryClass::values(),
            'materials' => FrameMaterial::values(),
            'lens_types' => array_map(static fn (LensType $lens): array => ['code' => $lens->value, 'filter_category' => $lens->filterCategory()], LensType::cases()),
            'bom_component_types' => BomComponentType::values(),
            'galvanic_finishes' => GalvanicFinish::values(),
            'stages' => array_map(static fn (ProductionStage $stage): array => ['code' => $stage->value, 'order' => $stage->order(), 'expected_scrap_percent' => $stage->expectedScrapPercent(), 'days' => $stage->days()], ProductionStage::cases()),
            'bag_item_statuses' => BagItemStatus::values(),
            'pop_display_types' => PopDisplayType::values(),
            'frameworks' => ComplianceFramework::values(),
            'campaigns' => (array) config('eyewear.campaigns'),
            'origins' => (array) config('eyewear.origins'),
            'filter_categories' => (array) config('eyewear.filter_categories'),
            'leaflet_locales' => (array) config('eyewear.leaflet_locales'),
            'laser_templates' => ['left' => config('eyewear.laser_template_left'), 'right' => config('eyewear.laser_template_right')],
            'scrap_variance_alert_points' => (float) config('eyewear.scrap_variance_alert_points'),
        ];
    }

    /**
     * @template TModel of Model
     *
     * @param  Builder<TModel>  $query
     * @param  list<string>  $columns
     * @return Builder<TModel>
     */
    private function like(Builder $query, array $columns, string $term): Builder
    {
        $like = '%'.strtolower($term).'%';

        return $query->where(static function (Builder $inner) use ($columns, $like): void {
            foreach ($columns as $column) {
                $inner->orWhereRaw('LOWER('.$column.') LIKE ?', [$like]);
            }
        });
    }
}
