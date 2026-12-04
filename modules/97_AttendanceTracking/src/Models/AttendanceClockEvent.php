<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\TimeEntryStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Domain\ValueObjects\PunchEvent;
use Modules\HumanResources\Models\Employee;

/**
 * One raw punch. The log is append-only: a wrong punch is never edited or removed, a correction request adds a manual event instead.
 *
 * @property string $employee_id
 * @property CarbonInterface $work_date
 * @property CarbonInterface $occurred_at
 * @property string $timezone
 * @property int $utc_offset_minutes
 * @property ClockEventType $event_type
 * @property WorkMode $work_mode
 * @property ClockChannel $channel
 * @property int|null $duration_minutes
 * @property string|null $geo_latitude
 * @property string|null $geo_longitude
 * @property int|null $geo_accuracy_meters
 * @property string|null $virtual_geofence_site_id
 * @property bool|null $is_within_geofence
 * @property bool $wifi_ssid_matched
 * @property string|null $badge_or_device_identifier
 * @property bool $is_manual_correction
 * @property string|null $correction_request_id
 * @property string|null $anomaly_reason
 * @property string $raw_payload_hash
 * @property string|null $recorded_by_user_id
 * @property string|null $ip_address
 * @property string|null $device_info
 * @property string|null $notes
 * @property TimeEntryStatus $status
 */
final class AttendanceClockEvent extends BaseEnterpriseModel
{
    protected $table = 'attendance_clock_events';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw AttendanceException::because('event_immutable', [], 409);
        });
        self::deleting(static function (): never {
            throw AttendanceException::because('event_immutable', [], 409);
        });
    }

    protected function casts(): array
    {
        return [
            'work_date' => 'date:Y-m-d',
            'occurred_at' => 'datetime',
            'utc_offset_minutes' => 'integer',
            'event_type' => ClockEventType::class,
            'work_mode' => WorkMode::class,
            'channel' => ClockChannel::class,
            'duration_minutes' => 'integer',
            'geo_latitude' => 'decimal:7',
            'geo_longitude' => 'decimal:7',
            'geo_accuracy_meters' => 'integer',
            'is_within_geofence' => 'boolean',
            'wifi_ssid_matched' => 'boolean',
            'is_manual_correction' => 'boolean',
            'status' => TimeEntryStatus::class,
        ];
    }

    /** @return BelongsTo<Employee, $this> */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    /** @return BelongsTo<VirtualGeofenceSite, $this> */
    public function site(): BelongsTo
    {
        return $this->belongsTo(VirtualGeofenceSite::class, 'virtual_geofence_site_id');
    }

    public function toPunch(): PunchEvent
    {
        return new PunchEvent($this->event_type, $this->occurred_at->toImmutable()->utc(), $this->duration_minutes);
    }
}
