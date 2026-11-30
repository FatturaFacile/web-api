<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Modules\SiemAccessLogs\Application\Services\SessionRegistry;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Models\ActiveUserSession;

/**
 * "Disconnect every device": ends all the live sessions of a tenant, or of one user, but the excepted one. Returns how many sessions were ended.
 */
final class RevokeAllTenantSessionsHandler
{
    public function __construct(
        private readonly SessionRegistry $sessions,
        private readonly RecordAccessAttemptHandler $recorder,
    ) {}

    public function handle(RevokeAllTenantSessionsCommand $command): int
    {
        $reason = $command->targetUserId === null ? SessionRegistry::REASON_ADMIN : SessionRegistry::REASON_ALL_DEVICES;

        $revoked = 0;

        ActiveUserSession::query()
            ->forTenant($command->tenantId)
            ->live()
            ->when($command->targetUserId !== null, fn ($query) => $query->where('user_id', $command->targetUserId))
            ->when($command->exceptCurrentSessionId !== null, fn ($query) => $query->where('id', '!=', $command->exceptCurrentSessionId))
            ->orderBy('started_at')
            ->get()
            ->each(function (ActiveUserSession $session) use ($command, $reason, &$revoked): void {
                if ($this->sessions->revoke($session, $command->actorUserId, $reason)) {
                    $revoked++;
                }
            });

        if ($revoked > 0) {
            $this->recorder->handle(new RecordAccessAttemptCommand(
                eventType: AccessEventType::SessionRevoked,
                tenantId: $command->tenantId,
                userId: $command->targetUserId ?? $command->actorUserId,
                ipAddress: $command->ipAddress,
                userAgent: $command->userAgent,
                isSysadminAction: $command->targetUserId === null || $command->targetUserId !== $command->actorUserId,
                metadata: ['revoked_sessions' => $revoked, 'scope' => $command->targetUserId === null ? 'tenant' : 'user', 'revoked_by' => $command->actorUserId, 'reason' => $reason],
            ));
        }

        return $revoked;
    }
}
