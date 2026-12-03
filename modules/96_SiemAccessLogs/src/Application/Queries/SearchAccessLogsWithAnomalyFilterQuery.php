<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Carbon\CarbonInterface;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * Paginated search of the access audit log: date range, event type, user, address, country, platform, administrator actions only and anomalies.
 */
final readonly class SearchAccessLogsWithAnomalyFilterQuery
{
    public function __construct(
        public string $tenantId,
        public ?CarbonInterface $from = null,
        public ?CarbonInterface $to = null,
        public ?AccessEventType $eventType = null,
        public ?string $userId = null,
        public ?string $ipAddress = null,
        public ?string $countryCode = null,
        public ?ClientPlatform $platform = null,
        public bool $sysadminOnly = false,
        public ?AccessAnomaly $anomaly = null,
        public bool $anyAnomaly = false,
        public int $page = 1,
        public int $perPage = 25,
    ) {}
}
