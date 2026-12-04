<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use Illuminate\Database\Seeder;
use Illuminate\Support\Carbon;
use Modules\IndustrialIot\Domain\Enums\DispatchStatus;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Services\OeeCalculator;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\IndustrialIot\Models\MachineStopEvent;
use Modules\IndustrialIot\Models\MachineTelemetrySample;
use Modules\IndustrialIot\Models\RealtimeOeeSnapshot;
use Modules\Manufacturing\Models\MfgWorkCenter;

/**
 * Demo data of the industrial IoT connector (Mod 163): a CNC machining centre over OPC-UA, a press over MQTT Sparkplug B and an oven over Modbus TCP
 * with a morning of telemetry, a micro-stop, a prolonged breakdown waiting for an operator reason, a recipe dispatch and the day OEE snapshot.
 * Not part of the default seeding: run with `php artisan db:seed --class=IndustrialIotDemoSeeder`. Companies without a work centre are skipped.
 */
final class IndustrialIotDemoSeeder extends Seeder
{
    private const array MACHINES = [
        ['code' => 'CNC-01', 'name' => 'Machining centre CNC-01', 'protocol' => ProtocolType::OPC_UA, 'endpoint' => 'opc.tcp://10.20.0.11:4840/cnc01?securityMode=Sign', 'cycle' => 45, 'kw' => 18.5,
            'nodes' => ['machine_state_node' => 'ns=2;s=Machine.State', 'good_parts_counter_node' => 'ns=2;s=Counters.Good', 'scrap_counter_node' => 'ns=2;s=Counters.Scrap', 'part_program_recipe_node' => 'ns=2;s=Program.Name', 'target_quantity_node' => 'ns=2;s=Program.Target', 'work_order_number_node' => 'ns=2;s=Order.Number', 'active_power_kw_node' => 'ns=2;s=Power.Active', 'cumulative_energy_kwh_node' => 'ns=2;s=Energy.Total', 'alarm_code_node' => 'ns=2;s=Alarm.Code']],
        ['code' => 'PRESS-02', 'name' => 'Stamping press PRESS-02', 'protocol' => ProtocolType::MQTT_SPARKPLUG_B, 'endpoint' => 'mqtts://broker.plant.local:8883/spBv1.0/Plant1/NDATA/Press02/Line', 'cycle' => 12, 'kw' => 42.0,
            'nodes' => ['machine_state_node' => 'Press/State', 'good_parts_counter_node' => 'Press/GoodCount', 'scrap_counter_node' => 'Press/ScrapCount', 'part_program_recipe_node' => 'Press/Recipe', 'target_quantity_node' => 'Press/Target', 'work_order_number_node' => 'Press/Order', 'active_power_kw_node' => 'Press/PowerKw', 'cumulative_energy_kwh_node' => 'Press/EnergyKwh', 'alarm_code_node' => 'Press/Alarm']],
        ['code' => 'OVEN-03', 'name' => 'Curing oven OVEN-03', 'protocol' => ProtocolType::MODBUS_TCP, 'endpoint' => 'modbus+tls://10.20.0.33:802/1', 'cycle' => 90, 'kw' => 65.0,
            'nodes' => ['machine_state_node' => 'hr:100', 'good_parts_counter_node' => 'hr:102:u32', 'scrap_counter_node' => 'hr:104:u32', 'part_program_recipe_node' => 'hr:110:u32', 'target_quantity_node' => 'hr:112:f32', 'active_power_kw_node' => 'ir:200:f32', 'cumulative_energy_kwh_node' => 'ir:202:f32', 'alarm_code_node' => 'hr:120']],
    ];

    public function run(): void
    {
        Tenant::query()->limit(5)->get()->each(function (Tenant $tenant): void {
            $center = MfgWorkCenter::query()->withoutGlobalScopes()->where('tenant_id', $tenant->id)->first();

            if ($center === null || IoTGateway::query()->withoutGlobalScopes()->where('tenant_id', $tenant->id)->exists()) {
                return;
            }

            foreach (self::MACHINES as $index => $machine) {
                $this->seedMachine((string) $tenant->id, $center, $machine, $index);
            }
        });
    }

