<?php

declare(strict_types=1);

namespace Modules\Cmms\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Cmms\Domain\Enums\ReadingSource;

/**
 * One reading of the usage meter of an asset (manual entry, IoT gateway or MES).
 *
 * @property ReadingSource $source
 * @property float $reading_value
 * @property float $delta
 * @property CarbonInterface $recorded_at
 */
final class CmmsMeterReading extends BaseEnterpriseModel
{
    protected $table = 'cmms_meter_readings';

    protected function casts(): array
    {
        return [
            'source' => ReadingSource::class,
            'reading_value' => 'float',
            'delta' => 'float',
            'recorded_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<CmmsAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(CmmsAsset::class, 'asset_id');
    }
}
