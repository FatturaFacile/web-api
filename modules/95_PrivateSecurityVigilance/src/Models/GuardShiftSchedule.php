<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;

/**
 * Shift of a guard on a site.
 *
 * @property string|null $customer_id
 * @property string|null $site_id
 * @property string $security_guard_id
 * @property string|null $vehicle_code
 * @property string|null $patrol_tour_id
 * @property ServiceType $service_type
 * @property Carbon $scheduled_start_at
 * @property Carbon $scheduled_end_at
 * @property Carbon|null $actual_start_at
 * @property Carbon|null $actual_end_at
 * @property bool $requires_armed_guard
 * @property ShiftStatus $shift_status
 * @property bool $man_down_alert_active
 * @property Carbon|null $man_down_triggered_at
 * @property string|null $man_down_acknowledged_by
 * @property Carbon|null $man_down_acknowledged_at
 * @property string|null $handover_notes
 * @property SecurityGuard $securityGuard
 * @property Site|null $site
 * @property PatrolTour|null $tour
 */
final class GuardShiftSchedule extends BaseEnterpriseModel
{
    protected $table = 'psv_guard_shift_schedules';

    protected function casts(): array
    {
        return [
            'service_type' => ServiceType::class,
            'shift_status' => ShiftStatus::class,
            'scheduled_start_at' => 'datetime',
            'scheduled_end_at' => 'datetime',
            'actual_start_at' => 'datetime',
            'actual_end_at' => 'datetime',
            'requires_armed_guard' => 'boolean',
            'man_down_alert_active' => 'boolean',
            'man_down_triggered_at' => 'datetime',
            'man_down_acknowledged_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<SecurityGuard, $this>
     */
    public function securityGuard(): BelongsTo
    {
        return $this->belongsTo(SecurityGuard::class, 'security_guard_id');
    }

    /**
     * @return BelongsTo<Site, $this>
     */
    public function site(): BelongsTo
    {
        return $this->belongsTo(Site::class, 'site_id');
    }

    /**
     * @return BelongsTo<PatrolTour, $this>
     */
    public function tour(): BelongsTo
    {
        return $this->belongsTo(PatrolTour::class, 'patrol_tour_id');
    }
}
