<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Infrastructure\Listeners;

use App\Events\Auth\AccessTokenRefreshed;
use App\Models\User;
use Illuminate\Auth\Events\Failed;
use Illuminate\Auth\Events\Login;
use Illuminate\Auth\Events\Logout;
use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Application\Commands\RecordAccessAttemptCommand;
use Modules\SiemAccessLogs\Application\Commands\RecordAccessAttemptHandler;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Throwable;

/**
 * Feeds the access audit log from the authentication events of the application: sign-in, failed password or second factor, sign-out and token
 * refresh. A failure of the audit never blocks the authentication itself.
 */
final class RecordAuthenticationEvents
{
    public function __construct(private readonly RecordAccessAttemptHandler $recorder) {}

    public function handleLogin(Login $event): void
    {
        if (! $event->user instanceof User) {
            return;
        }

        $this->record(AccessEventType::LoginSuccess, $event->user, null, ['guard' => $event->guard]);
    }

    public function handleFailed(Failed $event): void
    {
        $user = $event->user instanceof User ? $event->user : null;
        $attempted = $event->credentials['email'] ?? null;
        $isSecondFactor = isset($event->credentials['two_factor']);

        $this->record(
            $isSecondFactor ? AccessEventType::MfaChallengeFailed : AccessEventType::LoginFailed,
            $user,
            is_string($attempted) ? $attempted : $user?->email,
            ['guard' => $event->guard, 'method' => $isSecondFactor ? 'two_factor' : 'password'],
        );
    }

    public function handleLogout(Logout $event): void
    {
        if (! $event->user instanceof User) {
            return;
        }

        $this->record(AccessEventType::Logout, $event->user, null, ['guard' => $event->guard]);
    }

    public function handleTokenRefreshed(AccessTokenRefreshed $event): void
    {
        try {
            // The refreshed token continues the same access: the family stays, the identity moves to the new token.
            ActiveUserSession::query()->where('jwt_id_jti', 't:'.$event->oldTokenId)->whereNull('revoked_at')
                ->update(['jwt_id_jti' => 't:'.$event->newTokenId, 'last_activity_at' => now()]);
        } catch (Throwable $e) {
            report($e);
        }

        $this->record(AccessEventType::TokenRefreshed, $event->user, null, ['old_token_id' => $event->oldTokenId, 'new_token_id' => $event->newTokenId]);
    }

    /**
     * @param  array<string, mixed>  $metadata
     */
    private function record(AccessEventType $type, ?User $user, ?string $email, array $metadata): void
    {
        if (! (bool) config('siem.enabled', true)) {
            return;
        }

        try {
            $request = app()->bound('request') ? app('request') : null;
            $request = $request instanceof Request ? $request : null;
            $tenantId = $user?->tenant_id === null ? null : (string) $user->tenant_id;

            $this->recorder->handle(new RecordAccessAttemptCommand(
                eventType: $type,
                tenantId: $tenantId,
                userId: $user === null ? null : (string) $user->getKey(),
                emailAttempted: $email,
                ipAddress: $request?->ip(),
                userAgent: $request?->userAgent(),
                isSysadminAction: $user !== null && ($user->is_platform_admin || ($tenantId !== null && in_array($user->getRoleInTenant($tenantId), ['owner', 'admin'], true))),
                metadata: $metadata,
                request: $request,
            ));
        } catch (Throwable $e) {
            report($e);
        }
    }
}
