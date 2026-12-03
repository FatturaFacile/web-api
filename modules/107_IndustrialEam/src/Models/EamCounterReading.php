<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\IndustrialEam\Domain\Enums\CounterSource;

/**
 * One ingestion of the counters of an asset (manual input, MES, IoT gateway or API): the absolute values after the reading.
 *
 * @property string $asset_id
 * @property CounterSource $source
 * @property float|null $running_hours
 * @property int|null $cycles_stroke
 * @property array<string, float|int>|null $iot_metrics_json
 * @property CarbonInterface $recorded_at
 */
final class EamCounterReading extends BaseEnterpriseModel
{
    protected $table = 'ieam_counter_readings';

    protected function casts(): array
    {
        return [
            'source' => CounterSource::class,
            'running_hours' => 'float',
            'cycles_stroke' => 'integer',
            'iot_metrics_json' => 'array',
            'recorded_at' => 'datetime',
        ];
    }
}
