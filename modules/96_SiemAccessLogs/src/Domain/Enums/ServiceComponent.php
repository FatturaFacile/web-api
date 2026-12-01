<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** The component of the platform an error comes from (W3C trace participants). */
enum ServiceComponent: string
{
    case CoreApiLaravel = 'CoreApiLaravel';
    case DotNetMicroservice = 'DotNetMicroservice';
    case AngularWeb = 'AngularWeb';
    case WpfClient = 'WpfClient';
    case FlutterMobile = 'FlutterMobile';
    case QueueWorker = 'QueueWorker';

    /** Components that may report without an authenticated session (the user is not signed in yet). */
    public function isClientSide(): bool
    {
        return in_array($this, [self::AngularWeb, self::WpfClient, self::FlutterMobile], true);
    }
}
