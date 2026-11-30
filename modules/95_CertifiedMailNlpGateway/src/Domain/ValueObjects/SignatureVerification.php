<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\ValueObjects;

use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;

/**
 * Outcome of the verification of an S/MIME / PKCS#7 signature: the verdict and the certificate of the signer.
 */
final readonly class SignatureVerification
{
    public function __construct(
        public SignatureStatus $status,
        public ?string $signerDn = null,
        public ?string $issuerDn = null,
        public ?string $serialNumber = null,
        public ?string $validFrom = null,
        public ?string $validTo = null,
        public ?string $verifiedAt = null,
        public ?string $error = null,
    ) {}

    public static function missing(string $verifiedAt): self
    {
        return new self(SignatureStatus::MissingSignature, verifiedAt: $verifiedAt);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'status' => $this->status->value, 'signer_dn' => $this->signerDn, 'issuer_dn' => $this->issuerDn, 'serial_number' => $this->serialNumber,
            'valid_from' => $this->validFrom, 'valid_to' => $this->validTo, 'verified_at' => $this->verifiedAt, 'error' => $this->error,
        ];
    }
}
