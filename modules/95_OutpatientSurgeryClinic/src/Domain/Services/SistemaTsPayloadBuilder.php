<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Services;

use DOMDocument;
use DOMElement;

/**
 * Builds the transmission payload of the Sistema Tessera Sanitaria (Italy) for the health expenses of the private patient of an episode of care: owner
 * (the structure) with its P/IVA, the expense document with date, number and traceable payment flag, the fiscal code of the citizen (omitted when the
 * patient opposed to the use of the data), and one expense entry per amount with the expense type SR (healthcare services), the VAT rate and the natura
 * N4 (exempt art. 10 n. 18). Structure taken from the technical specifications of the 730 pre-filled return; not a certified schema validation.
 */
final class SistemaTsPayloadBuilder
{
    /**
     * @param  array{owner_vat_number: string, owner_tax_code: string|null, document_number: string, document_date: string, payment_date: string, payment_traceable: bool, patient_tax_code: string|null, patient_opposition: bool, expenses: list<array{expense_type: string, amount: float, vat_rate: float, vat_nature: string|null}>, flag_operation: string}  $payload
     */
    public function generate(array $payload): string
    {
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;

        $root = $document->createElement('SpesaSanitaria');
        $document->appendChild($root);

        $owner = $this->child($document, $root, 'proprietario');
        $this->text($document, $owner, 'codiceFiscaleProprietario', (string) ($payload['owner_tax_code'] ?? ''));
        $this->text($document, $owner, 'partitaIva', $payload['owner_vat_number']);

        $expenseDocument = $this->child($document, $root, 'documentoSpesa');
        $id = $this->child($document, $expenseDocument, 'idSpesa');
        $this->text($document, $id, 'pIva', $payload['owner_vat_number']);
        $this->text($document, $id, 'dataEmissione', $payload['document_date']);
        $this->text($document, $id, 'numDocFiscale', $payload['document_number']);

        $this->text($document, $expenseDocument, 'dataPagamento', $payload['payment_date']);
        $this->text($document, $expenseDocument, 'flagOperazione', $payload['flag_operation']);

        if ($payload['patient_opposition']) {
            $this->text($document, $expenseDocument, 'opposizione', '1');
        } elseif ($payload['patient_tax_code'] !== null) {
            $this->text($document, $expenseDocument, 'cfCittadino', $payload['patient_tax_code']);
        }

        foreach ($payload['expenses'] as $expense) {
            $entry = $this->child($document, $expenseDocument, 'voceSpesa');
            $this->text($document, $entry, 'tipoSpesa', $expense['expense_type']);
            $this->text($document, $entry, 'importo', number_format($expense['amount'], 2, '.', ''));
            $this->text($document, $entry, 'aliquotaIVA', number_format($expense['vat_rate'], 2, '.', ''));

            if ($expense['vat_nature'] !== null) {
                $this->text($document, $entry, 'naturaIVA', $expense['vat_nature']);
            }
        }

        $this->text($document, $expenseDocument, 'pagamentoTracciato', $payload['payment_traceable'] ? 'SI' : 'NO');

        return (string) $document->saveXML();
    }

    private function child(DOMDocument $document, DOMElement $parent, string $name): DOMElement
    {
        $element = $document->createElement($name);
        $parent->appendChild($element);

        return $element;
    }

    private function text(DOMDocument $document, DOMElement $parent, string $name, string $value): void
    {
        $this->child($document, $parent, $name)->appendChild($document->createTextNode($value));
    }
}
