<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

/**
 * The totals a device froze with the daily Z closure. Amounts are decimal strings; the VAT rows have the shape of the receipt VAT breakdown.
 */
final readonly class ZReportTotals
{
    /**
     * @param  list<array{rate: string, nature: string|null, department: int|null, net: string, vat: string, gross: string}>  $vatBreakdown
     */
    public function __construct(
        public int $zReportNumber,
        public int $receiptsCount,
        public int $voidsCount,
        public int $returnsCount,
        public string $totalCash,
        public string $totalElectronic,
        public string $totalAmount,
        public array $vatBreakdown,
        public ?string $transmissionId = null,
    ) {}
}
