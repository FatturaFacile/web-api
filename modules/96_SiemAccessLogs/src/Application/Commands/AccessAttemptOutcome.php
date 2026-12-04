<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Models\UserAccessLog;

/**
 * What recording an access attempt produced: the record, the alert record of an impossible travel and the anomaly detected.
 */
final readonly class AccessAttemptOutcome
{
    public function __construct(
        public UserAccessLog $log,
        public ?UserAccessLog $alert = null,
        public ?AccessAnomaly $anomaly = null,
        public bool $blocked = false,
    ) {}
}
