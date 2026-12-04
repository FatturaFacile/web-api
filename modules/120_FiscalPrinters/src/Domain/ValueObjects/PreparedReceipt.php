<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;

/**
 * A receipt ready for a protocol builder: validated, with the VAT split, the tender split and (in Switzerland) the cash rounding settled.
 * `cashAmount` is the cash the till takes (already rounded where the country requires it); `cashRoundingDelta` is the rounding it contains, so that
 * `cashAmount + electronicAmount = totalAmount + cashRoundingDelta`.
 */
final readonly class PreparedReceipt
{
    /**
     * @param  list<ReceiptLine>  $lines
     * @param  list<int>  $lineDepartments  the RT department of each line (Italy), same order as the lines
     * @param  list<array{rate: string, nature: string|null, department: int|null, net: string, vat: string, gross: string}>  $vatBreakdown
     * @param  list<string>  $warnings
     */
    public function __construct(
        public ReceiptDocumentType $documentType,
        public string $countryCode,
        public array $lines,
        public array $lineDepartments,
        public string $totalAmount,
        public string $cashAmount,
        public string $electronicAmount,
        public string $cashRoundingDelta,
        public array $vatBreakdown,
        public ?string $lotteryCode,
        public ?string $customerTaxId,
        public ?OriginalReceiptReference $original,
        public ?string $originalReferenceText,
        public ?string $uidMwst,
        public array $warnings = [],
        public ?string $posOrderId = null,
    ) {}

    public function departmentOf(int $lineIndex): int
    {
        return $this->lineDepartments[$lineIndex] ?? 1;
    }
}
