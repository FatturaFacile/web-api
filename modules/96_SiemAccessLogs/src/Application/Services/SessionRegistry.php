<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use App\Models\User;
use App\Services\Auth\UserSessions;
use Illuminate\Http\Request;
use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Modules\SiemAccessLogs\Infrastructure\GeoIp\GeoIpResolver;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Modules\SiemAccessLogs\Support\ClientContext;

/**
 * Registry of the open accesses. A Bearer token is identified as `t:<token id>` and a browser session as `s:<sha256 of the session id>` (the `jti` of
 * the access): every authenticated request looks its access up, so a revoked access is refused at once, and the throttled last-activity write keeps the
 * list of devices current. Revoking an access ends the Bearer token or the browser session behind it and every access of the same family.
 */
final class SessionRegistry
{
    public const REASON_USER = 'user_revoked';

    public const REASON_ADMIN = 'admin_revoked';

    public const REASON_ALL_DEVICES = 'all_devices';

    public const REASON_IMPOSSIBLE_TRAVEL = 'impossible_travel';

    public const REASON_LOGOUT = 'logout';

    public function __construct(
        private readonly ThreatDetectionService $threats,
        private readonly GeoIpResolver $geo,
        private readonly UserSessions $userSessions,
    ) {}

    /**
     * The identity of the access of the request, or null when it has none that can be revoked (a transient token, an API key).
     *
     * @return array{jti: string, expires_at: Carbon|null}|null
     */
    public function identify(User $user, Request $request): ?array
    {
        if ($request->attributes->has('api_key_scopes')) {
            return null;
        }

        $tokenId = UserSessions::currentTokenId($user);

        if ($tokenId !== null) {
            // currentTokenId() is only set for a stored token.
            $token = $user->currentAccessToken();
            $expires = $token->expires_at !== null
                ? Carbon::parse($token->expires_at)
                : (config('sanctum.expiration') === null ? null : Carbon::parse($token->created_at)->addMinutes((int) config('sanctum.expiration')));

            return ['jti' => 't:'.$tokenId, 'expires_at' => $expires];
        }

        if ($request->hasSession() && $request->session()->isStarted()) {
            return ['jti' => 's:'.hash('sha256', $request->session()->getId()), 'expires_at' => now()->addMinutes((int) config('session.lifetime', 120))];
        }

        return null;
    }

    /**
     * The registered access of the request: a first request opens it (already revoked when the address was blocked by the threat detection).
     */
    public function resolve(User $user, Request $request, ?string $tenantId): ?ActiveUserSession
    {
        $identity = $this->identify($user, $request);

        if ($identity === null) {
            return null;
        }

        $existing = ActiveUserSession::query()->where('jwt_id_jti', $identity['jti'])->first();

        if ($existing instanceof ActiveUserSession) {
            return $existing;
        }

        $location = $this->geo->resolve($request->ip(), $request);
        $session = ActiveUserSession::query()->create([
            'tenant_id' => $tenantId,
            'user_id' => (string) $user->getKey(),
            'jwt_id_jti' => $identity['jti'],
            'refresh_token_family_id' => (string) Str::uuid7(),
            'client_platform' => ClientContext::platform($request)->value,
            'ip_address' => $request->ip(),
            'geo_country_code' => $location->countryCode,
            'geo_city' => ClientContext::truncate($location->city, 120),
            'user_agent' => ClientContext::truncate($request->userAgent(), 512),
            'device_fingerprint' => ClientContext::fingerprint($request),
            'started_at' => now(),
            'last_activity_at' => now(),
            'expires_at' => $identity['expires_at'],
        ]);

        if ($this->threats->isBlocked((string) $user->getKey(), $request->ip())) {
            $this->revoke($session, null, self::REASON_IMPOSSIBLE_TRAVEL);
        }

        return $session;
    }

    public function touch(ActiveUserSession $session): void
    {
        $interval = (int) config('siem.sessions.activity_write_interval', 60);

        if ($session->last_activity_at->diffInSeconds(now(), true) >= $interval) {
            $session->forceFill(['last_activity_at' => now()])->save();
        }
    }

    /**
     * Registers an access explicitly (a sign-in that already knows its token or session id).
     */
    public function open(User $user, string $jti, ?string $tenantId, Request $request, ?Carbon $expiresAt = null, ?string $familyId = null): ActiveUserSession
    {
        $location = $this->geo->resolve($request->ip(), $request);

        return ActiveUserSession::query()->firstOrCreate(['jwt_id_jti' => $jti], [
            'tenant_id' => $tenantId,
            'user_id' => (string) $user->getKey(),
            'refresh_token_family_id' => $familyId ?? (string) Str::uuid7(),
            'client_platform' => ClientContext::platform($request)->value,
            'ip_address' => $request->ip(),
            'geo_country_code' => $location->countryCode,
            'geo_city' => ClientContext::truncate($location->city, 120),
            'user_agent' => ClientContext::truncate($request->userAgent(), 512),
            'device_fingerprint' => ClientContext::fingerprint($request),
            'started_at' => now(),
            'last_activity_at' => now(),
            'expires_at' => $expiresAt,
        ]);
    }

    /**
     * Revokes the access, the Bearer token or browser session behind it, and the other accesses of its token family.
     */
    public function revoke(ActiveUserSession $session, ?string $revokedByUserId, string $reason): bool
    {
        if ($session->isRevoked()) {
            return false;
        }

        $this->markRevoked($session, $revokedByUserId, $reason);

        ActiveUserSession::query()
            ->where('refresh_token_family_id', $session->refresh_token_family_id)
            ->where('id', '!=', $session->id)
            ->whereNull('revoked_at')
            ->get()
            ->each(fn (ActiveUserSession $sibling) => $this->markRevoked($sibling, $revokedByUserId, $reason));

        return true;
    }

    private function markRevoked(ActiveUserSession $session, ?string $revokedByUserId, string $reason): void
    {
        $session->forceFill(['revoked_at' => now(), 'revoked_by_user_id' => $revokedByUserId, 'revocation_reason' => $reason])->save();

        $user = User::query()->find($session->user_id);

        if (! $user instanceof User) {
            return;
        }

        if (str_starts_with($session->jwt_id_jti, 't:')) {
            $this->userSessions->revoke($user, UserSessions::KIND_TOKEN, substr($session->jwt_id_jti, 2));
        } elseif (str_starts_with($session->jwt_id_jti, 's:')) {
            $this->userSessions->revoke($user, UserSessions::KIND_SESSION, substr($session->jwt_id_jti, 2));
        }
    }
}
