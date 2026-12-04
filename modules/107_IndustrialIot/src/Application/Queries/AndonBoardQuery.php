<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Queries;

use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineStopEvent;
use Modules\IndustrialIot\Models\RealtimeOeeSnapshot;
use Modules\Manufacturing\Models\MfgProductionOrder;

/**
 * Live shop floor board: one tile per active gateway with the display status (OFFLINE when the collector went silent), the OEE of the day, the
 * active work order and part program, counters, power and the open stop that waits for an operator reason.
 */
final class AndonBoardQuery
{
    public const string OFFLINE = 'OFFLINE';

    /**
     * @return array{generated_at: string, summary: array<string, int>, machines: list<array<string, mixed>>}
     */
    public function board(): array
    {
        $gateways = IoTGateway::query()->with('workCenter')->where('is_active', true)->orderBy('name')->get();
        $ids = $gateways->pluck('id')->all();

        $snapshots = RealtimeOeeSnapshot::query()->whereIn('gateway_id', $ids)->where('period_start', '>=', now()->subDay()->startOfDay())->orderBy('period_start')->get()->keyBy('gateway_id');
        $openStops = MachineStopEvent::query()->whereIn('gateway_id', $ids)->whereNull('ended_at')->orderBy('started_at')->get()->keyBy('gateway_id');
        $orders = MfgProductionOrder::query()->whereIn('id', $gateways->pluck('current_work_order_id')->filter()->all())->get()->keyBy('id');

        $summary = array_fill_keys([...MachineStatus::values(), self::OFFLINE], 0) + ['total' => 0, 'awaiting_reason' => 0];
        $machines = [];

        foreach ($gateways as $gateway) {
            $snapshot = $snapshots->get($gateway->id);
            $stop = $openStops->get($gateway->id);
            $order = $gateway->current_work_order_id !== null ? $orders->get($gateway->current_work_order_id) : null;
            $display = $this->displayStatus($gateway);

            $summary[$display]++;
            $summary['total']++;

            if ($stop?->requires_operator_reason === true) {
                $summary['awaiting_reason']++;
            }

            $machines[] = [
                'gateway_id' => $gateway->id,
                'gateway_code' => $gateway->code,
                'gateway_name' => $gateway->name,
                'work_center_id' => $gateway->work_center_id,
                'work_center_name' => $gateway->workCenter?->name,
                'protocol_type' => $gateway->protocol_type->value,
                'heartbeat_status' => $gateway->heartbeat_status->value,
                'last_heartbeat_at' => $gateway->last_heartbeat_at?->toIso8601String(),
                'display_status' => $display,
                'work_order' => $order === null ? null : ['id' => $order->id, 'order_number' => $order->order_number],
                'part_program_code' => $gateway->current_part_program_code,
                'target_quantity' => $order?->target_quantity,
                'good_parts' => $snapshot?->good_parts_count ?? 0,
                'scrap_parts' => $snapshot?->scrap_parts_count ?? 0,
                'instant_power_kw' => $this->latestPower($gateway),
                'kwh_per_unit' => $snapshot === null ? null : (string) $snapshot->energy_kwh_per_produced_unit,
                'alarm_code' => $this->latestAlarm($gateway),
                'oee' => [
                    'total' => (float) ($snapshot?->total_oee_pct ?? 0),
                    'availability' => (float) ($snapshot?->availability_pct ?? 0),
                    'performance' => (float) ($snapshot?->performance_pct ?? 0),
                    'quality' => (float) ($snapshot?->quality_pct ?? 0),
                ],
                'open_stop' => $stop === null ? null : [
                    'id' => $stop->id,
                    'started_at' => $stop->started_at->toIso8601String(),
                    'duration_seconds' => max($stop->duration_seconds, (int) $stop->started_at->diffInSeconds(now(), true)),
                    'stop_category' => $stop->stop_category->value,
                    'is_micro_stop' => $stop->is_micro_stop,
                    'requires_operator_reason' => $stop->requires_operator_reason,
                ],
            ];
        }

        return ['generated_at' => now()->toIso8601String(), 'summary' => $summary, 'machines' => $machines];
    }

    private function displayStatus(IoTGateway $gateway): string
    {
        $silence = $gateway->last_heartbeat_at === null ? null : (int) $gateway->last_heartbeat_at->diffInSeconds(now(), true);

        if (HeartbeatStatus::fromSilence($silence) === HeartbeatStatus::OFFLINE || $gateway->last_machine_status === null) {
            return self::OFFLINE;
        }

        return $gateway->last_machine_status->value;
    }

    private function latestPower(IoTGateway $gateway): ?string
    {
        $value = $gateway->samples()->whereNotNull('instant_power_kw')->orderByDesc('recorded_at')->value('instant_power_kw');

        return $value === null ? null : (string) $value;
    }

    private function latestAlarm(IoTGateway $gateway): ?string
    {
        $row = $gateway->samples()->orderByDesc('recorded_at')->first(['alarm_code']);

        return $row?->alarm_code;
    }
}
