<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Protocols;

use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The XML/socket protocol of the Custom (K3, Big Plus) fiscal printers: one `Receipt` element per document, amounts as decimals, the payment forms and
 * the original receipt of a void or a return as child elements.
 */
final class CustomProtocolBuilder extends AbstractXmlProtocolBuilder
{
    public function protocol(): DriverProtocol
    {
        return DriverProtocol::CustomProtocol;
    }

    public function buildReceipt(PreparedReceipt $receipt, FiscalPrinterDevice $device): string
    {
        $type = match ($receipt->documentType) {
            ReceiptDocumentType::SaleReceipt => 'sale',
            ReceiptDocumentType::VoidReceipt => 'void',
            ReceiptDocumentType::ReturnReceipt => 'return',
        };
        $body = '';

        if ($receipt->original !== null && $receipt->documentType->isReversal()) {
            $body .= sprintf(
                '<Reference rtSerial="%s" date="%s" zNumber="%d" receiptNumber="%d"/>',
                $this->escape((string) $receipt->original->matricolaRt),
                $this->escape((string) $receipt->original->emissionDate),
                (int) $receipt->original->zClosureNumber,
                (int) $receipt->original->receiptNumber,
            );
        }

        foreach ($receipt->lines as $index => $line) {
            $body .= sprintf(
                '<Item description="%s" quantity="1" price="%s" department="%d"/>',
                $this->escape($this->lineText($line->description, $line->quantity)),
                $line->gross(),
                $receipt->departmentOf($index),
            );
        }

        if (bccomp($receipt->cashAmount, '0', 2) > 0) {
            $body .= sprintf('<Payment type="cash" amount="%s"/>', $receipt->cashAmount);
        }

        if (bccomp($receipt->electronicAmount, '0', 2) > 0) {
            $body .= sprintf('<Payment type="electronic" amount="%s"/>', $receipt->electronicAmount);
        }

        if ($receipt->lotteryCode !== null) {
            $body .= sprintf('<Lottery code="%s" barcode="CODE128"/>', $receipt->lotteryCode);
        }

        if ($receipt->customerTaxId !== null) {
            $body .= sprintf('<Customer taxId="%s"/>', $this->escape($receipt->customerTaxId));
        }

        return sprintf('<?xml version="1.0" encoding="UTF-8"?><CustomFiscal><Receipt type="%s" total="%s">%s</Receipt></CustomFiscal>', $type, $receipt->totalAmount, $body);
    }

    public function buildZClosure(FiscalPrinterDevice $device, string $date): string
    {
        return sprintf('<?xml version="1.0" encoding="UTF-8"?><CustomFiscal><Report type="Z" date="%s"/></CustomFiscal>', $this->escape($date));
    }

    public function buildStatusRequest(FiscalPrinterDevice $device): string
    {
        return '<?xml version="1.0" encoding="UTF-8"?><CustomFiscal><Status/></CustomFiscal>';
    }

    protected function responseRoot(): string
    {
        return 'CustomResponse';
    }
}
