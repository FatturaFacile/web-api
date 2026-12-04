<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * One execution of the seasonal tire and inspection campaign (scheduler or manual).
 *
 * @property CarbonInterface $run_date
 * @property string $trigger
 * @property bool $dry_run
 * @property int $candidates_count
 * @property int $dispatched_count
 * @property int $skipped_count
 * @property int $failed_count
 * @property CarbonInterface $started_at
 * @property CarbonInterface|null $finished_at
 * @property string|null $triggered_by
 */
final class CampaignRun extends BaseEnterpriseModel
{
    protected $table = 'wts_campaign_runs';

    protected function casts(): array
    {
        return [
            'run_date' => 'date',
            'dry_run' => 'boolean',
            'started_at' => 'datetime',
            'finished_at' => 'datetime',
            'candidates_count' => 'integer',
            'dispatched_count' => 'integer',
            'skipped_count' => 'integer',
            'failed_count' => 'integer',
        ];
    }

    /** @return HasMany<CampaignDispatch, $this> */
    public function dispatches(): HasMany
    {
        return $this->hasMany(CampaignDispatch::class, 'campaign_run_id');
    }
}
