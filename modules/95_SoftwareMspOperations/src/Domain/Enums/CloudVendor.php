<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Vendor line of the cloud and SaaS resale.
 */
enum CloudVendor: string
{
    use HasValues;

    case MICROSOFT_CSP = 'microsoft_csp';
    case GOOGLE_WORKSPACE = 'google_workspace';
    case BACKUP = 'backup';
    case CYBERSECURITY = 'cybersecurity';
    case OTHER = 'other';
}
