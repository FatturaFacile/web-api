<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** The client that opened a session or sent a request. */
enum ClientPlatform: string
{
    case Web = 'Web';
    case WpfDesktop = 'WpfDesktop';
    case FlutterMobile = 'FlutterMobile';
    case PublicApi = 'PublicApi';
}
