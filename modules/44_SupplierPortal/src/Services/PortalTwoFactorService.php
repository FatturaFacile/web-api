<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Services\Auth\Totp;
use Illuminate\Support\Facades\DB;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Mail\SupplierPortalLoginMail;
use Modules\SupplierPortal\Models\PortalLoginChallenge;
use Modules\SupplierPortal\Models\SupplierPortalUser;

/**
 * Second factor of the supplier portal users: a TOTP authenticator app (the same RFC 6238 implementation as the
 * internal users) or a code sent by email. Enabling needs a code that proves the factor works; disabling needs a valid
 * code of the factor. The secret is stored encrypted. Every change ends the other sessions of the user.
 */
final readonly class PortalTwoFactorService
{
    public const string MethodTotp = 'totp';

    public const string MethodEmail = 'email';

    public function __construct(private Totp $totp, private PortalAuthService $auth, private SupplierPortalLedger $ledger) {}

    /**
     * Starts the setup of a factor: a new TOTP secret to scan (kept pending until confirmed), or an email code.
     *
     * @return array{method: string, secret?: string, otpauth_uri?: string, sent?: bool, expires_in_seconds?: int}
     *
     * @throws SupplierQualificationException
     */
    public function begin(SupplierPortalUser $user, string $method, ?string $ip): array
    {
        if ($user->two_factor_enabled) {
            throw SupplierQualificationException::conflict('two_factor_already_enabled');
        }

        if ($method === self::MethodTotp) {
            $secret = $this->totp->generateSecret();
            $user->forceFill(['two_factor_pending_secret' => $secret])->save();

            return ['method' => self::MethodTotp, 'secret' => $secret, 'otpauth_uri' => $this->totp->provisioningUri($secret, (string) $user->email, (string) config('supplier_qualification.two_factor.issuer'))];
        }

        $this->auth->issueEmailCode($user, PortalLoginChallenge::EnableTwoFactor, SupplierPortalLoginMail::EnableTwoFactor, $ip);

        return ['method' => self::MethodEmail, 'sent' => true, 'expires_in_seconds' => (int) config('supplier_qualification.login.code_ttl_minutes') * 60];
    }

    /**
     * Confirms the setup with a code of the factor and turns the second factor on.
     *
     * @throws SupplierQualificationException
     */
    public function enable(SupplierPortalUser $user, string $method, string $code, ?string $currentSessionId): void
    {
        if ($user->two_factor_enabled) {
            throw SupplierQualificationException::conflict('two_factor_already_enabled');
        }

        $changes = ['two_factor_enabled' => true, 'two_factor_method' => $method, 'two_factor_pending_secret' => null];

        if ($method === self::MethodTotp) {
            $pending = $user->two_factor_pending_secret;
            $step = $pending === null ? null : $this->totp->verify((string) $pending, $code);

            if ($step === null) {
                throw SupplierQualificationException::invalid('invalid_second_factor');
            }

            $changes += ['two_factor_secret' => $pending, 'two_factor_last_step' => $step];
        } elseif (! $this->auth->consumeEmailCode($user, PortalLoginChallenge::EnableTwoFactor, $code)) {
            throw SupplierQualificationException::invalid('invalid_second_factor');
        }

        DB::transaction(function () use ($user, $changes, $method): void {
            $user->forceFill($changes)->save();
            $this->ledger->record('SUPPLIER_PORTAL_USER_2FA_ENABLED', $user, ['supplier_id' => $user->supplier_id, 'method' => $method]);
        });

        $this->auth->revokeSessions($user, $currentSessionId);
    }

    /**
     * Sends the code needed to disable the email second factor.
     *
     * @throws SupplierQualificationException
     */
    public function sendDisableCode(SupplierPortalUser $user, ?string $ip): void
    {
        if (! $user->two_factor_enabled) {
            throw SupplierQualificationException::conflict('two_factor_not_enabled');
        }

        if ($user->two_factor_method !== self::MethodEmail) {
            throw SupplierQualificationException::invalid('two_factor_code_not_by_email');
        }

        $this->auth->issueEmailCode($user, PortalLoginChallenge::EnableTwoFactor, SupplierPortalLoginMail::EnableTwoFactor, $ip);
    }

    /**
     * Turns the second factor off after a valid code of the factor.
     *
     * @throws SupplierQualificationException
     */
    public function disable(SupplierPortalUser $user, string $code, ?string $currentSessionId): void
    {
        if (! $user->two_factor_enabled) {
            throw SupplierQualificationException::conflict('two_factor_not_enabled');
        }

        $valid = $user->two_factor_method === self::MethodTotp
            ? $this->totp->verify((string) $user->two_factor_secret, $code) !== null
            : $this->auth->consumeEmailCode($user, PortalLoginChallenge::EnableTwoFactor, $code);

        if (! $valid) {
            throw SupplierQualificationException::invalid('invalid_second_factor');
        }

        DB::transaction(function () use ($user): void {
            $user->forceFill(['two_factor_enabled' => false, 'two_factor_method' => null, 'two_factor_secret' => null, 'two_factor_pending_secret' => null, 'two_factor_last_step' => null])->save();
            $this->ledger->record('SUPPLIER_PORTAL_USER_2FA_DISABLED', $user, ['supplier_id' => $user->supplier_id]);
        });

        $this->auth->revokeSessions($user, $currentSessionId);
    }
}
