<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Protocols;

use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The native LAN XML protocol of the Epson FP-81 II and FP-90 III (`/cgi-bin/fpmate.cgi`): a SOAP envelope around the fiscal commands. Prices are
 * integer cents of the gross amount; a void or a return opens with the message that names the original receipt (message type 4).
 */
final class EpsonFiscalXmlBuilder extends AbstractXmlProtocolBuilder
{
    public const string Endpoint = '/cgi-bin/fpmate.cgi';

    public function protocol(): DriverProtocol
    {
        return DriverProtocol::EpsonFiscalXml;
    }

    public function buildReceipt(PreparedReceipt $receipt, FiscalPrinterDevice $device): string
    {
        $reversal = $receipt->documentType->isReversal();
        $commands = '<beginFiscalReceipt operator="1"/>';

        if ($receipt->originalReferenceText !== null) {
            $commands .= sprintf('<printRecMessage operator="1" messageType="4" index="1" font="1" message="%s"/>', $this->escape($receipt->originalReferenceText));
        }

        foreach ($receipt->lines as $index => $line) {
            $commands .= sprintf(
                '<%s operator="1" description="%s" quantity="1" unitPrice="%d" department="%d" justification="1"/>',
                $reversal ? 'printRecRefund' : 'printRecItem',
                $this->escape($this->lineText($line->description, $line->quantity)),
                $this->cents($line->gross()),
                $receipt->departmentOf($index),
            );
        }

        if ($receipt->customerTaxId !== null) {
            $commands .= sprintf('<printRecMessage operator="1" messageType="3" index="1" font="1" message="%s"/>', $this->escape('CF/PIVA '.$receipt->customerTaxId));
        }

        if ($receipt->lotteryCode !== null) {
            $commands .= sprintf('<printRecLotteryID operator="1" code="%1$s"/><printBarCode operator="1" position="900" width="2" height="60" hRIPosition="2" hRIFont="A" codeType="CODE128" code="%1$s"/>', $receipt->lotteryCode);
        }

        if (bccomp($receipt->cashAmount, '0', 2) > 0) {
            $commands .= sprintf('<printRecTotal operator="1" description="Contanti" payment="%d" paymentType="0" index="1" justification="1"/>', $this->cents($receipt->cashAmount));
        }

        if (bccomp($receipt->electronicAmount, '0', 2) > 0) {
            $commands .= sprintf('<printRecTotal operator="1" description="Pagamento elettronico" payment="%d" paymentType="2" index="1" justification="1"/>', $this->cents($receipt->electronicAmount));
        }

        return $this->envelope('<printerFiscalReceipt>'.$commands.'<endFiscalReceipt operator="1"/></printerFiscalReceipt>');
    }

    public function buildZClosure(FiscalPrinterDevice $device, string $date): string
    {
        return $this->envelope('<printerFiscalReport><displayText operator="1" data="Chiusura '.$this->escape($date).'"/><printZReport operator="1"/></printerFiscalReport>');
    }

    public function buildStatusRequest(FiscalPrinterDevice $device): string
    {
        return $this->envelope('<printerCommand><queryPrinterStatus operator="1" statusType="1"/></printerCommand>');
    }

    protected function responseRoot(): string
    {
        return 'response';
    }

    private function envelope(string $body): string
    {
        return '<?xml version="1.0" encoding="UTF-8"?><s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body>'.$body.'</s:Body></s:Envelope>';
    }
}
