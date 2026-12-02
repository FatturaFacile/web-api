<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

/**
 * Revokes one active session: the owner of the session may always do it, a tenant administrator (or the platform administrator) any session of the tenant.
 */
final readonly class RevokeActiveUserSessionCommand
{
    public function __construct(
        public string $sessionId,
        public string $tenantId,
        public string $actorUserId,
        public bool $actorIsAdministrator,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
    ) {}
}
