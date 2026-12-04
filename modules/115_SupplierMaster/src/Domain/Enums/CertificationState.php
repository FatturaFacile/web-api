<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\Enums;

/**
 * Validity of one certification on a given day. A certificate that is valid but not yet verified by the company is
 * reported as pending verification.
 */
enum CertificationState: string
{
    case Valid = 'valid';
    case ExpiringSoon = 'expiring_soon';
    case Expired = 'expired';
    case PendingVerification = 'pending_verification';
}
