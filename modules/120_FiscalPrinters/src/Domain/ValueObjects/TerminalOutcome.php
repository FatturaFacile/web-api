<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;

/**
 * What a payment terminal (or TWINT) reported about a payment: its status, the references and the masked card data, with the raw request and answer
 * kept for the audit trail.
 */
final readonly class TerminalOutcome
{
    public function __construct(
        public TerminalTransactionStatus $status,
        public ?string $terminalReferenceId = null,
        public ?string $authorizationCode = null,
        public ?string $maskedPan = null,
        public ?string $cardBrand = null,
        public ?string $qrPayload = null,
        public ?string $rawRequest = null,
        public ?string $rawResponse = null,
    ) {}
}
