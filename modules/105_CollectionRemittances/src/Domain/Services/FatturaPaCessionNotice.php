<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use DOMDocument;
use DOMElement;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * The credit cession metadata of the Italian e-invoicing (FatturaPA 1.2.x): for every assigned invoice the `DatiPagamento` block the debtor must
 * receive after the cession, with the assignee (cessionario) as `Beneficiario` and its IBAN, and the `CessionarioCommittente` data of the debtor
 * to quote in the notification. The assignee also appears as `TerzoIntermediarioSoggettoEmittente` when it transmits the invoices on behalf of the
 * assignor. This is a notice that accompanies the invoices, not the invoice itself.
 */
final class FatturaPaCessionNotice
{
    /**
     * @param  list<RemittanceLine>  $lines
     */
    public function generate(RemittanceContext $context, array $lines): string
    {
        if ($lines === []) {
            throw CollectionException::because('empty_batch');
        }

        $factor = $context->factorName !== '' ? $context->factorName : $context->bankName;
        $factorIban = BankingIdentifiers::normalizeIban($context->factorIban !== '' ? $context->factorIban : $context->creditorIban);

        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;
        $root = $document->createElement('ComunicazioneCessioneCredito');
        $root->setAttribute('versione', 'FPR12');
        $document->appendChild($root);

        $intermediary = $this->node($document, $root, 'TerzoIntermediarioSoggettoEmittente');
        $this->text($document, $this->node($document, $intermediary, 'DatiAnagrafici'), 'Denominazione', $factor);

        $assignor = $this->node($document, $root, 'CedentePrestatore');
        $anagraphic = $this->node($document, $assignor, 'DatiAnagrafici');
        $this->text($document, $anagraphic, 'IdFiscaleIVA', strtoupper($context->creditorFiscalId));
        $this->text($document, $anagraphic, 'Denominazione', $context->creditorName);

        foreach ($lines as $line) {
            $entry = $this->node($document, $root, 'DatiCessionario');
            $this->text($document, $entry, 'NumeroFattura', $line->invoiceReference);
            $this->text($document, $entry, 'DataFattura', $line->invoiceDate);

            $debtor = $this->node($document, $entry, 'CessionarioCommittente');
            $this->text($document, $debtor, 'Denominazione', $line->debtorName);
            $this->text($document, $debtor, 'IdFiscaleIVA', strtoupper($line->debtorFiscalId));

            $payment = $this->node($document, $entry, 'DatiPagamento');
            $this->text($document, $payment, 'CondizioniPagamento', 'TP02');
            $detail = $this->node($document, $payment, 'DettaglioPagamento');
            $this->text($document, $detail, 'Beneficiario', $factor);
            $this->text($document, $detail, 'ModalitaPagamento', 'MP05');
            $this->text($document, $detail, 'DataScadenzaPagamento', $line->dueDate);
            $this->text($document, $detail, 'ImportoPagamento', $line->amount);
            $this->text($document, $detail, 'IBAN', $factorIban);
        }

        return (string) $document->saveXML();
    }

    private function node(DOMDocument $document, DOMElement $parent, string $name): DOMElement
    {
        $element = $document->createElement($name);
        $parent->appendChild($element);

        return $element;
    }

    private function text(DOMDocument $document, DOMElement $parent, string $name, string $value): void
    {
        $element = $document->createElement($name);
        $element->appendChild($document->createTextNode($value));
        $parent->appendChild($element);
    }
}
