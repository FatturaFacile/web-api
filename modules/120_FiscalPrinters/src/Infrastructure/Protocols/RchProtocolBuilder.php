<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Protocols;

use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The XML payload of the RCH, Olivetti and Ditron registratori, one `Row` per command. The serial line of these devices is flow controlled, so the
 * payload is framed with the XON (0x11) and XOFF (0x13) control characters the printer waits for.
 */
final class RchProtocolBuilder extends AbstractXmlProtocolBuilder
{
    public const string Xon = "\x11";

    public const string Xoff = "\x13";

    public function protocol(): DriverProtocol
    {
        return DriverProtocol::RchProtocol;
    }

    public function buildReceipt(PreparedReceipt $receipt, FiscalPrinterDevice $device): string
    {
        $type = match ($receipt->documentType) {
            ReceiptDocumentType::SaleReceipt => 'sale',
            ReceiptDocumentType::VoidReceipt => 'void',
            ReceiptDocumentType::ReturnReceipt => 'return',
        };
        $rows = '';

        if ($receipt->originalReferenceText !== null) {
            $rows .= sprintf('<Row type="reference" text="%s"/>', $this->escape($receipt->originalReferenceText));
        }

        foreach ($receipt->lines as $index => $line) {
            $rows .= sprintf(
                '<Row type="item" description="%s" qty="1" price="%s" dept="%d"/>',
                $this->escape($this->lineText($line->description, $line->quantity)),
                $line->gross(),
                $receipt->departmentOf($index),
            );
        }

        if ($receipt->customerTaxId !== null) {
            $rows .= sprintf('<Row type="customer" taxId="%s"/>', $this->escape($receipt->customerTaxId));
        }

        if ($receipt->lotteryCode !== null) {
            $rows .= sprintf('<Row type="lottery" code="%s"/><Row type="barcode" symbology="CODE128" data="%s"/>', $receipt->lotteryCode, $receipt->lotteryCode);
        }

        if (bccomp($receipt->cashAmount, '0', 2) > 0) {
            $rows .= sprintf('<Row type="payment" method="cash" amount="%s"/>', $receipt->cashAmount);
        }

        if (bccomp($receipt->electronicAmount, '0', 2) > 0) {
            $rows .= sprintf('<Row type="payment" method="electronic" amount="%s"/>', $receipt->electronicAmount);
        }

        return $this->frame(sprintf('<RCHXml><Document type="%s" total="%s">%s</Document></RCHXml>', $type, $receipt->totalAmount, $rows));
    }

    public function buildZClosure(FiscalPrinterDevice $device, string $date): string
    {
        return $this->frame(sprintf('<RCHXml><Report type="Z" date="%s"/></RCHXml>', $this->escape($date)));
    }

    public function buildStatusRequest(FiscalPrinterDevice $device): string
    {
        return $this->frame('<RCHXml><Status/></RCHXml>');
    }

    protected function responseRoot(): string
    {
        return 'RchResponse';
    }

    private function frame(string $xml): string
    {
        return self::Xon.'<?xml version="1.0" encoding="UTF-8"?>'.$xml.self::Xoff;
    }
}
