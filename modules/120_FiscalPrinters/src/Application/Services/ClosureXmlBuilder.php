<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use DOMDocument;
use DOMElement;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The Z report of a closure as XML. Italy gets the corrispettivi message (`DatiCorrispettivi`, format COR10: the VAT summary per rate and nature, the
 * number of commercial documents and the cash and electronic takings, with the serial number of the RT); Switzerland gets a plain daily closure
 * report with the UID-MWST and the MWST summary.
 */
final class ClosureXmlBuilder
{
    public function build(FiscalPrinterDevice $device, string $date, ZReportTotals $totals): string
    {
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;

        $device->country_code === 'IT' ? $this->italian($document, $device, $date, $totals) : $this->swiss($document, $device, $date, $totals);

        return (string) $document->saveXML();
    }

    private function italian(DOMDocument $document, FiscalPrinterDevice $device, string $date, ZReportTotals $totals): void
    {
        $root = $this->append($document, $document, 'DatiCorrispettivi');
        $root->setAttribute('versione', 'COR10');
        $this->append($document, $this->append($document, $root, 'Trasmissione'), 'Formato', 'COR10');

        $rt = $this->append($document, $root, 'DatiRT');
        $this->append($document, $rt, 'Matricola', (string) $device->matricola_rt);
        $this->append($document, $rt, 'DataOraRilevazione', $date.'T23:59:59');
        $this->append($document, $rt, 'NumeroZ', (string) $totals->zReportNumber);

        foreach ($totals->vatBreakdown as $row) {
            $summary = $this->append($document, $rt, 'Riepilogo');
            $vat = $this->append($document, $summary, 'IVA');
            $this->append($document, $vat, 'AliquotaIVA', $row['rate']);

            if ($row['nature'] !== null) {
                $this->append($document, $vat, 'Natura', $row['nature']);
            }

            $this->append($document, $summary, 'Ammontare', $row['net']);
            $this->append($document, $summary, 'ImportoParziale', $row['gross']);
            $this->append($document, $summary, 'Imposta', $row['vat']);
        }

        $sums = $this->append($document, $rt, 'Totali');
        $this->append($document, $sums, 'NumeroDocCommerciali', (string) $totals->receiptsCount);
        $this->append($document, $sums, 'NumeroDocAnnullati', (string) $totals->voidsCount);
        $this->append($document, $sums, 'NumeroDocResi', (string) $totals->returnsCount);
        $this->append($document, $sums, 'PagatoContanti', $totals->totalCash);
        $this->append($document, $sums, 'PagatoElettronico', $totals->totalElectronic);
    }

    private function swiss(DOMDocument $document, FiscalPrinterDevice $device, string $date, ZReportTotals $totals): void
    {
        $root = $this->append($document, $document, 'DailyClosure');
        $root->setAttribute('country', 'CH');
        $this->append($document, $root, 'UidMwst', (string) $device->uid_mwst);
        $this->append($document, $root, 'Date', $date);
        $this->append($document, $root, 'ClosureNumber', (string) $totals->zReportNumber);

        foreach ($totals->vatBreakdown as $row) {
            $summary = $this->append($document, $root, 'MwstSummary');
            $summary->setAttribute('rate', $row['rate']);
            $this->append($document, $summary, 'Net', $row['net']);
            $this->append($document, $summary, 'Mwst', $row['vat']);
            $this->append($document, $summary, 'Gross', $row['gross']);
        }

        $this->append($document, $root, 'Receipts', (string) $totals->receiptsCount);
        $this->append($document, $root, 'Voids', (string) $totals->voidsCount);
        $this->append($document, $root, 'Returns', (string) $totals->returnsCount);
        $this->append($document, $root, 'Cash', $totals->totalCash);
        $this->append($document, $root, 'Electronic', $totals->totalElectronic);
        $this->append($document, $root, 'Total', $totals->totalAmount);
    }

    private function append(DOMDocument $document, DOMDocument|DOMElement $parent, string $name, ?string $text = null): DOMElement
    {
        $element = $text === null ? $document->createElement($name) : $document->createElement($name, htmlspecialchars($text, ENT_XML1 | ENT_QUOTES, 'UTF-8'));
        $parent->appendChild($element);

        return $element;
    }
}
