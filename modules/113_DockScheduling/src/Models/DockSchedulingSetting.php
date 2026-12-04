<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Tenant settings of the module: grace period of the demurrage audit, tolerance on the arrival time and lifetime of the carrier link.
 *
 * @property string $id
 * @property int $grace_period_minutes
 * @property int $late_arrival_tolerance_minutes
 * @property int $booking_link_ttl_hours
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 */
final class DockSchedulingSetting extends BaseEnterpriseModel
{
    protected $table = 'dock_scheduling_settings';

    protected function casts(): array
    {
        return [
            'grace_period_minutes' => 'integer',
            'late_arrival_tolerance_minutes' => 'integer',
            'booking_link_ttl_hours' => 'integer',
        ];
    }
}
