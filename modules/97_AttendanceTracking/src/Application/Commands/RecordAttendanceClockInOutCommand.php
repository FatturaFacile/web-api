<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\TimeEntryStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * Record one punch of an employee: web, mobile app (position, QR or NFC payload), kiosk terminal or hardware terminal. A null event type lets the
 * handler pick the next punch of the shift (a badge swipe has no direction). The position and the Wi-Fi network are read at this instant only.
 */
final readonly class RecordAttendanceClockInOutCommand
{
    public function __construct(
        public string $employeeId,
        public ?ClockEventType $eventType,
        public WorkMode $workMode,
        public ClockChannel $channel,
        public ?CarbonImmutable $occurredAt = null,
        public ?float $latitude = null,
        public ?float $longitude = null,
        public ?int $accuracyMeters = null,
        public ?string $wifiSsid = null,
        public ?string $siteId = null,
        public ?string $badgeOrDeviceIdentifier = null,
        /** The id the terminal gave the swipe: a retry of the same swipe is a duplicate, not a second punch. */
        public ?string $externalId = null,
        public ?string $recordedByUserId = null,
        public bool $isManualCorrection = false,
        public ?string $correctionRequestId = null,
        public ?string $anomalyReason = null,
        public ?int $durationMinutes = null,
        /** The punch comes from a terminal installed at the site: the site is trusted and the punch counts as inside its geofence. */
        public bool $terminalAtSite = false,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
        public ?string $deviceInfo = null,
        public ?string $notes = null,
        public TimeEntryStatus $status = TimeEntryStatus::Valid,
        public ?string $auditReason = null,
    ) {}
}
