<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Support;

use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use SimpleXMLElement;
use Throwable;

/**
 * Reads the header facts of a FatturaPA XML (document type, number, date, total, issuer and recipient) so a queued invoice can be
 * listed before the API has answered. Namespace agnostic; documents with a DOCTYPE are refused (no external entities).
 */
final class FatturaXmlInspector
{
    /**
     * @return array{document_type: string|null, document_number: string|null, issue_date: string|null, currency: string|null, total: float|null, issuer_vat: string|null, issuer_name: string|null, recipient_name: string|null, recipient_code: string|null}
     */
    public function inspect(string $xml): array
    {
        if (stripos($xml, '<!DOCTYPE') !== false || stripos($xml, '<!ENTITY') !== false) {
            throw new OpenApiInvoiceException('xml_forbidden_doctype', 'The XML must not declare a DOCTYPE.', 422);
        }

        $previous = libxml_use_internal_errors(true);

        try {
            $document = new SimpleXMLElement($xml, LIBXML_NONET);
        } catch (Throwable) {
            throw new OpenApiInvoiceException('xml_not_well_formed', 'The XML is not well formed.', 422);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }

        if ($document->getName() !== 'FatturaElettronica') {
            throw new OpenApiInvoiceException('xml_not_fattura', 'The XML is not a FatturaPA document.', 422);
        }

        $vat = $this->first($document, "//*[local-name()='CedentePrestatore']//*[local-name()='IdFiscaleIVA']/*[local-name()='IdCodice']");
        $country = $this->first($document, "//*[local-name()='CedentePrestatore']//*[local-name()='IdFiscaleIVA']/*[local-name()='IdPaese']");
        $total = $this->first($document, "//*[local-name()='DatiGeneraleDocumento']/*[local-name()='ImportoTotaleDocumento']");

        return [
            'document_type' => $this->first($document, "//*[local-name()='DatiGeneraleDocumento']/*[local-name()='TipoDocumento']"),
            'document_number' => $this->first($document, "//*[local-name()='DatiGeneraleDocumento']/*[local-name()='Numero']"),
            'issue_date' => $this->first($document, "//*[local-name()='DatiGeneraleDocumento']/*[local-name()='Data']"),
            'currency' => $this->first($document, "//*[local-name()='DatiGeneraleDocumento']/*[local-name()='Divisa']"),
            'total' => is_numeric($total) ? (float) $total : null,
            'issuer_vat' => $vat === null ? null : ($country ?? 'IT').$vat,
            'issuer_name' => $this->first($document, "//*[local-name()='CedentePrestatore']//*[local-name()='Denominazione']"),
            'recipient_name' => $this->first($document, "//*[local-name()='CessionarioCommittente']//*[local-name()='Denominazione']"),
            'recipient_code' => $this->first($document, "//*[local-name()='DatiTrasmissione']/*[local-name()='CodiceDestinatario']"),
        ];
    }

    private function first(SimpleXMLElement $document, string $xpath): ?string
    {
        $nodes = $document->xpath($xpath);

        if (! is_array($nodes) || $nodes === []) {
            return null;
        }

        $value = trim((string) $nodes[0]);

        return $value === '' ? null : $value;
    }
}
