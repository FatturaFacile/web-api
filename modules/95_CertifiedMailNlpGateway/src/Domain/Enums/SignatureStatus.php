<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum SignatureStatus: string
{
    case Valid = 'valid';
    case Invalid = 'invalid';
    case ExpiredCert = 'expired_cert';
    case UntrustedCa = 'untrusted_ca';
    case MissingSignature = 'missing_signature';

    public function isVerified(): bool
    {
        return $this === self::Valid;
    }
}
