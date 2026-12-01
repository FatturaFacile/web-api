<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Audit trail of a manual edit of an MPS cell: the old and new value, the zone and, for a frozen bucket, the management
 * override and its note.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $mps_time_bucket_id
 * @property string $mps_item_schedule_id
 * @property string $field
 * @property string|null $old_value
 * @property string|null $new_value
 * @property string $time_fence_zone
 * @property bool $management_override
 * @property string|null $reason
 * @property string|null $user_id
 */
final class MpsOverrideLog extends BaseEnterpriseModel
{
    protected $table = 'mps_override_logs';

    protected function casts(): array
    {
        return ['old_value' => 'decimal:4', 'new_value' => 'decimal:4', 'management_override' => 'boolean'];
    }
}
