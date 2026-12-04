<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;

/**
 * @mixin AttendanceClockEvent
 */
final class ClockEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'employee_id' => $this->employee_id,
            'work_date' => $this->work_date->format('Y-m-d'),
            'occurred_at' => $this->occurred_at->toIso8601String(),
            'occurred_at_local' => $this->occurred_at->setTimezone($this->timezone)->toIso8601String(),
            'timezone' => $this->timezone,
            'event_type' => $this->event_type->value,
            'work_mode' => $this->work_mode->value,
            'channel' => $this->channel->value,
            'duration_minutes' => $this->duration_minutes,
            'geo_latitude' => $this->geo_latitude === null ? null : (float) $this->geo_latitude,
            'geo_longitude' => $this->geo_longitude === null ? null : (float) $this->geo_longitude,
            'geo_accuracy_meters' => $this->geo_accuracy_meters,
            'virtual_geofence_site_id' => $this->virtual_geofence_site_id,
            'is_within_geofence' => $this->is_within_geofence,
            'wifi_ssid_matched' => $this->wifi_ssid_matched,
            'badge_or_device_identifier' => $this->badge_or_device_identifier,
            'is_manual_correction' => $this->is_manual_correction,
            'correction_request_id' => $this->correction_request_id,
            'anomaly_reason' => $this->anomaly_reason,
            'recorded_by_user_id' => $this->recorded_by_user_id,
            'ip_address' => $this->ip_address,
            'device_info' => $this->device_info,
            'notes' => $this->notes,
            'status' => $this->status->value,
        ];
    }
}
