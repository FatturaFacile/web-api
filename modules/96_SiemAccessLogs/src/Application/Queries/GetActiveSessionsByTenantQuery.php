<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * The sessions of a tenant, filtered by user, platform, address and status (`active`, `revoked`, `all`).
 */
final readonly class GetActiveSessionsByTenantQuery
{
    public function __construct(
        public string $tenantId,
        public ?string $userId = null,
        public ?ClientPlatform $platform = null,
        public ?string $ipAddress = null,
        public string $status = 'active',
        public int $page = 1,
        public int $perPage = 25,
    ) {}
}
