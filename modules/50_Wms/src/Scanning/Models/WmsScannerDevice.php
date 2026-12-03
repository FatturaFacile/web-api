<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;

/**
 * A handheld, wearable, RFID reader or phone registered to scan: its driver, its profile, the warehouse and operator it is
 * assigned to and the telemetry of its last heartbeat.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $warehouse_id
 * @property string|null $warehouse_zone_id
 * @property string|null $profile_id
 * @property string|null $assigned_user_id
 * @property string $device_uid
 * @property string $name
 * @property string $vendor_driver
 * @property string|null $model
 * @property string|null $os_version
 * @property string|null $app_version
 * @property string $status
 * @property int|null $battery_level
 * @property bool $is_charging
 * @property string|null $connectivity
 * @property string|null $last_ip
 * @property Carbon|null $registered_at
 * @property Carbon|null $last_heartbeat_at
 * @property array<string, mixed>|null $telemetry
 */
final class WmsScannerDevice extends BaseEnterpriseModel
{
    public const string STATUS_ACTIVE = 'active';

    public const string STATUS_INACTIVE = 'inactive';

    public const string STATUS_RETIRED = 'retired';

    protected $table = 'wms_scanner_devices';

    protected function casts(): array
    {
        return [
            'battery_level' => 'integer',
            'is_charging' => 'boolean',
            'registered_at' => 'datetime',
            'last_heartbeat_at' => 'datetime',
            'telemetry' => 'array',
        ];
    }

    /**
     * @return BelongsTo<WmsScannerProfile, $this>
     */
    public function profile(): BelongsTo
    {
        return $this->belongsTo(WmsScannerProfile::class, 'profile_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * Whether the device sent a heartbeat within the given minutes.
     */
    public function isOnline(int $withinMinutes): bool
    {
        return $this->last_heartbeat_at !== null && $this->last_heartbeat_at->greaterThanOrEqualTo(now()->subMinutes($withinMinutes));
    }
}
