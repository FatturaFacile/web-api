<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

/**
 * Revokes every live session of a tenant, or every device of one user (`targetUserId`), optionally keeping the session the actor is working in.
 */
final readonly class RevokeAllTenantSessionsCommand
{
    public function __construct(
        public string $tenantId,
        public string $actorUserId,
        public ?string $targetUserId = null,
        public ?string $exceptCurrentSessionId = null,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
    ) {}
}
