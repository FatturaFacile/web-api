<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Contracts;

use DateTimeImmutable;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\SignatureVerification;

interface SignatureVerifier
{
    /**
     * Verifies the S/MIME signature of a complete RFC 822 message (multipart/signed with a detached .p7s, or an enveloped application/pkcs7-mime).
     * Never throws: a malformed or untrusted signature is reported in the verdict.
     *
     * @param  DateTimeImmutable|null  $at  the moment the message was certified: the signer certificate must have been valid then
     */
    public function verifyMessage(string $rawMessage, ?DateTimeImmutable $at = null): SignatureVerification;
}
