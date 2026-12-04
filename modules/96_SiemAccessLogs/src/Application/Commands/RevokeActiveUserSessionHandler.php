<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Illuminate\Auth\Access\AuthorizationException;
use Modules\SiemAccessLogs\Application\Services\SessionRegistry;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Models\ActiveUserSession;

/**
 * Ends one session at once: the `jti` is blacklisted (the next request with it is refused), the Bearer token or browser session behind it and every
 * access of its refresh token family are ended, and the revocation is journaled.
 */
final class RevokeActiveUserSessionHandler
{
    public function __construct(
        private readonly SessionRegistry $sessions,
        private readonly RecordAccessAttemptHandler $recorder,
    ) {}

    public function handle(RevokeActiveUserSessionCommand $command): ActiveUserSession
    {
        $session = ActiveUserSession::query()->forTenant($command->tenantId)->findOrFail($command->sessionId);

        if ($session->user_id !== $command->actorUserId && ! $command->actorIsAdministrator) {
            throw new AuthorizationException(__('siem_access_logs.errors.session_not_yours'));
        }

        $reason = $session->user_id === $command->actorUserId ? SessionRegistry::REASON_USER : SessionRegistry::REASON_ADMIN;

        if ($this->sessions->revoke($session, $command->actorUserId, $reason)) {
            $this->recorder->handle(new RecordAccessAttemptCommand(
                eventType: AccessEventType::SessionRevoked,
                tenantId: $command->tenantId,
                userId: $session->user_id,
                ipAddress: $command->ipAddress,
                userAgent: $command->userAgent,
                platform: $session->client_platform,
                isSysadminAction: $command->actorIsAdministrator && $session->user_id !== $command->actorUserId,
                metadata: ['session_id' => $session->id, 'revoked_by' => $command->actorUserId, 'reason' => $reason],
            ));
        }

        return $session->refresh();
    }
}
