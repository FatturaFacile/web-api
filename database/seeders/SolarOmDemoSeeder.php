<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Seeder;
use Illuminate\Support\Str;
use Modules\SolarOm\Application\Commands\ComputeIec61724PerformanceRatioAndSoilingAlertCommand;
use Modules\SolarOm\Application\Commands\ImportDroneThermographyAndCreateModuleReplacementOrdersCommand;
use Modules\SolarOm\Application\Handlers\CampaignHandler;
use Modules\SolarOm\Application\Handlers\ComplianceHandler;
use Modules\SolarOm\Application\Handlers\ComputeIec61724PerformanceRatioAndSoilingAlertHandler;
use Modules\SolarOm\Application\Handlers\ImportDroneThermographyAndCreateModuleReplacementOrdersHandler;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\ComplianceSchedule;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantNode;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Demo portfolio of the solar O&M module (Mod 397): about 120 MWp over 80 plants in Italy and Switzerland (utility-scale parks,
 * C&I rooftops and BESS units) with the digital twin hierarchy, 60 days of IEC 61724-1 telemetry, a drone thermography report with
 * its work orders and RMA dossiers, a certified washing with the +6.4% yield gain and the SPI / ADM / OIBT regulatory calendar.
 *
 * Deterministic (fixed random seed) and idempotent per company: a company that already has plants is left alone. Not part of
 * TestingSeeder or DatabaseSeeder: run it with `php artisan db:seed --class=SolarOmDemoSeeder`. The names of the enumerations
 * and every screen label are served by the frontend dictionary (SolarOmFrontendTranslations), never stored here.
 */
final class SolarOmDemoSeeder extends Seeder
{
    private const int Days = 60;

    private const string Flagship = 'IT-UTL-001';

    public function run(): void
    {
        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, function () use ($tenant): void {
                if (! PlantTwin::query()->exists()) {
                    $this->seedTenant($tenant);
                }
            });
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        mt_srand(397);
        $today = CarbonImmutable::today();
        $plants = [];

        foreach ($this->portfolio() as $spec) {
            $plant = PlantTwin::query()->create($this->plantAttributes($spec, $today));
            $plants[] = [$plant, $spec];
            $this->topology($plant, $spec['code'] === self::Flagship);
        }

        foreach ($plants as [$plant, $spec]) {
            if ((float) $plant->nominal_power_kwp > 0.0 || (float) $plant->bess_capacity_kwh > 0.0) {
                $this->telemetry($plant, $spec, $today);
            }
        }

        [$flagship] = $plants[0];
        $this->modules($flagship, $tenant);
        $this->campaigns($plants, $flagship, $today);

        $compute = app(ComputeIec61724PerformanceRatioAndSoilingAlertHandler::class);

        foreach ($plants as [$plant]) {
            if ((float) $plant->nominal_power_kwp > 0.0) {
                $compute->handle(new ComputeIec61724PerformanceRatioAndSoilingAlertCommand((string) $plant->id, $today->subDays(self::Days), $today));
            }
        }

        $this->thermography($flagship, $today);
        $compliance = app(ComplianceHandler::class);

