<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\ValueObjects;

use DateTimeImmutable;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;

/**
 * The compliance facts of one regulatory document of a guard, free of persistence.
 */
final readonly class LicenseSnapshot
{
    public function __construct(
        public DocumentType $documentType,
        public DateTimeImmutable $expiryDate,
        public int $graceDays = 0,
        public VerificationStatus $storedStatus = VerificationStatus::VALID,
    ) {}
}
