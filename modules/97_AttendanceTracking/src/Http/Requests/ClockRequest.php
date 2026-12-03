<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * A punch of the signed-in employee from the web or the mobile app. The position and the Wi-Fi network are optional and read at this instant only;
 * the QR or NFC payload of the entrance tag travels as the device identifier.
 */
final class ClockRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'event_type' => ['required', Rule::in([ClockEventType::ClockIn->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value, ClockEventType::ClockOut->value])],
            'work_mode' => ['required', Rule::enum(WorkMode::class)],
            'channel' => ['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])],
            'latitude' => ['nullable', 'numeric', 'between:-90,90', 'required_with:longitude'],
            'longitude' => ['nullable', 'numeric', 'between:-180,180', 'required_with:latitude'],
            'accuracy_meters' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'wifi_ssid' => ['nullable', 'string', 'max:64'],
            'virtual_geofence_site_id' => ['nullable', 'uuid'],
            'badge_or_device_identifier' => ['nullable', 'string', 'max:120'],
            'device_info' => ['nullable', 'string', 'max:255'],
            'notes' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
