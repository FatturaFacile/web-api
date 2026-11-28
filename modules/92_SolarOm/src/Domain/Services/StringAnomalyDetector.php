<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Services;

/**
 * Real-time lost production: compares the DC current of the sibling strings that share an MPPT tracker and takes the strings
 * of a faulty or curtailed inverter as lost in full. Pure.
 */
final class StringAnomalyDetector
{
    /**
     * @param  list<array{id: string, code: string, mppt_id: string|null, inverter_id: string|null, current: float|null, kwp: float}>  $strings
     * @param  array<string, string>  $inverterStatus  inverter id => status
     * @return list<array{string_id: string, code: string, reason: string, deviation_percent: float, lost_kw: float}>
     */
    public function detect(array $strings, array $inverterStatus, float $thresholdPercent, float $irradianceKwM2): array
    {
        $anomalies = [];
        $byMppt = [];

        foreach ($strings as $string) {
            $status = $string['inverter_id'] !== null ? ($inverterStatus[$string['inverter_id']] ?? 'operational') : 'operational';

            if ($status === 'fault') {
                $anomalies[$string['id']] = ['string_id' => $string['id'], 'code' => $string['code'], 'reason' => 'inverter_outage', 'deviation_percent' => 100.0, 'lost_kw' => round($string['kwp'] * $irradianceKwM2, 3)];

                continue;
            }

            if ($status === 'curtailed_dso' || $status === 'maintenance') {
                continue;
            }

            if ($string['current'] !== null && $string['mppt_id'] !== null) {
                $byMppt[$string['mppt_id']][] = $string;
            }
        }

        foreach ($byMppt as $siblings) {
            if (count($siblings) < 2) {
                continue;
            }

            $median = $this->median(array_column($siblings, 'current'));

            if ($median <= 0.0) {
                continue;
            }

            foreach ($siblings as $string) {
                $deviation = ($median - (float) $string['current']) / $median * 100.0;

                if ($deviation > $thresholdPercent) {
                    $anomalies[$string['id']] = [
                        'string_id' => $string['id'],
                        'code' => $string['code'],
                        'reason' => (float) $string['current'] <= 0.0 ? 'open_string' : 'current_deviation',
                        'deviation_percent' => round($deviation, 2),
                        'lost_kw' => round($string['kwp'] * $irradianceKwM2 * $deviation / 100.0, 3),
                    ];
                }
            }
        }

        return array_values($anomalies);
    }

    /**
     * @param  list<float>  $values
     */
    public function median(array $values): float
    {
        sort($values);
        $count = count($values);

        if ($count === 0) {
            return 0.0;
        }

        $middle = intdiv($count, 2);

        return $count % 2 === 1 ? (float) $values[$middle] : ((float) $values[$middle - 1] + (float) $values[$middle]) / 2.0;
    }
}
