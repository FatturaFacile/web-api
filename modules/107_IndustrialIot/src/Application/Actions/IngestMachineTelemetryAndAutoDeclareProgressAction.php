<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Actions;

use Illuminate\Support\Facades\DB;
use Modules\IndustrialIot\Application\Data\TelemetrySampleData;
use Modules\IndustrialIot\Application\Services\OeeSnapshotService;
use Modules\IndustrialIot\Application\Services\StopEventTracker;
use Modules\IndustrialIot\Application\Services\WorkOrderTelemetryPosting;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Services\OeeCalculator;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineTelemetrySample;
use Modules\IndustrialIot\Models\RealtimeOeeSnapshot;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Models\MfgShiftInstance;

/**
 * Uplink: ingests single samples or high frequency batches from an edge collector.
 *
 *  - idempotent: a sample already stored (same key) is skipped, so collectors can safely replay their buffer after an outage; samples older than the
 *    last processed one are rejected as out of order;
 *  - derives the deltas of good / scrap parts and energy from the cumulative controller counters (a counter that went down is a reset);
 *  - declares the produced and scrapped quantities on the active production order and allocates the energy cost to it;
 *  - runs the stop state machine (stop events, micro-stops, operator reason) and refreshes the OEE snapshot;
 *  - updates the heartbeat of the gateway.
 */
final class IngestMachineTelemetryAndAutoDeclareProgressAction
{
    /** Longest interval over which the instantaneous power is integrated when the controller sends no energy counter. */
    private const int POWER_INTEGRATION_CAP_SECONDS = 3600;

    public function __construct(
        private readonly StopEventTracker $stops,
        private readonly WorkOrderTelemetryPosting $posting,
        private readonly OeeSnapshotService $oee,
    ) {}

    /**
     * @param  list<TelemetrySampleData>  $samples
     * @return array{accepted: int, duplicates: int, out_of_order: int, snapshot: RealtimeOeeSnapshot|null}
     */
    public function execute(IoTGateway $gateway, array $samples): array
    {
        usort($samples, static fn (TelemetrySampleData $a, TelemetrySampleData $b): int => $a->recordedAt <=> $b->recordedAt);

        return DB::transaction(function () use ($gateway, $samples): array {
            /** @var IoTGateway $gateway */
            $gateway = IoTGateway::query()->lockForUpdate()->findOrFail($gateway->id);
            $accepted = 0;
            $duplicates = 0;
            $outOfOrder = 0;
            $latest = null;

            foreach ($samples as $sample) {
                $key = $sample->key($gateway->id);

                if (MachineTelemetrySample::query()->where('gateway_id', $gateway->id)->where('sample_key', $key)->exists()) {
                    $duplicates++;

                    continue;
                }

                if ($gateway->last_sample_at !== null && $sample->recordedAt->lessThan($gateway->last_sample_at)) {
                    $outOfOrder++;

                    continue;
                }

                $this->ingestOne($gateway, $sample, $key);
                $accepted++;
                $latest = $sample;
            }

            $gateway->forceFill([
                'heartbeat_status' => HeartbeatStatus::ONLINE->value,
                'last_heartbeat_at' => now(),
            ])->save();

            $snapshot = $latest !== null ? $this->oee->refresh($gateway, $latest->recordedAt) : null;

            return ['accepted' => $accepted, 'duplicates' => $duplicates, 'out_of_order' => $outOfOrder, 'snapshot' => $snapshot];
        });
    }

    /**
     * Heartbeat without telemetry (the collector is alive, the machine is silent).
     */
    public function heartbeat(IoTGateway $gateway): IoTGateway
    {
        $gateway->forceFill(['heartbeat_status' => HeartbeatStatus::ONLINE->value, 'last_heartbeat_at' => now()])->save();

        return $gateway->refresh();
    }

