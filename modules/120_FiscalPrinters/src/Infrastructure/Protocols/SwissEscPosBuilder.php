<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Protocols;

use Modules\FiscalPrinters\Domain\Contracts\FiscalProtocolBuilder;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceReceiptResult;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The Swiss Kassenbon on an ESC/POS thermal printer: the receipt is built as the printer's byte stream (42 columns, MWST summary, UID-MWST, the cash
 * rounding line) and travels base64 encoded. These printers do not number receipts or close the day, so the application numbers them and the closure
 * totals come from the receipts it issued.
 */
final class SwissEscPosBuilder implements FiscalProtocolBuilder
{
    private const int Columns = 42;

    private const string Init = "\x1B@";

    private const string Left = "\x1Ba\x00";

    private const string Center = "\x1Ba\x01";

    private const string BoldOn = "\x1BE\x01";

    private const string BoldOff = "\x1BE\x00";

    private const string Cut = "\x1DV\x42\x00";

    public function protocol(): DriverProtocol
    {
        return DriverProtocol::SwissEscPos;
    }

    public function buildReceipt(PreparedReceipt $receipt, FiscalPrinterDevice $device): string
    {
        $title = match ($receipt->documentType) {
            ReceiptDocumentType::SaleReceipt => 'KASSENBON',
            ReceiptDocumentType::VoidReceipt => 'STORNO',
            ReceiptDocumentType::ReturnReceipt => 'RETOUR',
        };

        $out = self::Init.self::Center.self::BoldOn.$this->ascii($device->name)."\n".self::BoldOff.$this->ascii($title)."\n";
        $out .= $this->ascii((string) $receipt->uidMwst)."\n".self::Left.str_repeat('-', self::Columns)."\n";

        if ($receipt->originalReferenceText !== null) {
            $out .= $this->ascii($receipt->originalReferenceText)."\n";
        }

        foreach ($receipt->lines as $line) {
            $out .= $this->row($this->ascii(mb_substr($line->description, 0, 24)).' '.$line->quantity.' x '.bcadd($line->unitPrice, '0', 2), $line->gross())."\n";
        }

        $out .= str_repeat('-', self::Columns)."\n";

        foreach ($receipt->vatBreakdown as $row) {
            $out .= $this->row('MWST '.$row['rate'].'% / NETTO '.$row['net'], $row['vat'])."\n";
        }

        $out .= self::BoldOn.$this->row('TOTAL CHF', $receipt->totalAmount)."\n".self::BoldOff;

        if (bccomp($receipt->cashRoundingDelta, '0', 2) !== 0) {
            $out .= $this->row('RUNDUNG 0.05', $receipt->cashRoundingDelta)."\n";
        }

        if (bccomp($receipt->cashAmount, '0', 2) > 0) {
            $out .= $this->row('BAR', $receipt->cashAmount)."\n";
        }

        if (bccomp($receipt->electronicAmount, '0', 2) > 0) {
            $out .= $this->row('KARTE / TWINT', $receipt->electronicAmount)."\n";
        }

        return base64_encode($out."\n\n".self::Cut);
    }

    public function buildZClosure(FiscalPrinterDevice $device, string $date): string
    {
        return base64_encode(self::Init.self::Center.self::BoldOn.'TAGESABSCHLUSS '.$this->ascii($date)."\n".self::BoldOff.$this->ascii($device->name)."\n\n\n".self::Cut);
    }

    public function buildStatusRequest(FiscalPrinterDevice $device): string
    {
        // DLE EOT 1: real-time printer status.
        return base64_encode("\x10\x04\x01");
    }

    public function parseReceiptResponse(string $raw): DeviceReceiptResult
    {
        $raw = trim($raw);

        if ($raw === '') {
            return new DeviceReceiptResult(true, null, null);
        }

        $parts = explode(';', $raw);

        if (strtoupper($parts[0]) !== 'OK') {
            return new DeviceReceiptResult(false, null, null, $parts[1] ?? $raw);
        }

        return new DeviceReceiptResult(true, isset($parts[1]) && $parts[1] !== '' ? (int) $parts[1] : null, isset($parts[2]) && $parts[2] !== '' ? (int) $parts[2] : null);
    }

    public function reportsZClosure(): bool
    {
        return false;
    }

    public function parseZReport(string $raw): ZReportTotals
    {
        throw FiscalComplianceException::invalid('device', 'z_closure_not_reported');
    }

    public function parseStatus(string $raw): DeviceStatusReport
    {
        $parts = explode(';', trim($raw));

        if ($parts[0] !== 'STATUS') {
            return new DeviceStatusReport(DeviceStatus::Error, null, 0, true, false);
        }

        return new DeviceStatusReport(
            status: DeviceStatus::tryFrom($parts[1] ?? '') ?? DeviceStatus::Error,
            firmwareVersion: ($parts[4] ?? '') === '' ? null : $parts[4],
            fiscalMemoryUsedPercent: (int) ($parts[3] ?? 0),
            paperOk: ($parts[2] ?? 'ok') !== 'out',
            zClosureRequired: ($parts[5] ?? '0') === '1',
        );
    }

    public function simulateReceiptResponse(int $zClosureNumber, int $progressiveNumber): string
    {
        return 'OK;'.$progressiveNumber.';'.$zClosureNumber;
    }

    public function simulateZResponse(ZReportTotals $totals): string
    {
        return 'OK;'.$totals->zReportNumber;
    }

    public function simulateStatusResponse(DeviceStatusReport $status): string
    {
        return sprintf('STATUS;%s;%s;%d;%s;%d', $status->status->value, $status->paperOk ? 'ok' : 'out', $status->fiscalMemoryUsedPercent, (string) $status->firmwareVersion, $status->zClosureRequired ? 1 : 0);
    }

    private function row(string $left, string $right): string
    {
        $space = max(1, self::Columns - strlen($left) - strlen($right));

        return $left.str_repeat(' ', $space).$right;
    }

    /**
     * Thermal printers print a single-byte code page: umlauts and accents are written without them.
     */
    private function ascii(string $text): string
    {
        $converted = iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', $text);

        return $converted === false ? preg_replace('/[^\x20-\x7E]/', '?', $text) ?? '' : $converted;
    }
}
