<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;

/**
 * What the till wants printed, before the compliance strategy of the country has looked at it. The tender amounts are optional: a missing one is
 * the remainder of the total, and with neither the whole receipt is paid in cash.
 */
final readonly class ReceiptDraft
{
    /**
     * @param  list<ReceiptLine>  $lines
     */
    public function __construct(
        public ReceiptDocumentType $documentType,
        public array $lines,
        public ?string $cashAmount = null,
        public ?string $electronicAmount = null,
        public ?string $lotteryCode = null,
        public ?string $customerTaxId = null,
        public ?OriginalReceiptReference $original = null,
        public ?string $posOrderId = null,
    ) {}
}
