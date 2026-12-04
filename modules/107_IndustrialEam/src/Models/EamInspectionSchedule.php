<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;

/**
 * Statutory periodic inspection of an asset (pressure equipment, lifting equipment, earthing, machine register): the interval and the next due date.
 *
 * @property string $asset_id
 * @property Jurisdiction $jurisdiction
 * @property string $inspection_type
 * @property string|null $regulation_reference
 * @property string|null $inspecting_body
 * @property int $interval_months
 * @property CarbonInterface|null $last_inspected_on
 * @property CarbonInterface|null $next_due_on
 * @property bool $is_active
 */
final class EamInspectionSchedule extends BaseEnterpriseModel
{
    protected $table = 'ieam_inspection_schedules';

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'interval_months' => 'integer',
            'last_inspected_on' => 'date',
            'next_due_on' => 'date',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<EamAsset, $this>
     */
    public function asset(): BelongsTo
    {
        return $this->belongsTo(EamAsset::class, 'asset_id');
    }
}
