<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Domain\Enums;

/**
 * Groups of endpoints that share a per-IP rate limit (chapter 3).
 */
enum ArubaApiGroup: string
{
    case Auth = 'auth';
    case Upload = 'upload';
    case Search = 'search';
    case Other = 'other';
}
