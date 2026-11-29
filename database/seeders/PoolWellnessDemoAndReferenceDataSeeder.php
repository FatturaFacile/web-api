<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\PoolWellness\Application\Actions\EvaluatePoolWaterChemistryAndCalculateDosingAction;
use Modules\PoolWellness\Application\Commands\EvaluateWaterChemistryCommand;
use Modules\PoolWellness\Application\Services\ChemistryLogRecorder;
use Modules\PoolWellness\Application\Services\NumberGenerator;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\SeasonalContract;
use Modules\PoolWellness\Models\ServiceVisit;
use Modules\PoolWellness\Models\TechnicalRoomAsset;

/**
 * Demo data of the pool and wellness vertical (Mod 362), for every existing company that has no installation yet: a residential skimmer pool in Italy, a
 * hotel overflow pool judged under UNI 10637 class A and a Swiss wellness SPA judged under SIA 385/9, with their technical room assets, seasonal
 * contracts, water chemistry logs (evaluated by the real engine) and planned visits. The dictionary and the default dosing rules come from
 * PoolWellnessDictionarySeeder. Idempotent. Not part of TestingSeeder.
 */
final class PoolWellnessDemoAndReferenceDataSeeder extends Seeder
{
    public function run(): void
    {
        $this->call(PoolWellnessDictionarySeeder::class);

        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (Installation::query()->exists()) {
            return;
        }

        $tenantId = (string) $tenant->id;
        $owners = [];

        foreach ([['Famiglia Rossi', 'IT'], ['Hotel Lago Azzurro Srl', 'IT'], ['Thermalis Wellness SA', 'CH']] as [$name, $country]) {
            $owners[] = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => $name, 'country' => $country]);
        }

        $villa = Installation::query()->create([
            'tenant_id' => $tenantId, 'code' => 'PI-00001', 'name' => 'Villa Rossi — piscina', 'installation_type' => 'RESIDENTIAL_POOL', 'customer_id' => (string) $owners[0]->id,
            'address_line' => 'Via dei Platani 12', 'postal_code' => '22100', 'municipality' => 'Como', 'province_or_canton' => 'CO', 'country' => 'IT', 'zone' => 'Como Nord',
            'volume_cubic_meters' => 50, 'surface_square_meters' => 25, 'min_depth_m' => 1.0, 'max_depth_m' => 1.8, 'target_water_temperature_celsius' => 28,
            'lining_type' => 'REINFORCED_PVC', 'circulation_type' => 'SKIMMER', 'filter_diameter_mm' => 600, 'filter_media' => 'QUARTZ_SAND',
            'filter_media_replacement_due' => now()->addYears(2)->toDateString(), 'pump_flow_rate_m3h' => 12, 'disinfection_system' => 'SALT_ELECTROLYSIS',
            'has_heat_pump' => true, 'has_winter_cover' => true, 'has_dosing_control_unit' => false, 'standard_profile' => 'NONE_PRIVATE', 'is_active' => true,
            'spa_features' => [], 'crew_label' => 'Squadra A',
        ]);
        $hotel = Installation::query()->create([
            'tenant_id' => $tenantId, 'code' => 'PI-00002', 'name' => 'Hotel Lago Azzurro — piscina esterna', 'installation_type' => 'PUBLIC_HOTEL_POOL', 'customer_id' => (string) $owners[1]->id,
            'address_line' => 'Lungolago 5', 'postal_code' => '22021', 'municipality' => 'Bellagio', 'province_or_canton' => 'CO', 'country' => 'IT', 'zone' => 'Lago',
            'volume_cubic_meters' => 180, 'surface_square_meters' => 90, 'min_depth_m' => 1.2, 'max_depth_m' => 2.0, 'target_water_temperature_celsius' => 27,
            'lining_type' => 'TILES_MOSAIC', 'circulation_type' => 'INFINITY_OVERFLOW_WITH_BALANCE_TANK', 'filter_diameter_mm' => 1200, 'filter_media' => 'ACTIVATED_GLASS_AFM',
            'pump_flow_rate_m3h' => 60, 'disinfection_system' => 'LIQUID_CHLORINE', 'has_heat_pump' => true, 'has_winter_cover' => false, 'has_dosing_control_unit' => true,
            'dosing_controller_metadata' => ['controller_model' => 'Dosing Pro 2', 'redox_probe' => 'ORP-120', 'ph_probe' => 'PH-85', 'amperometric_probe' => 'CL-300'],
            'standard_profile' => 'UNI_10637_CLASS_A', 'is_active' => true, 'spa_features' => [], 'crew_label' => 'Squadra B',
        ]);
        $spa = Installation::query()->create([
            'tenant_id' => $tenantId, 'code' => 'PI-00003', 'name' => 'Thermalis — Wellness & SPA', 'installation_type' => 'SPA_WELLNESS', 'customer_id' => (string) $owners[2]->id,
            'address_line' => 'Via Lago 3', 'postal_code' => '6900', 'municipality' => 'Lugano', 'province_or_canton' => 'TI', 'country' => 'CH', 'zone' => 'Lugano',
            'volume_cubic_meters' => 85, 'surface_square_meters' => 40, 'min_depth_m' => 1.0, 'max_depth_m' => 1.6, 'target_water_temperature_celsius' => 30,
            'lining_type' => 'STAINLESS_STEEL', 'circulation_type' => 'INFINITY_OVERFLOW_WITH_BALANCE_TANK', 'filter_diameter_mm' => 900, 'filter_media' => 'QUARTZ_SAND',
            'pump_flow_rate_m3h' => 35, 'disinfection_system' => 'LIQUID_CHLORINE', 'has_heat_pump' => false, 'has_winter_cover' => false, 'has_dosing_control_unit' => true,
            'dosing_controller_metadata' => ['controller_model' => 'Analyt 3', 'redox_probe' => 'ORP-Ag/AgCl'], 'standard_profile' => 'SIA_385_9', 'is_active' => true,
            'spa_features' => ['SAUNA', 'STEAM_ROOM', 'WHIRLPOOL'], 'crew_label' => 'Squadra C',
        ]);

        $this->assets($tenantId, $villa, $hotel, $spa);
        $contracts = $this->contracts($tenantId, [[$villa, 'BASE_PLUS_USAGE', 'STANDARD', 1200.0, 22.0, 'EUR', false, 24, 'WEEKLY'], [$hotel, 'FIXED_ALL_INCLUSIVE', 'PREMIUM', 9800.0, 22.0, 'EUR', true, 26, 'WEEKLY'], [$spa, 'FIXED_ALL_INCLUSIVE', 'PREMIUM', 14500.0, 8.1, 'CHF', true, 52, 'WEEKLY']]);
        $this->logs($villa, $hotel, $spa);
        $this->visits($tenantId, $contracts);
    }

    private function assets(string $tenantId, Installation $villa, Installation $hotel, Installation $spa): void
    {
        $rows = [
            [$villa, 'PUMP', 'Pompa di ricircolo', 'Astral', 'Victoria Plus', 'AST-2024-0001', 24, 12, 60],
            [$villa, 'ELECTROLYSIS_CELL', 'Cella di elettrolisi', 'Hayward', 'AquaRite', 'HAY-8842', 36, 24, 48],
            [$hotel, 'DOSING_CONTROLLER', 'Centralina di dosaggio redox/pH', 'ProMinent', 'DULCOMETER', 'PRO-77120', 30, 12, 96],
            [$hotel, 'UV_LAMP', 'Lampada UV-C', 'Wedeco', 'Spektron', 'WED-1190', 18, 12, 24],
            [$spa, 'HEAT_EXCHANGER', 'Scambiatore di calore', 'Bowman', 'TH-60', 'BOW-3304', 40, 12, 120],
            [$spa, 'SENSOR', 'Sonda redox Ag/AgCl', 'Endress+Hauser', 'CPS12D', 'EH-5521', 8, 6, 24],
        ];

        foreach ($rows as [$installation, $type, $name, $manufacturer, $model, $serial, $installedMonthsAgo, $maintenance, $replacement]) {
            $installed = now()->subMonths($installedMonthsAgo);
            TechnicalRoomAsset::query()->create([
                'tenant_id' => $tenantId, 'installation_id' => (string) $installation->id, 'asset_type' => $type, 'name' => $name, 'manufacturer' => $manufacturer,
                'model' => $model, 'serial_number' => $serial, 'installed_on' => $installed->toDateString(), 'warranty_expires_on' => $installed->copy()->addMonths(24)->toDateString(),
                'maintenance_interval_months' => $maintenance, 'next_maintenance_due' => $installed->copy()->addMonths($maintenance * (int) ceil($installedMonthsAgo / $maintenance))->toDateString(),
                'replacement_interval_months' => $replacement, 'replacement_due_on' => $installed->copy()->addMonths($replacement)->toDateString(),
            ]);
        }
    }

    /**
     * @param  list<array{0: Installation, 1: string, 2: string, 3: float, 4: float, 5: string, 6: bool, 7: int, 8: string}>  $rows
     * @return list<SeasonalContract>
     */
    private function contracts(string $tenantId, array $rows): array
    {
        $year = (int) now()->format('Y');
        $numbers = app(NumberGenerator::class)->next(SeasonalContract::class, 'PWC', $year, 4, count($rows));
        $contracts = [];

        foreach ($rows as $index => [$installation, $type, $tier, $price, $vat, $currency, $chemicals, $visits, $frequency]) {
            $contracts[] = SeasonalContract::query()->create([
                'tenant_id' => $tenantId, 'number' => $numbers[$index], 'installation_id' => (string) $installation->id, 'customer_id' => $installation->customer_id,
                'contract_type' => $type, 'contract_tier' => $tier, 'status' => 'ACTIVE', 'season_year' => $year, 'starts_on' => $year.'-03-01', 'ends_on' => $year.'-11-30',
                'price_net' => $price, 'vat_rate' => $vat, 'currency' => $currency, 'includes_opening' => true, 'includes_winterizing' => true, 'weekly_visits_count' => $visits,
                'visit_frequency' => $frequency, 'shock_treatments_included' => $tier === 'PREMIUM' ? 3 : 1, 'chemicals_included' => $chemicals, 'bills_extra_consumables' => ! $chemicals,
            ]);
        }

        return $contracts;
    }

    private function logs(Installation $villa, Installation $hotel, Installation $spa): void
    {
        $evaluate = app(EvaluatePoolWaterChemistryAndCalculateDosingAction::class);
        $recorder = app(ChemistryLogRecorder::class);
        $samples = [
            [$villa, ReadingSource::MANUAL, ['ph' => 7.6, 'free_chlorine_mg_l' => 0.8, 'total_chlorine_mg_l' => 0.9, 'cyanuric_acid_mg_l' => 40, 'total_alkalinity_tac_mg_l' => 100, 'calcium_hardness_th_mg_l' => 220, 'salinity_g_l' => 4.0, 'water_temperature_celsius' => 27.5]],
            [$hotel, ReadingSource::TELEMETRY, ['ph' => 7.3, 'free_chlorine_mg_l' => 1.1, 'total_chlorine_mg_l' => 1.3, 'cyanuric_acid_mg_l' => 20, 'total_alkalinity_tac_mg_l' => 95, 'calcium_hardness_th_mg_l' => 210, 'redox_potential_mv' => 770, 'water_temperature_celsius' => 27]],
            [$hotel, ReadingSource::PHOTOMETER, ['ph' => 7.4, 'free_chlorine_mg_l' => 0.9, 'total_chlorine_mg_l' => 1.5, 'cyanuric_acid_mg_l' => 85, 'total_alkalinity_tac_mg_l' => 90, 'calcium_hardness_th_mg_l' => 200, 'redox_potential_mv' => 720, 'water_temperature_celsius' => 27]],
            [$spa, ReadingSource::MANUAL, ['ph' => 7.2, 'free_chlorine_mg_l' => 0.45, 'total_chlorine_mg_l' => 0.5, 'total_alkalinity_tac_mg_l' => 105, 'calcium_hardness_th_mg_l' => 190, 'redox_potential_mv' => 780, 'water_temperature_celsius' => 30]],
        ];

        foreach ($samples as $index => [$installation, $source, $readings]) {
            $evaluation = $evaluate->execute(new EvaluateWaterChemistryCommand((string) $installation->id, null, null, null, $readings));
            $recorder->record((string) $installation->id, $evaluation, $source, now()->subDays(count($samples) - $index));
        }
    }

    /**
     * @param  list<SeasonalContract>  $contracts
     */
    private function visits(string $tenantId, array $contracts): void
    {
        $year = (int) now()->format('Y');
        $numbers = app(NumberGenerator::class)->next(ServiceVisit::class, 'PWV', $year, 6, count($contracts));
        $checklist = static fn (string $type): array => array_map(static fn (string $code): array => ['code' => $code, 'done' => false, 'note' => null], (array) config('pool_wellness.checklists.'.$type));

        foreach ($contracts as $index => $contract) {
            ServiceVisit::query()->create([
                'tenant_id' => $tenantId, 'number' => $numbers[$index], 'installation_id' => (string) $contract->installation_id, 'contract_id' => (string) $contract->id,
                'visit_type' => 'WEEKLY', 'status' => 'PLANNED', 'scheduled_date' => now()->startOfWeek()->addDays($index)->toDateString(), 'checklist' => $checklist('WEEKLY'),
            ]);
        }
    }
}
