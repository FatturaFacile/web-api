<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Compliance;

use Carbon\CarbonInterface;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\IndustrialIot\Models\MachineTelemetrySample;

/**
 * Switzerland: specific energy (kWh per unit and per shift) against the target agreement (EnAW / AEnEC, SvizzeraEnergia) and the IEC 62443 OT/IT
 * security audit trail of the gateways (authentication, encrypted endpoints, command audit log). The reduction target comes from
 * `industrial_iot.ch.enaw_target_reduction_pct`.
 */
final class ChSwissmemSmartFactoryEnergyStrategy extends AbstractComplianceStrategy
{
    public function country(): string
    {
        return 'CH';
    }

    public function profile(): string
    {
        return 'CH';
    }

    public function titleKey(): string
    {
        return 'industrial_iot.reports.ch_title';
    }

    /**
     * @return array{profile: string, country: string, period: array{from: string, to: string}, generated_at: string, summary: array<string, scalar|null>, sections: array<string, mixed>}
     */
    public function report(CarbonInterface $from, CarbonInterface $to): array
    {
        $totals = $this->energy->totals($from, $to);
        $baseline = $this->energy->baseline($from, $to);
        $targetPct = (float) config('industrial_iot.ch.enaw_target_reduction_pct', 2.0);
        $target = $baseline['ex_ante_kwh_per_unit'] > 0 ? round($baseline['ex_ante_kwh_per_unit'] * (1 - $targetPct / 100), 6) : 0.0;
        $perShift = $this->kwhPerShift($from, $to);
        $gateways = IoTGateway::query()->orderBy('code')->get();
        $secured = $gateways->filter(static fn (IoTGateway $g): bool => $g->protocol_type->isEncryptedEndpoint($g->endpoint_url_or_topic) && $g->hasAuthConfig());
        $audit = MachineDownlinkDispatch::query()->whereBetween('dispatched_at', [$from, $to])->count();

        $summary = [
            'kwh_per_unit' => $totals['kwh_per_unit'],
            'kwh_per_shift_avg' => $perShift['average'],
            'target_kwh_per_unit' => $target,
            'target_attained' => $target > 0 && $totals['kwh_per_unit'] > 0 && $totals['kwh_per_unit'] <= $target,
            'iec62443_gateways_total' => $gateways->count(),
            'iec62443_gateways_encrypted' => $secured->count(),
            'command_audit_entries' => $audit,
        ];

        return $this->envelope($from, $to, $summary, [
            'legal_basis' => ['enaw' => 'EnAW / AEnEC target agreement (SvizzeraEnergia)', 'security' => 'IEC 62443'],
            'energy_efficiency' => ['total_kwh' => $totals['kwh'], 'good_parts' => $totals['good_parts'], 'baseline_kwh_per_unit' => $baseline['ex_ante_kwh_per_unit'], 'target_reduction_pct' => $targetPct, 'shifts' => $perShift['shifts']],
            'iec62443_gateways' => $gateways->map(static fn (IoTGateway $g): array => [
                'code' => $g->code,
                'protocol_type' => $g->protocol_type->value,
                'authentication_configured' => $g->hasAuthConfig(),
                'encrypted_endpoint' => $g->protocol_type->isEncryptedEndpoint($g->endpoint_url_or_topic),
                'heartbeat_status' => $g->heartbeat_status->value,
            ])->all(),
            'command_audit' => MachineDownlinkDispatch::query()->whereBetween('dispatched_at', [$from, $to])->orderBy('dispatched_at')->limit(500)->get()->map(static fn (MachineDownlinkDispatch $d): array => [
                'dispatch_id' => $d->id,
                'gateway_id' => $d->gateway_id,
                'dispatched_by_user_id' => $d->dispatched_by_user_id,
                'part_program_code' => $d->part_program_code,
                'dispatch_status' => $d->dispatch_status->value,
                'dispatched_at' => $d->dispatched_at->toIso8601String(),
            ])->all(),
        ]);
    }

    /**
     * Energy per shift (samples without a shift are grouped by calendar day).
     *
     * @return array{average: float, shifts: list<array{shift: string, kwh: float}>}
     */
    private function kwhPerShift(CarbonInterface $from, CarbonInterface $to): array
    {
        $buckets = [];

        MachineTelemetrySample::query()->whereBetween('recorded_at', [$from, $to])->orderBy('recorded_at')->select(['shift_id', 'recorded_at', 'energy_delta_kwh'])->chunk(2000, function ($chunk) use (&$buckets): void {
            foreach ($chunk as $sample) {
                $key = $sample->shift_id ?? $sample->recorded_at->toDateString();
                $buckets[$key] = ($buckets[$key] ?? 0.0) + (float) $sample->energy_delta_kwh;
            }
        });

        $shifts = [];

        foreach ($buckets as $key => $kwh) {
            $shifts[] = ['shift' => (string) $key, 'kwh' => round($kwh, 4)];
        }

        return ['average' => $buckets === [] ? 0.0 : round(array_sum($buckets) / count($buckets), 4), 'shifts' => $shifts];
    }
}
