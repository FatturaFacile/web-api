<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Domain\ValueObjects;

use InvalidArgumentException;

final readonly class IdentityDocumentVerification
{
    public function __construct(
        public string $documentType,
        public string $documentNumber,
        public ?string $issuingAuthority = null,
        public ?string $documentPhotoPath = null,
        public bool $verified = false,
    ) {
        if (trim($documentNumber) === '') {
            throw new InvalidArgumentException('Identity document number is required.');
        }
    }
}
