<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Commands;

use Modules\AttendanceTracking\Domain\Enums\ClockChannel;

/**
 * A batch of swipes from a kiosk or a hardware terminal of a site: each swipe names the badge (or QR / NFC payload), optionally the direction
 * and the instant, and an id of its own so that a retry of the batch never doubles a punch.
 */
final readonly class IngestTerminalEventsCommand
{
    /**
     * @param  list<array{external_id: string|null, badge_identifier: string, event_type: string|null, occurred_at: string|null, work_mode: string|null}>  $events
     */
    public function __construct(
        public string $siteId,
        public ClockChannel $channel,
        public array $events,
    ) {}
}
