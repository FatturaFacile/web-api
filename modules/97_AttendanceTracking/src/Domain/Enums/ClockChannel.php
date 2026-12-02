<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Enums;

use Modules\AttendanceTracking\Domain\Enums\Concerns\HasValues;

enum ClockChannel: string
{
    use HasValues;

    case Web = 'web';
    case MobileApp = 'mobile_app';
    case KioskBadgeNfcQr = 'kiosk_badge_nfc_qr';
    case HardwareTerminalApi = 'hardware_terminal_api';
    /** An approved correction request: the event is written by the reviewer. */
    case Correction = 'correction';
}