    private function ingestOne(IoTGateway $gateway, TelemetrySampleData $sample, string $key): void
    {
        $goodDelta = $sample->goodDelta ?? $this->counterDelta($gateway->last_good_counter, $sample->goodCounter);
        $scrapDelta = $sample->scrapDelta ?? $this->counterDelta($gateway->last_scrap_counter, $sample->scrapCounter);
        $energyDelta = $this->energyDelta($gateway, $sample);

        $workOrderId = $this->resolveWorkOrderId($gateway, $sample);
        $shiftId = $this->resolveShiftId($gateway, $sample);
        $previousStatus = $gateway->last_machine_status;

        MachineTelemetrySample::query()->create([
            'tenant_id' => $gateway->tenant_id,
            'gateway_id' => $gateway->id,
            'work_center_id' => $gateway->work_center_id,
            'work_order_id' => $workOrderId,
            'shift_id' => $shiftId,
            'sample_key' => $key,
            'recorded_at' => $sample->recordedAt,
            'machine_status' => $sample->status->value,
            'good_parts_delta' => $goodDelta,
            'scrap_parts_delta' => $scrapDelta,
            'instant_power_kw' => $sample->powerKw,
            'cumulative_energy_kwh' => $sample->energyKwh,
            'energy_delta_kwh' => $energyDelta,
            'alarm_code' => $sample->alarmCode,
            'raw_payload' => $sample->raw,
        ]);

        $this->stops->track($gateway, $previousStatus, $sample->status, $sample->recordedAt, $workOrderId, $shiftId);

        if ($workOrderId !== null) {
            $this->posting->post($workOrderId, $goodDelta, $scrapDelta, OeeCalculator::energyCost($energyDelta, (float) $gateway->kwh_unit_cost_rate));
        }

        $gateway->forceFill([
            'last_machine_status' => $sample->status->value,
            'last_sample_at' => $sample->recordedAt,
            'last_good_counter' => $sample->goodCounter ?? $gateway->last_good_counter,
            'last_scrap_counter' => $sample->scrapCounter ?? $gateway->last_scrap_counter,
            'last_energy_kwh' => $sample->energyKwh ?? $gateway->last_energy_kwh,
            'current_work_order_id' => $workOrderId,
            'current_part_program_code' => $sample->partProgramCode ?? $gateway->current_part_program_code,
        ])->save();
    }

    /** The first reading is the baseline (0); a counter that went down was reset, so the new value is the production since the reset. */
    private function counterDelta(string|float|null $last, ?float $current): float
    {
        if ($current === null || $last === null) {
            return 0.0;
        }

        $last = (float) $last;

        return round($current >= $last ? $current - $last : $current, 4);
    }

    private function energyDelta(IoTGateway $gateway, TelemetrySampleData $sample): float
    {
        if ($sample->energyKwh !== null) {
            return $this->counterDelta($gateway->last_energy_kwh, $sample->energyKwh);
        }

        // No energy counter: integrate the instantaneous power over the time since the previous sample.
        if ($sample->powerKw === null || $gateway->last_sample_at === null) {
            return 0.0;
        }

        $seconds = min(self::POWER_INTEGRATION_CAP_SECONDS, max(0, (int) $gateway->last_sample_at->diffInSeconds($sample->recordedAt, true)));

        return round($sample->powerKw * $seconds / 3600, 4);
    }

    private function resolveWorkOrderId(IoTGateway $gateway, TelemetrySampleData $sample): ?string
    {
        if ($sample->workOrderNumber === null) {
            return $gateway->current_work_order_id;
        }

        $order = MfgProductionOrder::query()->where('order_number', $sample->workOrderNumber)->first();

        return $order?->id ?? $gateway->current_work_order_id;
    }

    private function resolveShiftId(IoTGateway $gateway, TelemetrySampleData $sample): ?string
    {
        if ($gateway->work_center_id === null) {
            return null;
        }

        return MfgShiftInstance::query()
            ->where('scope_id', $gateway->work_center_id)
            ->where('starts_at', '<=', $sample->recordedAt)
            ->where('ends_at', '>', $sample->recordedAt)
            ->value('id');
    }
}