    /**
     * @param  array<string, mixed>  $machine
     */
    private function seedMachine(string $tenantId, MfgWorkCenter $center, array $machine, int $index): void
    {
        $start = Carbon::now()->startOfDay()->addHours(6);
        $end = Carbon::now()->subMinutes(5)->max($start->copy()->addHour());

        $gateway = IoTGateway::query()->create([
            'tenant_id' => $tenantId,
            'work_center_id' => $center->id,
            'name' => $machine['name'],
            'code' => $machine['code'],
            'protocol_type' => $machine['protocol']->value,
            'endpoint_url_or_topic' => $machine['endpoint'],
            'auth_config_encrypted' => ['username' => 'edge-collector', 'secret' => bin2hex(random_bytes(12))],
            'node_mappings' => $machine['nodes'],
            'micro_stop_threshold_seconds' => 180,
            'nominal_cycle_time_seconds' => $machine['cycle'],
            'kwh_unit_cost_rate' => 0.185,
            'heartbeat_status' => HeartbeatStatus::ONLINE->value,
            'last_heartbeat_at' => now(),
            'is_active' => true,
        ]);

        $good = 0;
        $scrap = 0;
        $energy = 0.0;
        $run = 0;
        $down = 0;
        $step = 300;
        $minutes = max(1, (int) $start->diffInMinutes($end, true));
        $previous = null;

        for ($offset = 0; $offset <= $minutes * 60; $offset += $step) {
            $at = $start->copy()->addSeconds($offset);
            // A short idle (micro-stop) at 2 h, a breakdown from 3 h on the second machine.
            $status = match (true) {
                $offset >= 7200 && $offset < 7500 => MachineStatus::IDLE_STARVED,
                $index === 1 && $offset >= 10800 && $offset < 12600 => MachineStatus::UNPLANNED_BREAKDOWN,
                default => MachineStatus::RUNNING_PRODUCTION,
            };
            $running = $status === MachineStatus::RUNNING_PRODUCTION;
            $parts = $running ? (int) round($step / $machine['cycle']) : 0;
            $rejected = $running && $offset % 1800 === 0 ? 1 : 0;
            $delta = $running ? $machine['kw'] * $step / 3600 : $machine['kw'] * 0.15 * $step / 3600;

            if ($previous !== null) {
                $running ? $run += $step : $down += $step;
            }

            $good += $parts;
            $scrap += $rejected;
            $energy += $delta;

            MachineTelemetrySample::query()->create([
                'tenant_id' => $tenantId,
                'gateway_id' => $gateway->id,
                'work_center_id' => $center->id,
                'sample_key' => $machine['code'].'-'.$offset,
                'recorded_at' => $at,
                'machine_status' => $status->value,
                'good_parts_delta' => $parts,
                'scrap_parts_delta' => $rejected,
                'instant_power_kw' => $running ? $machine['kw'] : $machine['kw'] * 0.15,
                'cumulative_energy_kwh' => round($energy, 4),
                'energy_delta_kwh' => round($delta, 4),
                'alarm_code' => $status === MachineStatus::UNPLANNED_BREAKDOWN ? 'E-4021' : null,
            ]);

            $previous = $status;
        }

        $this->seedStops($tenantId, $gateway, $center, $start, $index);

        $oee = OeeCalculator::compute($run + $down, $run, $good, $scrap, (float) $machine['cycle']);

        RealtimeOeeSnapshot::query()->create([
            'tenant_id' => $tenantId,
            'gateway_id' => $gateway->id,
            'work_center_id' => $center->id,
            'period_start' => $start->copy()->startOfDay(),
            'period_end' => $end,
            'planned_production_seconds' => $run + $down,
            'actual_run_seconds' => $run,
            'downtime_seconds' => $down,
            'micro_stop_seconds' => 300,
            'good_parts_count' => $good,
            'scrap_parts_count' => $scrap,
            'availability_pct' => $oee['availability_pct'],
            'performance_pct' => $oee['performance_pct'],
            'quality_pct' => $oee['quality_pct'],
            'total_oee_pct' => $oee['total_oee_pct'],
            'total_energy_kwh' => round($energy, 4),
            'energy_kwh_per_produced_unit' => OeeCalculator::kwhPerUnit($energy, $good),
            'allocated_energy_cost' => OeeCalculator::energyCost($energy, 0.185),
        ]);

        MachineDownlinkDispatch::query()->create([
            'tenant_id' => $tenantId,
            'gateway_id' => $gateway->id,
            'part_program_code' => 'PRG-'.(1000 + $index),
            'recipe_parameters' => ['feed_rate' => 1200, 'spindle_speed' => 8000],
            'target_quantity' => 500,
            'protocol_used' => $machine['protocol']->value,
            'command_payload' => ['kind' => 'demo', 'program' => 'PRG-'.(1000 + $index)],
            'dispatch_status' => DispatchStatus::ACKNOWLEDGED->value,
            'machine_ack_payload' => ['accepted' => true],
            'dispatched_at' => $start->copy()->subMinutes(2),
            'acknowledged_at' => $start->copy()->subMinute(),
        ]);

        $gateway->forceFill(['last_machine_status' => MachineStatus::RUNNING_PRODUCTION->value, 'last_sample_at' => $end])->save();
    }

    private function seedStops(string $tenantId, IoTGateway $gateway, MfgWorkCenter $center, Carbon $start, int $index): void
    {
        MachineStopEvent::query()->create([
            'tenant_id' => $tenantId, 'gateway_id' => $gateway->id, 'work_center_id' => $center->id,
            'started_at' => $start->copy()->addSeconds(7200), 'ended_at' => $start->copy()->addSeconds(7500), 'duration_seconds' => 300,
            'is_micro_stop' => false, 'stop_category' => 'IDLE_STARVED', 'operator_reason_code' => 'MATERIAL_SHORTAGE', 'requires_operator_reason' => false,
        ]);

        MachineStopEvent::query()->create([
            'tenant_id' => $tenantId, 'gateway_id' => $gateway->id, 'work_center_id' => $center->id,
            'started_at' => $start->copy()->addSeconds(3600), 'ended_at' => $start->copy()->addSeconds(3720), 'duration_seconds' => 120,
            'is_micro_stop' => true, 'stop_category' => 'SETUP', 'requires_operator_reason' => false,
        ]);

        if ($index === 1) {
            MachineStopEvent::query()->create([
                'tenant_id' => $tenantId, 'gateway_id' => $gateway->id, 'work_center_id' => $center->id,
                'started_at' => $start->copy()->addSeconds(10800), 'ended_at' => $start->copy()->addSeconds(12600), 'duration_seconds' => 1800,
                'is_micro_stop' => false, 'stop_category' => 'UNPLANNED_BREAKDOWN', 'requires_operator_reason' => true,
            ]);
        }
    }
}
