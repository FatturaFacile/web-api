<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\EyewearManufacturing\Domain\Enums\RegulatoryClass;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\ValueObjects\CaliberLabel;
use Modules\EyewearManufacturing\Models\BomRule;
use Modules\EyewearManufacturing\Models\Caliber;
use Modules\EyewearManufacturing\Models\CollectionModel;
use Modules\EyewearManufacturing\Models\Colorway;
use Modules\EyewearManufacturing\Models\PopDisplayRule;
use Modules\EyewearManufacturing\Models\ProductionLot;
use Modules\EyewearManufacturing\Models\Variant;

/**
 * Master data of the vertical: collection models with their regulatory data, the caliber grid, the colorways, the parametric bill of
 * materials rules, the POP display rules and the stock / price of a variant. References between records are checked here, the format
 * of the fields by the form requests.
 */
final class CatalogHandler
{
    /**
     * @param  array<string, mixed>  $data  validated request data
     *
     * @throws EyewearException model_not_found, model_code_taken
     */
    public function saveModel(array $data, ?string $id, ?string $userId): CollectionModel
    {
        $model = $id === null ? new CollectionModel : $this->model($id);
        $code = strtoupper(trim((string) $data['code']));

        if (CollectionModel::query()->where('code', $code)->when($id !== null, static fn ($query) => $query->whereKeyNot($id))->exists()) {
            throw EyewearException::because('model_code_taken', ['code' => $code]);
        }

        $class = RegulatoryClass::from((string) $data['regulatory_class']);
        $model->fill([
            'code' => $code,
            'name' => (string) $data['name'],
            'brand' => (string) $data['brand'],
            'collection' => $data['collection'] ?? null,
            'regulatory_class' => $class->value,
            'material' => (string) $data['material'],
            'basic_udi_di' => $data['basic_udi_di'] ?? null,
            'eudamed_reference' => $data['eudamed_reference'] ?? null,
            'iso_standard' => ($data['iso_standard'] ?? null) ?: $class->standard(),
            'country_of_origin' => (string) ($data['country_of_origin'] ?? 'MADE_IN_ITALY'),
            'laser_template_left' => $data['laser_template_left'] ?? null,
            'laser_template_right' => $data['laser_template_right'] ?? null,
            'product_id' => $data['product_id'] ?? null,
            'is_active' => (bool) ($data['is_active'] ?? true),
            'notes' => $data['notes'] ?? null,
        ]);

        if ($id === null) {
            $model->created_by = $userId;
        }

        $model->save();

        return $model->refresh();
    }

    /**
     * @throws EyewearException model_not_found, model_in_use
     */
    public function deleteModel(string $id): void
    {
        $model = $this->model($id);

        if (ProductionLot::query()->where('model_id', $id)->exists()) {
            throw EyewearException::because('model_in_use');
        }

        DB::transaction(function () use ($model): void {
            foreach ([Variant::class, BomRule::class, Caliber::class, Colorway::class] as $child) {
                $child::query()->where('model_id', $model->id)->each(static fn ($row) => $row->delete());
            }

            $model->delete();
        });
    }

    /**
     * @param  array<string, mixed>  $data  label (52□18-145) or lens_width, bridge and temple_length
     *
     * @throws EyewearException model_not_found, caliber_invalid, caliber_out_of_range, caliber_exists
     */
    public function addCaliber(string $modelId, array $data): Caliber
    {
        $this->model($modelId);
        $label = isset($data['label']) && $data['label'] !== ''
            ? CaliberLabel::parse((string) $data['label'])
            : new CaliberLabel((int) ($data['lens_width'] ?? 0), (int) ($data['bridge'] ?? 0), (int) ($data['temple_length'] ?? 0));

        if (Caliber::query()->where('model_id', $modelId)->where('lens_width', $label->lensWidth)->where('bridge', $label->bridge)->where('temple_length', $label->templeLength)->exists()) {
            throw EyewearException::because('caliber_exists', ['label' => $label->label()]);
        }

        $caliber = new Caliber([
            'model_id' => $modelId,
            'lens_width' => $label->lensWidth,
            'bridge' => $label->bridge,
            'temple_length' => $label->templeLength,
            'base_curve' => $data['base_curve'] ?? null,
            'label' => $label->label(),
        ]);
        $caliber->save();

        return $caliber->refresh();
    }

