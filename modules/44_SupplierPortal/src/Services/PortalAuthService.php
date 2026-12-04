<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Services\Auth\Totp;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Str;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Enums\PortalUserStatus;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Mail\SupplierPortalLoginMail;
use Modules\SupplierPortal\Models\PortalLoginChallenge;
use Modules\SupplierPortal\Models\PortalSession;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Support\InTenant;

/**
 * Passwordless login of the supplier portal users. A login asks for a one-time code (6 digits) and magic link sent by
 * email; the request never says whether the address is known. Code and link live 10 minutes, die after a few wrong codes
 * and work once; only their hashes are stored. When the user has a second factor (TOTP app or email code) the first factor
 * only returns a pending state; the session token (bearer, stored as SHA-256) is issued after the second factor.
 */
final readonly class PortalAuthService
{
    public function __construct(private Totp $totp, private SupplierPortalLedger $ledger) {}

    /**
     * Sends a code and a magic link to every active or invited user with this email (to the one of the given company
     * only when a tenant is given). Silent when nothing matches or the mailbox asked too often: the caller answers the
     * same either way.
     */
    public function requestLogin(string $email, ?string $tenantId, ?string $ip, ?string $userAgent): void
    {
        $users = SupplierPortalUser::withoutGlobalScope(TenantScope::class)
            ->where('email', Str::lower(trim($email)))
            ->whereIn('status', [PortalUserStatus::Invited->value, PortalUserStatus::Active->value])
            ->when($tenantId !== null, static fn ($query) => $query->where('tenant_id', $tenantId))
            ->get();

        foreach ($users as $user) {
            InTenant::run((string) $user->tenant_id, function () use ($user, $ip, $userAgent): void {
                if ($this->supplierOf($user) !== null) {
                    $this->issueLoginChallenge($user, SupplierPortalLoginMail::Login, $ip, $userAgent, true);
                }
            });
        }
    }

    /**
     * Creates a login challenge for a user and mails the code and the magic link. Invitations skip the hourly limit.
     * Returns false when the mailbox reached the hourly limit.
     */
    public function issueLoginChallenge(SupplierPortalUser $user, string $kind, ?string $ip, ?string $userAgent, bool $throttled): bool
    {
        $recent = PortalLoginChallenge::query()->where('portal_user_id', $user->id)->where('purpose', PortalLoginChallenge::Login)->where('created_at', '>=', now()->subHour())->count();

        if ($throttled && $recent >= (int) config('supplier_qualification.login.max_requests_per_hour')) {
            return false;
        }

        PortalLoginChallenge::query()->where('portal_user_id', $user->id)->where('purpose', PortalLoginChallenge::Login)->whereNull('consumed_at')->update(['consumed_at' => now()]);

        $code = $this->newCode();
        $token = bin2hex(random_bytes(32));
        $minutes = (int) config('supplier_qualification.login.code_ttl_minutes');
        $challenge = new PortalLoginChallenge([
            'tenant_id' => $user->tenant_id,
            'portal_user_id' => $user->id,
            'purpose' => PortalLoginChallenge::Login,
            'email' => $user->email,
            'link_token_hash' => hash('sha256', $token),
            'max_attempts' => (int) config('supplier_qualification.login.max_attempts'),
            'expires_at' => now()->addMinutes($minutes),
            'ip_address' => $ip,
            'user_agent' => $userAgent === null ? null : mb_substr($userAgent, 0, 255),
        ]);
        $challenge->code_hash = $this->codeHash((string) $challenge->id, $code);
        $challenge->save();

        $link = rtrim((string) config('supplier_portal.portal_url'), '/').(string) config('supplier_qualification.login.link_path').'?token='.$token;
        $supplier = Supplier::query()->find($user->supplier_id);

        Mail::to((string) $user->email)->locale($user->preferredLocale())->send(new SupplierPortalLoginMail($code, $link, (string) $user->name, $kind, (string) ($supplier->company_name ?? ''), $minutes));

        return true;
    }

    /**
     * First factor with the 6-digit code of the email.
     *
     * @return array<string, mixed>
     *
     * @throws SupplierQualificationException
     */
    public function verifyCode(string $email, string $code, ?string $ip, ?string $userAgent): array
    {
        $code = (string) preg_replace('/\D/', '', $code);
        $candidates = PortalLoginChallenge::withoutGlobalScope(TenantScope::class)
            ->where('email', Str::lower(trim($email)))
            ->where('purpose', PortalLoginChallenge::Login)
            ->whereNull('consumed_at')
            ->where('expires_at', '>', now())
            ->whereColumn('attempts', '<', 'max_attempts')
            ->get();

        foreach ($candidates as $challenge) {
            if ($challenge->code_hash !== null && hash_equals($challenge->code_hash, $this->codeHash((string) $challenge->id, $code))) {
                return $this->complete($challenge, $ip, $userAgent);
            }
        }

        if ($candidates->isNotEmpty()) {
            PortalLoginChallenge::withoutGlobalScope(TenantScope::class)->whereIn('id', $candidates->pluck('id'))->increment('attempts');
        }

        throw SupplierQualificationException::unauthenticated('invalid_code');
    }

    /**
     * First factor with the token of the magic link.
     *
     * @return array<string, mixed>
     *
     * @throws SupplierQualificationException
     */
    public function verifyLink(string $token, ?string $ip, ?string $userAgent): array
    {
        $challenge = PortalLoginChallenge::withoutGlobalScope(TenantScope::class)
            ->where('link_token_hash', hash('sha256', trim($token)))
            ->where('purpose', PortalLoginChallenge::Login)
            ->first();

        if ($challenge === null || ! $challenge->isUsable()) {
            throw SupplierQualificationException::unauthenticated('invalid_code');
        }

        return $this->complete($challenge, $ip, $userAgent);
    }

    /**
     * Second factor of a login that already proved the first: the TOTP code of the authenticator app, or the code of
     * the email.
     *
     * @return array<string, mixed>
     *
     * @throws SupplierQualificationException
     */
    public function verifySecondFactor(string $token, string $code, ?string $ip, ?string $userAgent): array
    {
        $challenge = PortalLoginChallenge::withoutGlobalScope(TenantScope::class)
            ->where('link_token_hash', hash('sha256', trim($token)))
            ->where('purpose', PortalLoginChallenge::SecondFactor)
            ->first();

        if ($challenge === null || ! $challenge->isUsable()) {
            throw SupplierQualificationException::unauthenticated('invalid_second_factor');
        }

        $user = SupplierPortalUser::withoutGlobalScope(TenantScope::class)->find($challenge->portal_user_id);

        if ($user === null || ! $user->isActive()) {
            throw SupplierQualificationException::unauthenticated('invalid_second_factor');
        }

        return InTenant::run((string) $challenge->tenant_id, function () use ($challenge, $user, $code, $ip, $userAgent): array {
            $code = (string) preg_replace('/\s+/', '', $code);
            $step = null;

            if ($user->two_factor_method === 'totp') {
                $step = $this->totp->verify((string) $user->two_factor_secret, $code, $user->two_factor_last_step);
                $valid = $step !== null;
            } else {
                $valid = $challenge->code_hash !== null && hash_equals($challenge->code_hash, $this->codeHash((string) $challenge->id, $code));
            }

            if (! $valid) {
                PortalLoginChallenge::withoutGlobalScope(TenantScope::class)->whereKey($challenge->id)->increment('attempts');

                throw SupplierQualificationException::unauthenticated('invalid_second_factor');
            }

            $this->consume($challenge, 'invalid_second_factor');

            if ($step !== null) {
                $user->forceFill(['two_factor_last_step' => $step])->save();
            }

            return $this->issueSession($user, true, $ip, $userAgent);
        });
    }

    /**
     * The session, user and supplier behind a bearer token, or null when the token is unknown, revoked or expired, the
     * user is not active or the supplier is suspended. Marks the session as used.
     *
     * @return array{session: PortalSession, user: SupplierPortalUser, supplier: Supplier}|null
     */
    public function resolveSession(string $plainToken): ?array
    {
        $session = PortalSession::withoutGlobalScope(TenantScope::class)->where('token_hash', hash('sha256', trim($plainToken)))->first();

        if ($session === null || ! $session->isUsable()) {
            return null;
        }

        $user = SupplierPortalUser::withoutGlobalScope(TenantScope::class)->find($session->portal_user_id);

        if ($user === null || ! $user->isActive()) {
            return null;
        }

        $supplier = $this->supplierOf($user);

        if ($supplier === null) {
            return null;
        }

        PortalSession::withoutGlobalScope(TenantScope::class)->whereKey($session->id)->update(['last_used_at' => now()]);

        return ['session' => $session, 'user' => $user, 'supplier' => $supplier];
    }

    public function logout(PortalSession $session): void
    {
        PortalSession::withoutGlobalScope(TenantScope::class)->whereKey($session->id)->update(['revoked_at' => now()]);
    }

    /**
     * Ends every session of a user (suspension, second factor change).
     */
    public function revokeSessions(SupplierPortalUser $user, ?string $exceptSessionId = null): void
    {
        PortalSession::withoutGlobalScope(TenantScope::class)
            ->where('portal_user_id', $user->id)
            ->whereNull('revoked_at')
            ->when($exceptSessionId !== null, static fn ($query) => $query->where('id', '!=', $exceptSessionId))
            ->update(['revoked_at' => now()]);
    }

    /**
     * Creates and mails a one-time email code for the second factor management of an authenticated user (enable or
     * disable the email second factor).
     */
    public function issueEmailCode(SupplierPortalUser $user, string $purpose, string $kind, ?string $ip): void
    {
        PortalLoginChallenge::query()->where('portal_user_id', $user->id)->where('purpose', $purpose)->whereNull('consumed_at')->update(['consumed_at' => now()]);

        $code = $this->newCode();
        $minutes = (int) config('supplier_qualification.login.code_ttl_minutes');
        $challenge = new PortalLoginChallenge([
            'tenant_id' => $user->tenant_id,
            'portal_user_id' => $user->id,
            'purpose' => $purpose,
            'email' => $user->email,
            'max_attempts' => (int) config('supplier_qualification.login.max_attempts'),
            'expires_at' => now()->addMinutes($minutes),
            'ip_address' => $ip,
        ]);
        $challenge->code_hash = $this->codeHash((string) $challenge->id, $code);
        $challenge->save();

        Mail::to((string) $user->email)->locale($user->preferredLocale())->send(new SupplierPortalLoginMail($code, '', (string) $user->name, $kind, '', $minutes));
    }

    /**
     * Checks and consumes the email code of the second factor management; a wrong code counts as an attempt.
     */
    public function consumeEmailCode(SupplierPortalUser $user, string $purpose, string $code): bool
    {
        $challenge = PortalLoginChallenge::query()
            ->where('portal_user_id', $user->id)
            ->where('purpose', $purpose)
            ->whereNull('consumed_at')
            ->latest('created_at')
            ->first();

        if ($challenge === null || ! $challenge->isUsable()) {
            return false;
        }

        if ($challenge->code_hash === null || ! hash_equals($challenge->code_hash, $this->codeHash((string) $challenge->id, (string) preg_replace('/\s+/', '', $code)))) {
            PortalLoginChallenge::query()->whereKey($challenge->id)->increment('attempts');

            return false;
        }

        $this->consume($challenge, 'invalid_second_factor');

        return true;
    }

    /**
     * The profile a client needs after a login.
     *
     * @return array<string, mixed>
     */
    public function profile(SupplierPortalUser $user): array
    {
        return [
            'id' => (string) $user->id,
            'supplier_id' => (string) $user->supplier_id,
            'name' => (string) $user->name,
            'email' => (string) $user->email,
            'org_role' => (string) $user->org_role,
            'status' => (string) $user->status,
            'locale' => $user->locale,
            'two_factor_enabled' => (bool) $user->two_factor_enabled,
            'two_factor_method' => $user->two_factor_method,
            'last_login_at' => $user->last_login_at?->toIso8601String(),
        ];
    }

    /**
     * @return array<string, mixed>
     *
     * @throws SupplierQualificationException
     */
    private function complete(PortalLoginChallenge $challenge, ?string $ip, ?string $userAgent): array
    {
        $user = SupplierPortalUser::withoutGlobalScope(TenantScope::class)->find($challenge->portal_user_id);

        if ($user === null) {
            throw SupplierQualificationException::unauthenticated('invalid_code');
        }

        return InTenant::run((string) $challenge->tenant_id, function () use ($challenge, $user, $ip, $userAgent): array {
            $this->consume($challenge, 'invalid_code');

            if ($user->statusEnum() === PortalUserStatus::Suspended || $this->supplierOf($user) === null) {
                throw SupplierQualificationException::forbidden('account_suspended');
            }

            if ($user->statusEnum() === PortalUserStatus::Invited) {
                $user->update(['status' => PortalUserStatus::Active->value]);
            }

            return $user->two_factor_enabled ? $this->beginSecondFactor($user, $ip, $userAgent) : $this->issueSession($user, false, $ip, $userAgent);
        });
    }

    /**
     * @return array<string, mixed>
     */
    private function beginSecondFactor(SupplierPortalUser $user, ?string $ip, ?string $userAgent): array
    {
        $token = bin2hex(random_bytes(32));
        $minutes = (int) config('supplier_qualification.login.code_ttl_minutes');
        $challenge = new PortalLoginChallenge([
            'tenant_id' => $user->tenant_id,
            'portal_user_id' => $user->id,
            'purpose' => PortalLoginChallenge::SecondFactor,
            'email' => $user->email,
            'link_token_hash' => hash('sha256', $token),
            'max_attempts' => (int) config('supplier_qualification.login.max_attempts'),
            'expires_at' => now()->addMinutes($minutes),
            'ip_address' => $ip,
            'user_agent' => $userAgent === null ? null : mb_substr($userAgent, 0, 255),
        ]);

        if ($user->two_factor_method !== 'totp') {
            $code = $this->newCode();
            $challenge->code_hash = $this->codeHash((string) $challenge->id, $code);
            Mail::to((string) $user->email)->locale($user->preferredLocale())->send(new SupplierPortalLoginMail($code, '', (string) $user->name, SupplierPortalLoginMail::SecondFactor, '', $minutes));
        }

        $challenge->save();

        return ['status' => 'SECOND_FACTOR_REQUIRED', 'second_factor_token' => $token, 'method' => (string) $user->two_factor_method, 'expires_in_seconds' => $minutes * 60];
    }

    /**
     * @return array<string, mixed>
     */
    private function issueSession(SupplierPortalUser $user, bool $twoFactorVerified, ?string $ip, ?string $userAgent): array
    {
        $plain = bin2hex(random_bytes(32));
        $session = PortalSession::create([
            'tenant_id' => $user->tenant_id,
            'portal_user_id' => $user->id,
            'token_hash' => hash('sha256', $plain),
            'two_factor_verified' => $twoFactorVerified,
            'expires_at' => now()->addHours((int) config('supplier_qualification.login.session_hours')),
            'last_used_at' => now(),
            'ip_address' => $ip,
            'user_agent' => $userAgent === null ? null : mb_substr($userAgent, 0, 255),
        ]);

        $user->forceFill(['last_login_at' => now(), 'last_login_ip' => $ip])->save();
        $this->ledger->record('SUPPLIER_PORTAL_USER_LOGIN', $user, ['supplier_id' => $user->supplier_id, 'two_factor' => $twoFactorVerified, 'ip' => $ip]);

        return ['status' => 'AUTHENTICATED', 'token' => $plain, 'token_type' => 'Bearer', 'expires_at' => $session->expires_at->toIso8601String(), 'user' => $this->profile($user)];
    }

    /**
     * Marks a challenge used, once: a concurrent second use fails.
     *
     * @throws SupplierQualificationException
     */
    private function consume(PortalLoginChallenge $challenge, string $errorCode): void
    {
        $affected = PortalLoginChallenge::withoutGlobalScope(TenantScope::class)->whereKey($challenge->id)->whereNull('consumed_at')->update(['consumed_at' => now()]);

        if ($affected !== 1) {
            throw SupplierQualificationException::unauthenticated($errorCode);
        }
    }

    /**
     * The supplier of a user when it may use the portal, null when it is suspended or blacklisted.
     */
    private function supplierOf(SupplierPortalUser $user): ?Supplier
    {
        $supplier = Supplier::withoutGlobalScope(TenantScope::class)->where('tenant_id', $user->tenant_id)->find($user->supplier_id);

        if ($supplier === null || (string) $supplier->status === 'suspended' || (string) $supplier->qualification_status === 'blacklisted') {
            return null;
        }

        return $supplier;
    }

    private function newCode(): string
    {
        return str_pad((string) random_int(0, 999999), 6, '0', STR_PAD_LEFT);
    }

    private function codeHash(string $challengeId, string $code): string
    {
        return hash_hmac('sha256', $challengeId.':'.$code, (string) config('app.key'));
    }
}