        foreach ($plants as [$plant]) {
            $compliance->generate((string) $plant->id, $today);
            $this->completeMostObligations($compliance, $plant, $today);
        }
    }

    /**
     * Most plants are up to date: their open obligations were fulfilled earlier (a certificate on file, the next cycle open), while
     * about one in seven keeps its overdue or expiring deadlines so the cockpit has something to show.
     */
    private function completeMostObligations(ComplianceHandler $compliance, PlantTwin $plant, CarbonImmutable $today): void
    {
        foreach (ComplianceSchedule::query()->where('plant_id', $plant->id)->whereNull('completed_on')->get() as $schedule) {
            if (mt_rand(1, 100) > 86) {
                continue;
            }

            $rule = (array) config('solar_om.compliance.'.$schedule->compliance_type);
            $annual = isset($rule['annual']);
            $completedOn = $today->subDays($annual ? mt_rand(20, 320) : mt_rand(30, 1400));

            $compliance->complete((string) $schedule->id, [
                'completed_on' => $completedOn->toDateString(),
                'certificate_number' => 'CERT-'.Str::upper(Str::random(8)),
                'assigned_technician' => 'Field crew '.mt_rand(1, 6),
            ], null);
        }
    }

    /**
     * 80 plants: 8 + 6 utility-scale parks, 52 C&I rooftops and 14 BESS units (about 120 MWp).
     *
     * @return list<array<string, mixed>>
     */
    private function portfolio(): array
    {
        $list = [];
        $parks = [14000, 12500, 11000, 9800, 8600, 7200, 6400, 5200];

        foreach ($parks as $index => $kwp) {
            $list[] = ['code' => sprintf('IT-UTL-%03d', $index + 1), 'name' => 'Parco solare '.($index + 1), 'country' => 'IT', 'type' => 'utility_scale', 'kwp' => $kwp, 'tracker' => $index % 2 === 0 ? 'single_axis_tracker' : 'fixed', 'lat' => 41.2 + $index * 0.3, 'lng' => 14.5 - $index * 0.2, 'municipality' => ['Foggia', 'Lucera', 'Viterbo', 'Montalto di Castro', 'Matera', 'Latina', 'Brindisi', 'Sassari'][$index], 'tariff' => 0.095, 'wash' => 0.25];
        }

        foreach ([3200, 2800, 2400, 2100, 1800, 1500] as $index => $kwp) {
            $list[] = ['code' => sprintf('CH-UTL-%03d', $index + 1), 'name' => 'Solarpark '.($index + 1), 'country' => 'CH', 'type' => 'utility_scale', 'kwp' => $kwp, 'tracker' => 'fixed', 'lat' => 46.2 + $index * 0.15, 'lng' => 7.6 + $index * 0.2, 'municipality' => ['Sion', 'Martigny', 'Bellinzona', 'Chur', 'Thun', 'Aarau'][$index], 'tariff' => 0.14, 'wash' => 0.35];
        }

        for ($index = 1; $index <= 52; $index++) {
            $country = $index % 4 === 0 ? 'CH' : 'IT';
            $list[] = ['code' => sprintf('%s-CI-%03d', $country, $index), 'name' => 'Tetto industriale '.$index, 'country' => $country, 'type' => 'ci_rooftop', 'kwp' => 300 + (($index * 137) % 900), 'tracker' => 'fixed', 'lat' => $country === 'IT' ? 44.0 + ($index % 9) * 0.25 : 47.0 + ($index % 5) * 0.1, 'lng' => $country === 'IT' ? 9.0 + ($index % 7) * 0.3 : 8.0 + ($index % 5) * 0.2, 'municipality' => $country === 'IT' ? 'Lombardia' : 'Zürich', 'tariff' => $country === 'IT' ? 0.12 : 0.16, 'wash' => 0.6];
        }

        for ($index = 1; $index <= 14; $index++) {
            $country = $index % 3 === 0 ? 'CH' : 'IT';
            $list[] = ['code' => sprintf('%s-BESS-%03d', $country, $index), 'name' => 'Accumulo '.$index, 'country' => $country, 'type' => 'bess', 'kwp' => 0, 'bess_kwh' => 2000 + $index * 1000, 'bess_kw' => 1000 + $index * 500, 'tracker' => 'fixed', 'lat' => 45.0 + $index * 0.1, 'lng' => 10.0 + $index * 0.1, 'municipality' => 'Emilia-Romagna', 'tariff' => 0.1, 'wash' => 0.0];
        }

        return $list;
    }

    /**
     * @param  array<string, mixed>  $spec
     * @return array<string, mixed>
     */
    private function plantAttributes(array $spec, CarbonImmutable $today): array
    {
        $kwp = (float) $spec['kwp'];
        $commissioned = $today->subYears(2)->subDays(mt_rand(0, 365 * 5));
        $utility = $spec['type'] === 'utility_scale';

        return [
            'code' => $spec['code'],
            'name' => $spec['name'],
            'country' => $spec['country'],
            'plant_type' => $spec['type'],
            'municipality' => $spec['municipality'],
            'nominal_power_kwp' => $kwp,
            'nominal_power_kw' => round($kwp * 0.85, 3),
            'bess_capacity_kwh' => (float) ($spec['bess_kwh'] ?? 0),
            'bess_power_kw' => (float) ($spec['bess_kw'] ?? 0),
            'latitude' => round((float) $spec['lat'], 7),
            'longitude' => round((float) $spec['lng'], 7),
            'tilt_deg' => $utility ? 25 : 12,
            'azimuth_deg' => 180,
            'tracker_type' => $spec['tracker'],
            'commissioning_date' => $spec['code'] === self::Flagship ? '2022-03-15' : $commissioned->toDateString(),
            'design_pr_percent' => 82,
            'guaranteed_availability_percent' => 98.5,
            'irradiance_threshold_wm2' => 50,
            'energy_tariff' => $spec['tariff'],
            'currency' => $spec['country'] === 'CH' ? 'CHF' : 'EUR',
            'sla_penalty_multiplier' => 1,
            'sla_bonus_multiplier' => 0.5,
            'liquidated_damages_formula' => 'Penalty = shortfall points / 100 x budget energy x tariff; bonus = 50% of the points above the guarantee.',
            'washing_cost_per_kwp' => $spec['wash'],
            'om_monthly_fee' => round($kwp * 0.55, 2),
            'adm_officina_elettrica' => $spec['country'] === 'IT' && $kwp > 20.0,
            'is_active' => true,
        ];
    }

    private function topology(PlantTwin $plant, bool $detailed): void
    {
        $subfields = $detailed ? 3 : 1;
        $cabinsPerSubfield = $detailed ? 2 : 1;
        $invertersPerCabin = $detailed ? 2 : 2;
        $mpptsPerInverter = $detailed ? 3 : 2;
        $stringsPerMppt = $detailed ? 4 : 2;
        $stringKwp = $detailed ? 28 * 0.55 : max(1.0, (float) $plant->nominal_power_kwp / max(1, $subfields * $cabinsPerSubfield * $invertersPerCabin * $mpptsPerInverter * $stringsPerMppt));
        $inverterCount = 0;

        for ($s = 1; $s <= $subfields; $s++) {
            $subfield = PlantNode::query()->create(['plant_id' => $plant->id, 'node_type' => 'subfield', 'code' => 'SF'.$s, 'name' => 'Subfield '.$s, 'sort_order' => $s]);

            for ($c = 1; $c <= $cabinsPerSubfield; $c++) {
                $cabin = PlantNode::query()->create(['plant_id' => $plant->id, 'parent_id' => $subfield->id, 'node_type' => 'cabin', 'code' => "SF{$s}-CAB{$c}", 'name' => "MV/LV cabin {$s}.{$c}", 'sort_order' => $c, 'voltage_kv' => 20]);

                for ($i = 1; $i <= $invertersPerCabin; $i++) {
                    $inverterCount++;
                    $inverter = PlantElement::query()->create(['plant_id' => $plant->id, 'node_id' => $cabin->id, 'element_kind' => 'inverter', 'code' => sprintf('INV-%02d', $inverterCount), 'manufacturer' => 'SMA', 'model' => 'Sunny Central', 'rated_power_kw' => 250, 'status' => 'operational']);

                    for ($m = 1; $m <= $mpptsPerInverter; $m++) {
                        $mppt = PlantElement::query()->create(['plant_id' => $plant->id, 'node_id' => $cabin->id, 'parent_id' => $inverter->id, 'element_kind' => 'mppt', 'code' => sprintf('INV-%02d-MPPT%d', $inverterCount, $m), 'status' => 'operational']);

                        for ($k = 1; $k <= $stringsPerMppt; $k++) {
                            PlantElement::query()->create([
                                'plant_id' => $plant->id, 'node_id' => $cabin->id, 'parent_id' => $mppt->id, 'element_kind' => 'string',
                                'code' => sprintf('INV-%02d-M%d-S%d', $inverterCount, $m, $k), 'modules_count' => $detailed ? 28 : 24, 'string_kwp' => round($stringKwp, 3),
                                'expected_isc_a' => 9.6, 'expected_impp_a' => 9.0, 'last_current_a' => round(9.0 + mt_rand(-10, 10) / 100, 3), 'last_reading_at' => now(), 'status' => 'operational',
                            ]);
                        }
                    }
                }
            }
        }

        if ($detailed) {
            // A faulty inverter and two weak strings of the flagship feed the real-time loss panel.
            PlantElement::query()->where('plant_id', $plant->id)->where('code', 'INV-03')->update(['status' => 'fault']);
            PlantElement::query()->where('plant_id', $plant->id)->where('code', 'INV-01-M1-S2')->update(['last_current_a' => 6.1]);
            PlantElement::query()->where('plant_id', $plant->id)->where('code', 'INV-05-M2-S3')->update(['last_current_a' => 0]);
        }
    }

    /**
     * Daily SCADA aggregates. The flagship washed 35 days ago after 60 days of soiling (0.098 PR points per day): the 7 days
     * before and after the washing differ by +6.4%.
     *
     * @param  array<string, mixed>  $spec
     */
    private function telemetry(PlantTwin $plant, array $spec, CarbonImmutable $today): void
    {
        $flagship = $spec['code'] === self::Flagship;
        $kwp = (float) $plant->nominal_power_kwp;
        $clean = $flagship ? 84.0 : 82.0 + mt_rand(0, 40) / 10;
        $rate = $flagship ? 0.098 : 0.03 + mt_rand(0, 90) / 1000;
        $age = $flagship ? 95 : mt_rand(40, 130);
        $washedDaysAgo = $flagship ? 35 : null;
        $poorAvailability = ! $flagship && mt_rand(1, 100) <= 12;
        $rows = [];

        for ($ago = self::Days; $ago >= 0; $ago--) {
            $date = $today->subDays($ago);
            $h = $flagship ? 4.2 + mt_rand(-70, 70) / 100 : max(0.8, ($spec['country'] === 'IT' ? 3.9 : 3.2) + mt_rand(-110, 110) / 100);
            $ambient = 9 + mt_rand(-30, 40) / 10;
            $moduleTemp = $ambient + 16 * ($h / 5);
            $factor = 1 + (-0.35 / 100) * ($moduleTemp - 25);
            $sinceWash = $washedDaysAgo !== null && $ago <= $washedDaysAgo ? $washedDaysAgo - $ago : $age - $ago;
            $prCorr = $clean - $rate * max(0, $sinceWash) + mt_rand(-35, 35) / 100;
            $energy = $kwp > 0.0 ? $prCorr / 100 * $kwp * $h * $factor : 0.0;
            $sunlight = round(($spec['country'] === 'IT' ? 8.6 : 7.4) + mt_rand(-8, 8) / 10, 2);
            $outage = $poorAvailability ? mt_rand(0, 28) / 10 : (mt_rand(1, 100) <= 6 ? mt_rand(2, 10) / 10 : 0);
            $dso = $spec['type'] === 'utility_scale' && mt_rand(1, 100) <= 10 ? mt_rand(5, 25) / 10 : 0;
            $major = mt_rand(1, 100) <= 2 ? 1.5 : 0;
            $selfConsumed = $spec['type'] === 'ci_rooftop' ? round($energy * 0.62, 3) : null;
            $capacity = (float) $plant->bess_capacity_kwh;

            $rows[] = [
                'id' => (string) Str::uuid7(), 'tenant_id' => $plant->tenant_id, 'plant_id' => $plant->id, 'inverter_id' => null, 'metric_date' => $date->toDateString(),
                'h_poa_kwh_m2' => $kwp > 0.0 ? round($h, 3) : 0, 'g_poa_wm2' => $kwp > 0.0 ? round($h * 175, 2) : null, 'module_temp_c' => $kwp > 0.0 ? round($moduleTemp, 2) : null, 'ambient_temp_c' => round($ambient, 2),
                'actual_ac_energy_kwh' => round($energy, 3), 'self_consumed_kwh' => $selfConsumed,
                'bess_charged_kwh' => $capacity > 0 ? round($capacity * 0.9, 3) : 0, 'bess_discharged_kwh' => $capacity > 0 ? round($capacity * 0.84, 3) : 0, 'bess_soh_percent' => $capacity > 0 ? round(97 - $ago * 0.004, 2) : null,
                'total_sunlight_hours' => $kwp > 0.0 ? $sunlight : 0, 'forced_outage_hours' => $outage, 'dso_curtailment_hours' => $dso, 'force_majeure_hours' => $major,
                'source' => 'scada', 'created_at' => now(), 'updated_at' => now(),
            ];
        }

        foreach (array_chunk($rows, 100) as $chunk) {
            DailyMetric::query()->insert($chunk);
        }
    }

    private function modules(PlantTwin $plant, Tenant $tenant): void
    {
        $rows = [];
        $serial = 0;

        foreach (PlantElement::query()->where('plant_id', $plant->id)->where('element_kind', 'string')->orderBy('code')->get() as $string) {
            for ($position = 1; $position <= 28; $position++) {
                $serial++;
                $pmax = round(545 + mt_rand(-30, 30) / 10, 2);
                $rows[] = [
                    'id' => (string) Str::uuid7(), 'tenant_id' => $tenant->id, 'plant_id' => $plant->id, 'string_id' => $string->id,
                    'table_code' => 'T-'.substr((string) $string->code, 4, 2).'-'.($position <= 14 ? 'A' : 'B'), 'row_index' => $position <= 14 ? 0 : 1, 'col_index' => ($position - 1) % 14,
                    'module_position_number' => $position, 'serial_number' => sprintf('JKM545-22-%06d', $serial), 'manufacturer' => 'Jinko Solar', 'model' => 'Tiger Neo 545M',
                    'flash_test_pmax_wp' => $pmax, 'flash_test_voc' => round(49.5 + mt_rand(-5, 5) / 10, 3), 'flash_test_isc' => round(13.9 + mt_rand(-3, 3) / 10, 3),
                    'flash_test_vmpp' => round(41.2 + mt_rand(-4, 4) / 10, 3), 'flash_test_impp' => round($pmax / 41.2, 3), 'temperature_coeff_pmax' => -0.29,
                    'installation_date' => '2022-03-15', 'warranty_years' => 25, 'rma_status' => 'none', 'created_at' => now(), 'updated_at' => now(),
                ];
            }
        }

        foreach (array_chunk($rows, 200) as $chunk) {
            ModuleSerial::query()->insert($chunk);
        }
    }

    /**
     * @param  list<array{0: PlantTwin, 1: array<string, mixed>}>  $plants
     */
    private function campaigns(array $plants, PlantTwin $flagship, CarbonImmutable $today): void
    {
        $handler = app(CampaignHandler::class);
        $washing = $handler->schedule((string) $flagship->id, ['campaign_type' => 'panel_washing', 'scheduled_date' => $today->subDays(35)->toDateString(), 'cleaning_method' => 'ro_water_rotating_brushes', 'cost' => 3500], null);
        $handler->execute((string) $washing->id, ['executed_on' => $today->subDays(35)->toDateString(), 'water_conductivity_us_cm' => 12.5, 'cost' => 3500], null);

        // The performance ratios of the washing window must exist before the certification.
        app(ComputeIec61724PerformanceRatioAndSoilingAlertHandler::class)->handle(new ComputeIec61724PerformanceRatioAndSoilingAlertCommand((string) $flagship->id, $today->subDays(self::Days), $today));
        $handler->certify((string) $washing->id, null);

        $handler->schedule((string) $flagship->id, ['campaign_type' => 'vegetation_mowing', 'scheduled_date' => $today->addDays(14)->toDateString(), 'cost' => 1800], null);

        foreach (array_slice($plants, 1, 5) as [$plant]) {
            $handler->schedule((string) $plant->id, ['campaign_type' => 'vegetation_mowing', 'scheduled_date' => $today->addDays(mt_rand(5, 40))->toDateString(), 'cost' => 900], null);
        }

        Campaign::query()->where('plant_id', $flagship->id)->where('status', 'proposed')->delete();
    }

    private function thermography(PlantTwin $plant, CarbonImmutable $today): void
    {
        $strings = PlantElement::query()->where('plant_id', $plant->id)->where('element_kind', 'string')->orderBy('code')->limit(60)->get();
        $types = ['hot_spot_delta_t_gt_20c', 'bypass_diode_short_open_substring', 'junction_box_overheating', 'broken_glass_delamination_snail_trails', 'pid_potential_induced_degradation', 'hot_spot_delta_t_gt_20c'];
        $defects = [];

        foreach ($strings as $index => $string) {
            if ($index % 2 === 1) {
                continue;
            }

            $type = $types[$index % count($types)];
            $defects[] = [
                'string_code' => $string->code, 'table_code' => 'T-'.substr((string) $string->code, 4, 2).'-A', 'module_position_number' => 1 + ($index * 3) % 14,
                'defect_type' => $type, 'max_temp_c' => 48 + mt_rand(0, 400) / 10, 'delta_t_c' => $type === 'hot_spot_delta_t_gt_20c' ? 21 + mt_rand(0, 150) / 10 : 8 + mt_rand(0, 160) / 10,
                'latitude' => round((float) $plant->latitude + $index * 0.00002, 7), 'longitude' => round((float) $plant->longitude + $index * 0.00003, 7),
                'thermal_image_url' => '/media/thermography/'.$plant->code.'/ir-'.$index.'.jpg', 'rgb_image_url' => '/media/thermography/'.$plant->code.'/rgb-'.$index.'.jpg',
            ];
        }

        $defects[] = ['string_code' => 'INV-05-M2-S3', 'defect_type' => 'open_string', 'delta_t_c' => null, 'max_temp_c' => null, 'latitude' => (float) $plant->latitude, 'longitude' => (float) $plant->longitude];
        $defects[] = ['serial_number' => 'UNKNOWN-0001', 'defect_type' => 'hot_spot_delta_t_gt_20c', 'delta_t_c' => 24.0, 'max_temp_c' => 71.0];

        app(ImportDroneThermographyAndCreateModuleReplacementOrdersHandler::class)->handle(new ImportDroneThermographyAndCreateModuleReplacementOrdersCommand(
            (string) $plant->id,
            ['inspected_on' => $today->subDays(12)->toDateString(), 'operator' => 'Aerial Solar Survey Srl', 'drone_model' => 'DJI Matrice 350 RTK + H30T', 'report_reference' => 'ASS-2026-0417'],
            $defects,
        ));
    }
}
