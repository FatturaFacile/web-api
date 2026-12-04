<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Compliance;

use Carbon\CarbonInterface;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\IndustrialIot\Models\MachineTelemetrySample;

/**
 * Italy: evidence for Allegato A of Legge 232/2016 (Industria 4.0: remote loading of instructions / part programs and automatic reading of the
 * machine state, i.e. the bidirectional interconnection) and for the Piano Transizione 5.0 (DL 19/2024: measured energy reduction ex-ante vs ex-post).
 * The report is the technical evidence annexed to the sworn technical appraisal (perizia tecnica asseverata) for MIMIT / Agenzia delle Entrate checks.
 *
 * The tax credit brackets are the process-level energy reduction thresholds of the first investment tier and are indicative: the appraiser confirms
 * the bracket that applies to the investment.
 */
final class ItIndustria40Transizione50PeriziaStrategy extends AbstractComplianceStrategy
{
    /** Process energy reduction (%) => tax credit rate (%), highest first. */
    private const array CREDIT_BRACKETS = [15.0 => 45, 10.0 => 40, 5.0 => 35];

    /** Most pairs listed in the report (the count in the summary is complete). */
    private const int MAX_PAIRS = 500;

    public function country(): string
    {
        return 'IT';
    }

    public function profile(): string
    {
        return 'IT';
    }

    public function titleKey(): string
    {
        return 'industrial_iot.reports.it_title';
    }

    /**
     * @return array{profile: string, country: string, period: array{from: string, to: string}, generated_at: string, summary: array<string, scalar|null>, sections: array<string, mixed>}
     */
    public function report(CarbonInterface $from, CarbonInterface $to): array
    {
        $pairs = $this->interconnectionPairs($from, $to);
        $baseline = $this->energy->baseline($from, $to);
        $totals = $this->energy->totals($from, $to);

        $summary = [
            'interconnection_pairs_count' => count($pairs),
            'baseline_kwh_per_unit' => $baseline['ex_ante_kwh_per_unit'],
            'current_kwh_per_unit' => $baseline['ex_post_kwh_per_unit'],
            'energy_reduction_pct' => $baseline['reduction_pct'],
            'tax_credit_bracket_pct' => self::creditBracket($baseline['reduction_pct']),
            'total_kwh' => $totals['kwh'],
            'downlink_count' => MachineDownlinkDispatch::query()->whereBetween('dispatched_at', [$from, $to])->count(),
            'uplink_count' => MachineTelemetrySample::query()->whereBetween('recorded_at', [$from, $to])->count(),
        ];

        return $this->envelope($from, $to, $summary, [
            'legal_basis' => ['allegato_a' => 'Legge 232/2016 Allegato A', 'transizione_50' => 'DL 19/2024 (Piano Transizione 5.0)'],
            'interconnection_proof' => array_slice($pairs, 0, self::MAX_PAIRS),
            'energy_baseline' => $baseline + ['total_kwh' => $totals['kwh'], 'energy_cost' => $totals['energy_cost']],
            'gateways' => IoTGateway::query()->orderBy('code')->get()->map(static fn (IoTGateway $g): array => [
                'code' => $g->code,
                'protocol_type' => $g->protocol_type->value,
                'endpoint' => $g->endpoint_url_or_topic,
                'mapped_nodes' => count(array_filter($g->node_mappings ?? [])),
            ])->all(),
        ]);
    }

    /** Tax credit rate of the first investment tier for a measured process energy reduction (0 = below the first bracket). */
    public static function creditBracket(float $reductionPct): int
    {
        foreach (self::CREDIT_BRACKETS as $threshold => $rate) {
            if ($reductionPct >= $threshold) {
                return $rate;
            }
        }

        return 0;
    }

    /**
     * Pairs every downlink command with the first uplink sample the same machine sent after it: the proof that the machine received the instruction
     * and answered with its state / production (bidirectional interconnection).
     *
     * @return list<array<string, mixed>>
     */
    private function interconnectionPairs(CarbonInterface $from, CarbonInterface $to): array
    {
        $pairs = [];

        MachineDownlinkDispatch::query()->whereBetween('dispatched_at', [$from, $to])->orderBy('dispatched_at')->chunk(500, function ($dispatches) use (&$pairs): void {
            foreach ($dispatches as $dispatch) {
                $uplink = MachineTelemetrySample::query()
                    ->where('gateway_id', $dispatch->gateway_id)
                    ->where('recorded_at', '>=', $dispatch->dispatched_at)
                    ->orderBy('recorded_at')
                    ->first(['recorded_at', 'machine_status']);

                if ($uplink === null) {
                    continue;
                }

                $pairs[] = [
                    'dispatch_id' => $dispatch->id,
                    'gateway_id' => $dispatch->gateway_id,
                    'work_order_id' => $dispatch->work_order_id,
                    'part_program_code' => $dispatch->part_program_code,
                    'protocol' => $dispatch->protocol_used->value,
                    'dispatch_status' => $dispatch->dispatch_status->value,
                    'dispatched_at' => $dispatch->dispatched_at->toIso8601String(),
                    'acknowledged_at' => $dispatch->acknowledged_at?->toIso8601String(),
                    'first_uplink_at' => $uplink->recorded_at->toIso8601String(),
                    'first_uplink_status' => $uplink->machine_status->value,
                    'latency_seconds' => (int) $dispatch->dispatched_at->diffInSeconds($uplink->recorded_at, true),
                ];
            }
        });

        return $pairs;
    }
}
