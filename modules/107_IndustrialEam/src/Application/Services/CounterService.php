<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialEam\Domain\Enums\CounterSource;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Events\CountersRecorded;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamCounterReading;

/**
 * Counter ingestion: running hours and production strokes (absolute value or increment, from the operator, the MES, an IoT gateway or the API) and the
 * latest IoT metrics. A counter never goes back. Every ingestion is logged and triggers the evaluation of the preventive plans of the asset.
 */
final class CounterService
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function record(string $assetId, array $data, ?string $userId): EamAsset
    {
        $asset = DB::transaction(function () use ($assetId, $data, $userId): EamAsset {
            $asset = EamAsset::query()->lockForUpdate()->findOrFail($assetId);

            $hours = $this->resolve($asset->running_hours_counter, $data['running_hours'] ?? null, $data['running_hours_delta'] ?? null, 'running_hours');
            $strokes = (int) $this->resolve((float) $asset->cycles_stroke_counter, $data['cycles_stroke'] ?? null, $data['cycles_stroke_delta'] ?? null, 'cycles_stroke');
            $metrics = $this->mergeMetrics($asset->iot_metrics_json ?? [], (array) ($data['iot_metrics'] ?? []));
            $recordedAt = isset($data['recorded_at']) ? CarbonImmutable::parse((string) $data['recorded_at']) : CarbonImmutable::now();

            EamCounterReading::query()->create([
                'asset_id' => $asset->id,
                'source' => $data['source'] ?? CounterSource::Manual->value,
                'running_hours' => $hours,
                'cycles_stroke' => $strokes,
                'iot_metrics_json' => $data['iot_metrics'] ?? null,
                'recorded_at' => $recordedAt,
                'created_by' => $userId,
            ]);

            $asset->forceFill([
                'running_hours_counter' => $hours,
                'cycles_stroke_counter' => $strokes,
                'iot_metrics_json' => $metrics === [] ? null : $metrics,
                'last_counter_at' => $recordedAt,
                'updated_by' => $userId,
            ])->save();

            return $asset;
        });

        event(new CountersRecorded((string) $asset->id));

        return $asset;
    }

    /**
     * The new absolute value of a counter: the given absolute value (never lower than the current one) or the current value plus the increment.
     */
    private function resolve(float $current, mixed $absolute, mixed $delta, string $counter): float
    {
        if ($absolute !== null) {
            if ((float) $absolute < $current) {
                throw EamRuleViolation::because('counter_decrease', ['counter' => $counter, 'current' => $current, 'given' => (float) $absolute]);
            }

            return (float) $absolute;
        }

        if ($delta !== null) {
            if ((float) $delta < 0) {
                throw EamRuleViolation::because('counter_decrease', ['counter' => $counter, 'current' => $current, 'given' => $current + (float) $delta]);
            }

            return $current + (float) $delta;
        }

        return $current;
    }

    /**
     * @param  array<string, float|int>  $current
     * @param  array<array-key, mixed>  $incoming
     * @return array<string, float|int>
     */
    private function mergeMetrics(array $current, array $incoming): array
    {
        foreach ($incoming as $key => $value) {
            if (is_numeric($value)) {
                $current[(string) $key] = $value + 0;
            }
        }

        return $current;
    }
}
