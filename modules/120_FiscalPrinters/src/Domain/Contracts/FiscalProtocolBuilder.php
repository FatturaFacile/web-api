<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Contracts;

use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceReceiptResult;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * Speaks one device protocol: builds the requests (receipt, Z closure, status) and reads the answers. The `simulate*` methods write the answer a
 * healthy device would give, so that the simulated transport exercises the same parsing as a real one.
 */
interface FiscalProtocolBuilder
{
    public function protocol(): DriverProtocol;

    public function buildReceipt(PreparedReceipt $receipt, FiscalPrinterDevice $device): string;

    public function buildZClosure(FiscalPrinterDevice $device, string $date): string;

    public function buildStatusRequest(FiscalPrinterDevice $device): string;

    public function parseReceiptResponse(string $raw): DeviceReceiptResult;

    /**
     * Whether the device itself closes the day and reports the totals. A printer that does not (Swiss ESC/POS) gets its closure totals from the
     * receipts the application issued.
     */
    public function reportsZClosure(): bool;

    public function parseZReport(string $raw): ZReportTotals;

    public function parseStatus(string $raw): DeviceStatusReport;

    public function simulateReceiptResponse(int $zClosureNumber, int $progressiveNumber): string;

    public function simulateZResponse(ZReportTotals $totals): string;

    public function simulateStatusResponse(DeviceStatusReport $status): string;
}
