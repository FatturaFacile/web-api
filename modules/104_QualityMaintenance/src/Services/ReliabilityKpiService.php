<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsInstrument;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\InspectionResult;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Models\PlantAssetProfile;

/**
 * Quality and reliability indicators for a period (default: the last 90 days).
 *
 * QMS
 *  - fpy_pct: completed inspections that passed without any failed result / completed inspections.
 *  - pass_rate_pct: (passed + conditionally approved) / completed; fail_rate_pct: rejected / completed.
 *  - copq: actual cost of the non-conformities detected in the period plus the estimated cost of those still open.
 *
 * CMMS (fleet = plant asset profiles that are not decommissioned, N assets; period hours H)
 *  - mtbf_hours = (N * H - downtime of the corrective and breakdown work orders) / number of those work orders completed in the period.
 *  - mttr_hours = average repair time of those work orders (recorded downtime, else started to completed).
 *  - availability_pct = (N * H - total downtime of the completed work orders) / (N * H) * 100, i.e. the plant wide form of (H - downtime) / H.
 *  - pm_compliance_pct = preventive and calibration work orders completed on or before their scheduled date / those scheduled in the period up to today.
 *  - open_breakdown_wo, total_downtime_hours, total_maintenance_cost (sum of total_cost of the work orders completed in the period).
 * The indicators that cannot be computed (no assets, no events) are null, never zero.
 */
