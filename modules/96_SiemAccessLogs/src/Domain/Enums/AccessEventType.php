<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** Authentication and session events of the access audit log. */
enum AccessEventType: string
{
    case LoginSuccess = 'LoginSuccess';
    case LoginFailed = 'LoginFailed';
    case MfaChallengeFailed = 'MfaChallengeFailed';
    case TokenRefreshed = 'TokenRefreshed';
    case Logout = 'Logout';
    case SessionRevoked = 'SessionRevoked';
    case ImpossibleTravelAlert = 'ImpossibleTravelAlert';

    public function isFailure(): bool
    {
        return $this === self::LoginFailed || $this === self::MfaChallengeFailed;
    }
}
