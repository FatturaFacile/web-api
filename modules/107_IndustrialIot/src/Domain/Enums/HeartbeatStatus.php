<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Enums;

use Modules\IndustrialIot\Domain\Enums\Concerns\HasValues;

/**
 * Liveness of a gateway as seen from its last heartbeat.
 */
enum HeartbeatStatus: string
{
    use HasValues;

    case ONLINE = 'ONLINE';
    case OFFLINE = 'OFFLINE';
    case DEGRADED = 'DEGRADED';

    /**
     * Seconds without a heartbeat: up to `$onlineWithin` ONLINE, up to three times that DEGRADED, then OFFLINE.
     */
    public static function fromSilence(?int $silentSeconds, int $onlineWithin = 120): self
    {
        if ($silentSeconds === null) {
            return self::OFFLINE;
        }

        return match (true) {
            $silentSeconds <= $onlineWithin => self::ONLINE,
            $silentSeconds <= $onlineWithin * 3 => self::DEGRADED,
            default => self::OFFLINE,
        };
    }
}