    /**
     * @throws EyewearException caliber_not_found, caliber_in_use
     */
    public function deleteCaliber(string $id): void
    {
        $caliber = Caliber::query()->find($id) ?? throw EyewearException::because('caliber_not_found', [], 404);

        if (Variant::query()->where('caliber_id', $id)->exists() || ProductionLot::query()->where('caliber_id', $id)->exists()) {
            throw EyewearException::because('caliber_in_use');
        }

        BomRule::query()->where('caliber_id', $id)->each(static fn (BomRule $rule) => $rule->delete());
        $caliber->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws EyewearException model_not_found, colorway_not_found, colorway_code_taken
     */
    public function saveColorway(?string $modelId, array $data, ?string $id): Colorway
    {
        $colorway = $id === null ? new Colorway : (Colorway::query()->find($id) ?? throw EyewearException::because('colorway_not_found', [], 404));
        $modelId = $id === null ? (string) $modelId : (string) $colorway->model_id;
        $this->model($modelId);
        $code = strtoupper(trim((string) $data['code']));

        if (Colorway::query()->where('model_id', $modelId)->where('code', $code)->when($id !== null, static fn ($query) => $query->whereKeyNot($id))->exists()) {
            throw EyewearException::because('colorway_code_taken', ['code' => $code]);
        }

        $colorway->fill([
            'model_id' => $modelId,
            'code' => $code,
            'name' => (string) $data['name'],
            'front_color' => $data['front_color'] ?? null,
            'temple_color' => $data['temple_color'] ?? null,
            'front_image_url' => $data['front_image_url'] ?? null,
            'three_quarter_image_url' => $data['three_quarter_image_url'] ?? null,
            'is_active' => (bool) ($data['is_active'] ?? true),
        ]);
        $colorway->save();

        return $colorway->refresh();
    }

    /**
     * @throws EyewearException colorway_not_found, colorway_in_use
     */
    public function deleteColorway(string $id): void
    {
        $colorway = Colorway::query()->find($id) ?? throw EyewearException::because('colorway_not_found', [], 404);

        if (Variant::query()->where('colorway_id', $id)->exists() || ProductionLot::query()->where('colorway_id', $id)->exists()) {
            throw EyewearException::because('colorway_in_use');
        }

        BomRule::query()->where('colorway_id', $id)->each(static fn (BomRule $rule) => $rule->delete());
        $colorway->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws EyewearException model_not_found, bom_rule_not_found, colorway_not_found, caliber_not_found
     */
    public function saveBomRule(?string $modelId, array $data, ?string $id): BomRule
    {
        $rule = $id === null ? new BomRule : (BomRule::query()->find($id) ?? throw EyewearException::because('bom_rule_not_found', [], 404));
        $modelId = $id === null ? (string) $modelId : (string) $rule->model_id;
        $this->model($modelId);

        if (! empty($data['colorway_id']) && ! Colorway::query()->where('model_id', $modelId)->whereKey($data['colorway_id'])->exists()) {
            throw EyewearException::because('colorway_not_found', [], 404);
        }

        if (! empty($data['caliber_id']) && ! Caliber::query()->where('model_id', $modelId)->whereKey($data['caliber_id'])->exists()) {
            throw EyewearException::because('caliber_not_found', [], 404);
        }

        $rule->fill([
            'model_id' => $modelId,
            'colorway_id' => $data['colorway_id'] ?? null,
            'caliber_id' => $data['caliber_id'] ?? null,
            'component_type' => (string) $data['component_type'],
            'component_code' => (string) $data['component_code'],
            'description' => $data['description'] ?? null,
            'product_id' => $data['product_id'] ?? null,
            'thickness_mm' => $data['thickness_mm'] ?? null,
            'quantity_per_unit' => (float) ($data['quantity_per_unit'] ?? 1),
            'yield_factor' => (float) ($data['yield_factor'] ?? 1),
            'unit' => (string) ($data['unit'] ?? 'PCS'),
            'galvanic_finish' => $data['galvanic_finish'] ?? null,
            'surface_treatment_ref' => $data['surface_treatment_ref'] ?? null,
            'stock_on_hand' => $data['stock_on_hand'] ?? null,
        ]);
        $rule->save();

        return $rule->refresh();
    }

    /**
     * @throws EyewearException bom_rule_not_found
     */
    public function deleteBomRule(string $id): void
    {
        (BomRule::query()->find($id) ?? throw EyewearException::because('bom_rule_not_found', [], 404))->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws EyewearException pop_rule_not_found, pop_rule_global, pop_rule_code_taken
     */
    public function savePopRule(array $data, ?string $id): PopDisplayRule
    {
        $rule = $id === null ? new PopDisplayRule : (PopDisplayRule::query()->find($id) ?? throw EyewearException::because('pop_rule_not_found', [], 404));

        if ($id !== null && $rule->tenant_id === null) {
            throw EyewearException::because('pop_rule_global');
        }

        $code = strtoupper(trim((string) $data['code']));

        if (PopDisplayRule::query()->where('code', $code)->where('tenant_id', app(TenantContext::class)->getTenantId())->when($id !== null, static fn ($query) => $query->whereKeyNot($id))->exists()) {
            throw EyewearException::because('pop_rule_code_taken', ['code' => $code]);
        }

        $rule->fill([
            'code' => $code,
            'display_type' => (string) $data['display_type'],
            'min_quantity' => (int) ($data['min_quantity'] ?? 0),
            'min_amount' => $data['min_amount'] ?? null,
            'min_distinct_models' => $data['min_distinct_models'] ?? null,
            'free_units' => (int) ($data['free_units'] ?? 1),
            'product_id' => $data['product_id'] ?? null,
            'is_active' => (bool) ($data['is_active'] ?? true),
        ]);
        $rule->save();

        return $rule->refresh();
    }

    /**
     * @throws EyewearException pop_rule_not_found, pop_rule_global
     */
    public function deletePopRule(string $id): void
    {
        $rule = PopDisplayRule::query()->find($id) ?? throw EyewearException::because('pop_rule_not_found', [], 404);

        if ($rule->tenant_id === null) {
            throw EyewearException::because('pop_rule_global');
        }

        $rule->delete();
    }

    /**
     * @param  array<string, mixed>  $data  stock_on_hand, outlet_stock, unit_price, next_lot_eta, images, is_active
     *
     * @throws EyewearException variant_not_found
     */
    public function updateVariant(string $id, array $data): Variant
    {
        $variant = Variant::query()->find($id) ?? throw EyewearException::because('variant_not_found', [], 404);
        $variant->fill(array_intersect_key($data, array_flip(['stock_on_hand', 'outlet_stock', 'unit_price', 'next_lot_eta', 'front_image_url', 'three_quarter_image_url', 'is_active'])));
        $variant->save();

        return $variant->refresh();
    }

    private function model(string $id): CollectionModel
    {
        return CollectionModel::query()->find($id) ?? throw EyewearException::because('model_not_found', [], 404);
    }
}