final readonly class ReliabilityKpiService
{
    private const int AlertLimit = 100;

    public function __construct(private EightDService $eightD, private InstrumentStatusService $instruments) {}

    /**
     * @return array{from: string, to: string, period_hours: float}
     */
    public function period(?string $from, ?string $to): array
    {
        $end = $to !== null ? CarbonImmutable::parse($to)->endOfDay() : CarbonImmutable::now()->endOfDay();
        $start = $from !== null ? CarbonImmutable::parse($from)->startOfDay() : $end->subDays(89)->startOfDay();

        return ['from' => $start->toDateString(), 'to' => $end->toDateString(), 'period_hours' => round(max(1, $start->diffInSeconds($end, true)) / 3600, 2)];
    }

    /**
     * @return array<string, mixed>
     */
    public function qms(?string $from, ?string $to): array
    {
        $period = $this->period($from, $to);
        $start = CarbonImmutable::parse($period['from'])->startOfDay();
        $end = CarbonImmutable::parse($period['to'])->endOfDay();

        $completed = Inspection::query()->whereIn('status', Inspection::FinalStatuses)->whereBetween('completed_at', [$start, $end]);
        $total = (clone $completed)->count();
        $passed = (clone $completed)->where('status', 'passed')->count();
        $firstPass = (clone $completed)->where('status', 'passed')->whereNotIn('id', InspectionResult::query()->select('inspection_id')->where('outcome', 'fail'))->count();
        $conditional = (clone $completed)->where('status', 'conditionally_approved')->count();
        $rejected = (clone $completed)->where('status', 'rejected')->count();

        $severities = QmsNonconformity::query()->whereIn('status', QmsNonconformity::OpenStatuses)->selectRaw('severity, COUNT(*) as total')->groupBy('severity')->pluck('total', 'severity');
        $capaOverdue = QmsCapaAction::query()->whereIn('status', QmsCapaAction::OpenStatuses)->whereDate('due_date', '<', now()->toDateString())->count();
        $eightD = $this->eightD->overdueCounts();

        $periodNcrs = QmsNonconformity::query()->select('id')->whereBetween('detected_at', [$start->toDateString(), $end->toDateString()]);
        $actual = (float) NcrDetail::query()->whereIn('ncr_id', $periodNcrs)->sum('actual_cost');
        $estimatedOpen = (float) NcrDetail::query()
            ->whereIn('ncr_id', QmsNonconformity::query()->select('id')->whereIn('status', QmsNonconformity::OpenStatuses)->whereBetween('detected_at', [$start->toDateString(), $end->toDateString()]))
            ->sum('estimated_cost');

        $counts = ['calibrated' => 0, 'due_soon' => 0, 'overdue' => 0, 'out_of_service' => 0];
        QmsInstrument::query()->get()->each(function (QmsInstrument $instrument) use (&$counts): void {
            $counts[$this->instruments->statusOf($instrument)]++;
        });

        return [
            'period' => ['from' => $period['from'], 'to' => $period['to']],
            'inspections_completed' => $total,
            'fpy_pct' => $this->pct($firstPass, $total),
            'pass_rate_pct' => $this->pct($passed + $conditional, $total),
            'fail_rate_pct' => $this->pct($rejected, $total),
            'open_ncr_by_severity' => ['minor' => (int) ($severities['minor'] ?? 0), 'major' => (int) ($severities['major'] ?? 0), 'critical' => (int) ($severities['critical'] ?? 0)],
            'overdue_capa_8d' => $capaOverdue + $eightD['reports'] + $eightD['actions'],
            'overdue_capa_8d_breakdown' => ['capa_actions' => $capaOverdue, 'eight_d_reports' => $eightD['reports'], 'eight_d_actions' => $eightD['actions']],
            'copq' => ['actual_cost' => round($actual, 2), 'estimated_open_cost' => round($estimatedOpen, 2), 'total' => round($actual + $estimatedOpen, 2)],
            'instruments_due_soon' => $counts['due_soon'],
            'instruments_overdue' => $counts['overdue'],
            'instruments_out_of_service' => $counts['out_of_service'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function cmms(?string $from, ?string $to): array
    {
        $period = $this->period($from, $to);
        $start = CarbonImmutable::parse($period['from'])->startOfDay();
        $end = CarbonImmutable::parse($period['to'])->endOfDay();
        $hours = (float) $period['period_hours'];

        $completed = MaintenanceWorkOrder::query()->where('status', 'completed')->whereBetween('completed_at', [$start, $end]);
        $failures = (clone $completed)->whereIn('maintenance_type', ['corrective', 'emergency'])->get(['id', 'downtime_hours', 'started_at', 'completed_at']);
        $failureDowntime = (float) $failures->sum(static fn (MaintenanceWorkOrder $workOrder): float => (float) $workOrder->downtime_hours);
        $totalDowntime = (float) (clone $completed)->sum('downtime_hours');

        $assets = PlantAssetProfile::query()->where('operational_status', '!=', 'decommissioned')->count();
        $assets = $assets > 0 ? $assets : (int) MaintenanceWorkOrder::query()->whereBetween('scheduled_date', [$start->toDateString(), $end->toDateString()])->distinct()->count('asset_id');
        $fleetHours = $assets * $hours;

        $repairHours = $failures->map(static function (MaintenanceWorkOrder $workOrder): ?float {
            if ((float) $workOrder->downtime_hours > 0) {
                return (float) $workOrder->downtime_hours;
            }

            return $workOrder->started_at !== null && $workOrder->completed_at !== null ? $workOrder->started_at->diffInMinutes($workOrder->completed_at, true) / 60 : null;
        })->filter(static fn (?float $value): bool => $value !== null);

        $dueUntil = min($end->toDateString(), now()->toDateString());
        $due = MaintenanceWorkOrder::query()->whereIn('maintenance_type', ['preventive', 'calibration'])->where('status', '!=', 'cancelled')
            ->whereBetween('scheduled_date', [$start->toDateString(), $dueUntil]);
        $dueCount = (clone $due)->count();
        $onTime = (clone $due)->where('status', 'completed')->get(['scheduled_date', 'completed_at'])
            ->filter(static fn (MaintenanceWorkOrder $workOrder): bool => $workOrder->completed_at !== null && $workOrder->completed_at->toDateString() <= $workOrder->scheduled_date->toDateString())->count();

        return [
            'period' => ['from' => $period['from'], 'to' => $period['to']],
            'asset_count' => $assets,
            'failures' => $failures->count(),
            'mtbf_hours' => $failures->isNotEmpty() && $fleetHours > 0 ? round(max(0.0, $fleetHours - $failureDowntime) / $failures->count(), 2) : null,
            'mttr_hours' => $repairHours->isNotEmpty() ? round((float) $repairHours->avg(), 2) : null,
            'availability_pct' => $fleetHours > 0 ? round(min(100.0, max(0.0, ($fleetHours - $totalDowntime) / $fleetHours * 100)), 2) : null,
            'pm_compliance_pct' => $this->pct($onTime, $dueCount),
            'open_breakdown_wo' => MaintenanceWorkOrder::query()->where('maintenance_type', 'emergency')->whereIn('status', MaintenanceManagementService::OpenStatuses)->count(),
            'total_downtime_hours' => round($totalDowntime, 2),
            'total_maintenance_cost' => round((float) (clone $completed)->sum('total_cost'), 2),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function overview(?string $from, ?string $to): array
    {
        return ['qms' => $this->qms($from, $to), 'cmms' => $this->cmms($from, $to), 'alerts' => $this->alerts()];
    }

    /**
     * Things that need attention now: overdue calibrations, open critical or high priority breakdown work orders, overdue CAPA and 8D, critical condition readings.
     *
     * @return list<array{type: string, severity: string, label_key: string, reference_id: string, reference_label: string|null, due_date: string|null}>
     */
    public function alerts(): array
    {
        $today = now()->toDateString();
        $alerts = new Collection;

        QmsInstrument::query()->get()->filter(static fn (QmsInstrument $instrument): bool => $instrument->calibrationStatus() === 'overdue')->each(function (QmsInstrument $instrument) use ($alerts): void {
            $alerts->push($this->alert('calibration_overdue', 'high', (string) $instrument->id, $instrument->code, $instrument->next_due_on?->toDateString()));
        });

        MaintenanceWorkOrder::query()->where('maintenance_type', 'emergency')->whereIn('status', MaintenanceManagementService::OpenStatuses)->whereIn('priority', ['critical', 'high'])->orderBy('scheduled_date')->limit(self::AlertLimit)->get()
            ->each(function (MaintenanceWorkOrder $workOrder) use ($alerts): void {
                $alerts->push($this->alert('breakdown_open', $workOrder->priority === 'critical' ? 'critical' : 'high', (string) $workOrder->id, $workOrder->work_order_number, $workOrder->scheduled_date?->toDateString()));
            });

        QmsCapaAction::query()->whereIn('status', QmsCapaAction::OpenStatuses)->whereDate('due_date', '<', $today)->orderBy('due_date')->limit(self::AlertLimit)->get()
            ->each(function (QmsCapaAction $action) use ($alerts): void {
                $alerts->push($this->alert('capa_overdue', 'high', (string) $action->id, $action->number, $action->due_date->toDateString()));
            });

        EightDReport::query()->whereIn('status', EightDReport::ActiveStatuses)->whereDate('target_date', '<', $today)->orderBy('target_date')->limit(self::AlertLimit)->get()
            ->each(function (EightDReport $report) use ($alerts): void {
                $alerts->push($this->alert('eight_d_overdue', 'high', (string) $report->id, $report->number, $report->target_date?->toDateString()));
            });

        ConditionRule::query()->where('is_active', true)->limit(self::AlertLimit)->get()->each(function (ConditionRule $rule) use ($alerts): void {
            $latest = ConditionReading::query()->where('rule_id', $rule->id)->orderByDesc('read_at')->orderByDesc('created_at')->first();

            if ($latest !== null && $latest->status === 'critical') {
                $alerts->push($this->alert('condition_critical', 'critical', (string) $latest->id, $rule->name, $latest->read_at->toDateString()));
            }
        });

        return $alerts->take(self::AlertLimit)->values()->all();
    }

    /**
     * @return array{type: string, severity: string, label_key: string, reference_id: string, reference_label: string|null, due_date: string|null}
     */
    private function alert(string $type, string $severity, string $referenceId, ?string $label, ?string $dueDate): array
    {
        return ['type' => $type, 'severity' => $severity, 'label_key' => 'QMC.ALERT.'.$type, 'reference_id' => $referenceId, 'reference_label' => $label, 'due_date' => $dueDate];
    }

    private function pct(int $part, int $whole): ?float
    {
        return $whole === 0 ? null : round($part / $whole * 100, 2);
    }
}
