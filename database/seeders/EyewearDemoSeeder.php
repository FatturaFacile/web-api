<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\EyewearManufacturing\Application\Commands\GenerateEyewearVariantMatrixCommand;
use Modules\EyewearManufacturing\Application\Handlers\CatalogHandler;
use Modules\EyewearManufacturing\Application\Handlers\VariantMatrixHandler;
use Modules\EyewearManufacturing\Models\CollectionModel;

/**
 * Demo collection of the eyewear vertical (Mod 378) for one company: an acetate prescription frame (EU MDR Class I) and a titanium
 * sunglass (PPE), with their caliber grid, colorways, bill of materials rules and the generated variant matrix. Not part of DatabaseSeeder:
 * run it with `php artisan db:seed --class=EyewearDemoSeeder` (the first company, or the one in the EYEWEAR_DEMO_TENANT environment
 * variable). Idempotent: a model that exists by code is left alone.
 */
final class EyewearDemoSeeder extends Seeder
{
    public function run(CatalogHandler $catalog, VariantMatrixHandler $matrix, TenantContext $context): void
    {
        $tenantId = config('eyewear.demo_tenant');
        $tenant = $tenantId !== null ? Tenant::query()->find($tenantId) : Tenant::query()->orderBy('created_at')->first();

        if ($tenant === null) {
            return;
        }

        $context->setTenant($tenant);

        foreach ($this->collection() as $definition) {
            if (CollectionModel::query()->where('code', $definition['model']['code'])->exists()) {
                continue;
            }

            $model = $catalog->saveModel($definition['model'], null, null);

            foreach ($definition['calibers'] as $label) {
                $catalog->addCaliber((string) $model->id, ['label' => $label]);
            }

            $colorways = [];

            foreach ($definition['colorways'] as $colorway) {
                $colorways[$colorway['code']] = $catalog->saveColorway((string) $model->id, $colorway, null);
            }

            foreach ($definition['bom'] as $rule) {
                $colorCode = $rule['colorway'] ?? null;
                $catalog->saveBomRule((string) $model->id, array_diff_key($rule, ['colorway' => 1]) + ['colorway_id' => $colorCode === null ? null : (string) $colorways[$colorCode]->id], null);
            }

            $matrix->generate(GenerateEyewearVariantMatrixCommand::fromArray(['model_id' => (string) $model->id, 'lens_types' => $definition['lenses'], 'unit_price' => $definition['price']]));
        }
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function collection(): array
    {
        return [
            [
                'model' => ['code' => 'AUR-01', 'name' => 'Aurora', 'brand' => 'Demo Eyewear', 'collection' => 'FW 2027', 'regulatory_class' => 'MEDICAL_DEVICE_CLASS_I_MDR', 'material' => 'CELLULOSE_ACETATE', 'basic_udi_di' => '8051234AURORA01XX', 'country_of_origin' => 'MADE_IN_ITALY'],
                'calibers' => ['50□20-140', '52□18-145', '54□17-145'],
                'colorways' => [
                    ['code' => 'C01', 'name' => 'Glossy Black', 'front_color' => 'Black', 'temple_color' => 'Black'],
                    ['code' => 'C02', 'name' => 'Havana Tortoise', 'front_color' => 'Havana', 'temple_color' => 'Havana'],
                ],
                'bom' => [
                    ['component_type' => 'ACETATE_SHEET', 'component_code' => 'MAZZ-M1001', 'thickness_mm' => 6.0, 'quantity_per_unit' => 0.02, 'yield_factor' => 0.62, 'unit' => 'SHEET', 'colorway' => 'C01', 'stock_on_hand' => 40],
                    ['component_type' => 'ACETATE_SHEET', 'component_code' => 'MAZZ-H2050', 'thickness_mm' => 8.0, 'quantity_per_unit' => 0.02, 'yield_factor' => 0.58, 'unit' => 'SHEET', 'colorway' => 'C02', 'stock_on_hand' => 40],
                    ['component_type' => 'HINGE', 'component_code' => 'HINGE-FLEX-5B', 'quantity_per_unit' => 2, 'stock_on_hand' => 5000],
                    ['component_type' => 'CORE_WIRE', 'component_code' => 'CORE-STD-145', 'quantity_per_unit' => 2, 'stock_on_hand' => 5000],
                    ['component_type' => 'NOSE_PAD', 'component_code' => 'PAD-ACE-01', 'quantity_per_unit' => 2, 'stock_on_hand' => 5000],
                    ['component_type' => 'CASE', 'component_code' => 'CASE-BRANDED', 'quantity_per_unit' => 1, 'stock_on_hand' => 2000],
                    ['component_type' => 'CLOTH', 'component_code' => 'CLOTH-MICRO', 'quantity_per_unit' => 1, 'stock_on_hand' => 2000],
                ],
                'lenses' => ['DEMO_LENS'],
                'price' => 85.0,
            ],
            [
                'model' => ['code' => 'ZEN-02', 'name' => 'Zenith Sun', 'brand' => 'Demo Eyewear', 'collection' => 'SS 2027', 'regulatory_class' => 'PPE_SUNGLASSES_ISO12312', 'material' => 'TITANIUM', 'country_of_origin' => 'SWISS_MADE'],
                'calibers' => ['55□17-145', '57□16-145'],
                'colorways' => [
                    ['code' => 'C10', 'name' => 'Ruthenium Grey', 'front_color' => 'Ruthenium', 'temple_color' => 'Ruthenium'],
                    ['code' => 'C11', 'name' => 'Gold 24k', 'front_color' => 'Gold', 'temple_color' => 'Gold'],
                ],
                'bom' => [
                    ['component_type' => 'METAL_PART', 'component_code' => 'TI-FRONT-ZEN', 'quantity_per_unit' => 1, 'stock_on_hand' => 3000],
                    ['component_type' => 'HINGE', 'component_code' => 'HINGE-TI-3', 'quantity_per_unit' => 2, 'stock_on_hand' => 3000],
                    ['component_type' => 'GALVANIC_FINISH', 'component_code' => 'FIN-RUTH', 'quantity_per_unit' => 1, 'galvanic_finish' => 'RUTHENIUM', 'colorway' => 'C10'],
                    ['component_type' => 'GALVANIC_FINISH', 'component_code' => 'FIN-GOLD24', 'quantity_per_unit' => 1, 'galvanic_finish' => 'GOLD_24K', 'colorway' => 'C11'],
                    ['component_type' => 'LENS', 'component_code' => 'LENS-SUN-3', 'quantity_per_unit' => 2, 'stock_on_hand' => 6000],
                    ['component_type' => 'CASE', 'component_code' => 'CASE-SUN-HARD', 'quantity_per_unit' => 1, 'stock_on_hand' => 1500],
                ],
                'lenses' => ['SUN_CAT_3', 'POLARIZED'],
                'price' => 240.0,
            ],
        ];
    }
}
