<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\PrivateSecurityVigilance\Domain\Enums\PatrolRecurrence;

/**
 * Ordered inspection round of a site.
 *
 * @property string|null $site_id
 * @property string $tour_code
 * @property string $name
 * @property string|null $route_description
 * @property string $scheduled_start_time
 * @property int $expected_duration_minutes
 * @property PatrolRecurrence $recurrence
 * @property int $tolerance_minutes
 * @property bool $is_active
 * @property Collection<int, PatrolTourCheckpoint> $checkpoints
 * @property Site|null $site
 */
final class PatrolTour extends BaseEnterpriseModel
{
    protected $table = 'psv_patrol_tours';

    protected function casts(): array
    {
        return [
            'recurrence' => PatrolRecurrence::class,
            'is_active' => 'boolean',
            'tolerance_minutes' => 'integer',
            'expected_duration_minutes' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<Site, $this>
     */
    public function site(): BelongsTo
    {
        return $this->belongsTo(Site::class, 'site_id');
    }

    /**
     * @return HasMany<PatrolTourCheckpoint, $this>
     */
    public function checkpoints(): HasMany
    {
        return $this->hasMany(PatrolTourCheckpoint::class, 'patrol_tour_id');
    }
}
