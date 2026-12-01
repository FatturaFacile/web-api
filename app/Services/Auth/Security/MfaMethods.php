<?php

declare(strict_types=1);

namespace App\Services\Auth\Security;

/**
 * The second factor methods a tenant can allow (Mod 114): the authenticator app (TOTP), passkeys and security keys
 * (WebAuthn), the code by email or SMS, and the approval pushed to the mobile app.
 */
final class MfaMethods
{
    public const TOTP = 'totp';

    public const WEBAUTHN = 'webauthn';

    public const EMAIL = 'email';

    public const SMS = 'sms';

    public const PUSH = 'push';

    /** @var list<string> */
    public const ALL = [self::TOTP, self::WEBAUTHN, self::EMAIL, self::SMS, self::PUSH];

    /**
     * The methods that resist phishing: the member proves possession of a bound device, not a code that can be relayed.
     *
     * @var list<string>
     */
    public const PHISHING_RESISTANT = [self::WEBAUTHN];
}
