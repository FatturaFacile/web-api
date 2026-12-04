<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Queries;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Modules\IndustrialIot\Domain\Services\OeeCalculator;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineTelemetrySample;
use Modules\Manufacturing\Models\MfgProductionOrder;

/**
 * Energy read models: consumption and allocated cost per work order, the kW load trend and the specific energy (kWh per good unit) used by the
 * dashboard and by the compliance strategies.
 */
final class EnergyQueries
{
    /**
     * @return array{kwh: float, energy_cost: float, good_parts: int, kwh_per_unit: float, avg_kw: float, peak_kw: float}
     */
    public function totals(CarbonInterface $from, CarbonInterface $to, ?string $workOrderId = null, ?string $workCenterId = null): array
    {
        $query = $this->samples($from, $to, $workOrderId, $workCenterId);
        $kwh = 0.0;
        $cost = 0.0;
        $good = 0.0;
        $kwSum = 0.0;
        $kwCount = 0;
        $peak = 0.0;
        $rates = IoTGateway::query()->pluck('kwh_unit_cost_rate', 'id');

        $query->orderBy('recorded_at')->select(['gateway_id', 'energy_delta_kwh', 'good_parts_delta', 'instant_power_kw'])->chunk(2000, function ($chunk) use (&$kwh, &$cost, &$good, &$kwSum, &$kwCount, &$peak, $rates): void {
            foreach ($chunk as $sample) {
                $delta = (float) $sample->energy_delta_kwh;
                $kwh += $delta;
                $cost += $delta * (float) ($rates[$sample->gateway_id] ?? 0);
                $good += (float) $sample->good_parts_delta;

                if ($sample->instant_power_kw !== null) {
                    $kw = (float) $sample->instant_power_kw;
                    $kwSum += $kw;
                    $kwCount++;
                    $peak = max($peak, $kw);
                }
            }
        });

        return [
            'kwh' => round($kwh, 4),
            'energy_cost' => round($cost, 4),
            'good_parts' => (int) round($good),
            'kwh_per_unit' => OeeCalculator::kwhPerUnit($kwh, (int) round($good)),
            'avg_kw' => $kwCount > 0 ? round($kwSum / $kwCount, 4) : 0.0,
            'peak_kw' => round($peak, 4),
        ];
    }

    /**
     * @return list<array{work_order_id: string, order_number: string|null, kwh: float, energy_cost: float, good_parts: int, kwh_per_unit: float}>
     */
    public function perWorkOrder(CarbonInterface $from, CarbonInterface $to, ?string $workOrderId = null, ?string $workCenterId = null): array
    {
        $rates = IoTGateway::query()->pluck('kwh_unit_cost_rate', 'id');
        $rows = [];

        $this->samples($from, $to, $workOrderId, $workCenterId)->whereNotNull('work_order_id')->orderBy('recorded_at')
            ->select(['gateway_id', 'work_order_id', 'energy_delta_kwh', 'good_parts_delta'])
            ->chunk(2000, function ($chunk) use (&$rows, $rates): void {
                foreach ($chunk as $sample) {
                    $id = (string) $sample->work_order_id;
                    $rows[$id] ??= ['kwh' => 0.0, 'cost' => 0.0, 'good' => 0.0];
                    $rows[$id]['kwh'] += (float) $sample->energy_delta_kwh;
                    $rows[$id]['cost'] += (float) $sample->energy_delta_kwh * (float) ($rates[$sample->gateway_id] ?? 0);
                    $rows[$id]['good'] += (float) $sample->good_parts_delta;
                }
            });

        $numbers = MfgProductionOrder::query()->whereIn('id', array_keys($rows))->pluck('order_number', 'id');
        $result = [];

        foreach ($rows as $id => $row) {
            $good = (int) round($row['good']);
            $result[] = [
                'work_order_id' => (string) $id,
                'order_number' => $numbers[$id] ?? null,
                'kwh' => round($row['kwh'], 4),
                'energy_cost' => round($row['cost'], 4),
                'good_parts' => $good,
                'kwh_per_unit' => OeeCalculator::kwhPerUnit($row['kwh'], $good),
            ];
        }

        usort($result, static fn (array $a, array $b): int => $b['kwh'] <=> $a['kwh']);

        return $result;
    }

    /**
     * Instantaneous power over time, averaged into at most `$points` buckets.
     *
     * @return list<array{recorded_at: string, kw: float}>
     */
    public function loadTrend(CarbonInterface $from, CarbonInterface $to, ?string $workOrderId = null, ?string $workCenterId = null, int $points = 96): array
    {
        $samples = $this->samples($from, $to, $workOrderId, $workCenterId)->whereNotNull('instant_power_kw')->orderBy('recorded_at')->get(['recorded_at', 'instant_power_kw']);

        if ($samples->isEmpty()) {
            return [];
        }

        $bucketSize = max(1, (int) ceil($samples->count() / $points));
        $trend = [];

        foreach ($samples->chunk($bucketSize) as $bucket) {
            $trend[] = [
                'recorded_at' => $bucket->first()->recorded_at->toIso8601String(),
                'kw' => round($bucket->avg(static fn (MachineTelemetrySample $s): float => (float) $s->instant_power_kw), 4),
            ];
        }

        return $trend;
    }

    /**
     * Ex-ante baseline (the period of the same length before `$from`) against the ex-post period: kWh per good unit and the reduction in percent.
     *
     * @return array{ex_ante_kwh_per_unit: float, ex_post_kwh_per_unit: float, reduction_pct: float}
     */
    public function baseline(CarbonInterface $from, CarbonInterface $to, ?string $workCenterId = null): array
    {
        $length = max(1, (int) $from->diffInSeconds($to, true));
        $exAnteFrom = $from->copy()->subSeconds($length);

        $exAnte = $this->totals($exAnteFrom, $from->copy()->subSecond(), null, $workCenterId)['kwh_per_unit'];
        $exPost = $this->totals($from, $to, null, $workCenterId)['kwh_per_unit'];
        $reduction = $exAnte > 0 && $exPost > 0 ? round(($exAnte - $exPost) / $exAnte * 100, 2) : 0.0;

        return ['ex_ante_kwh_per_unit' => $exAnte, 'ex_post_kwh_per_unit' => $exPost, 'reduction_pct' => $reduction];
    }

    /**
     * @return Builder<MachineTelemetrySample>
     */
    private function samples(CarbonInterface $from, CarbonInterface $to, ?string $workOrderId, ?string $workCenterId)
    {
        return MachineTelemetrySample::query()
            ->whereBetween('recorded_at', [$from, $to])
            ->when($workOrderId !== null, static fn ($q) => $q->where('work_order_id', $workOrderId))
            ->when($workCenterId !== null, static fn ($q) => $q->where('work_center_id', $workCenterId));
    }
}
