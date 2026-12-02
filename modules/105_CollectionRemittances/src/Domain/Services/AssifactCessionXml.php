<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use DOMDocument;
use DOMElement;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Enums\AccountingMode;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * Assifact style cession flow (Law 52/1991 assignment of receivables): the assignor (cedente), the factor or bank (cessionario), the debtors and
 * the assigned invoices with due date and amount, for the pro soluto (without recourse), pro solvendo (with recourse) and the invoice advance
 * (anticipo fatture) operations. The element names follow the Assifact cession flow ("flusso di cessione crediti").
 */
final class AssifactCessionXml
{
    /**
     * @param  list<RemittanceLine>  $lines
     */
    public function generate(RemittanceContext $context, array $lines): string
    {
        if ($lines === []) {
            throw CollectionException::because('empty_batch');
        }

        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;
        $root = $document->createElement('FlussoCessioneCrediti');
        $root->setAttribute('versione', '1.0');
        $document->appendChild($root);

        $type = match ($context->accountingMode) {
            AccountingMode::PRO_SOLUTO => 'PRO_SOLUTO',
            AccountingMode::PRO_SOLVENDO => 'PRO_SOLVENDO',
            default => 'ANTICIPO_FATTURE',
        };

        $total = '0.00';
        foreach ($lines as $line) {
            $total = bcadd($total, $line->amount, 2);
        }

        $header = $this->node($document, $root, 'Testata');
        $this->text($document, $header, 'NumeroDistinta', (string) $context->batchNumber);
        $this->text($document, $header, 'DataDistinta', $context->remittanceDate);
        $this->text($document, $header, 'TipoOperazione', $type);
        $this->text($document, $header, 'Valuta', $context->currency);
        $this->text($document, $header, 'NumeroCrediti', (string) count($lines));
        $this->text($document, $header, 'ImportoTotaleCrediti', $total);
        $this->text($document, $header, 'PercentualeAnticipo', $context->advancePercentage);
        $this->text($document, $header, 'ImportoAnticipo', $context->advanceAmount);

        $assignor = $this->node($document, $root, 'Cedente');
        $this->text($document, $assignor, 'Denominazione', $context->creditorName);
        $this->text($document, $assignor, 'PartitaIvaCodiceFiscale', strtoupper($context->creditorFiscalId));
        $this->text($document, $assignor, 'IBAN', BankingIdentifiers::normalizeIban($context->creditorIban));

        $assignee = $this->node($document, $root, 'Cessionario');
        $this->text($document, $assignee, 'Denominazione', $context->factorName !== '' ? $context->factorName : $context->bankName);
        $this->text($document, $assignee, 'IBAN', BankingIdentifiers::normalizeIban($context->factorIban !== '' ? $context->factorIban : $context->creditorIban));

        $credits = $this->node($document, $root, 'Crediti');

        foreach ($lines as $line) {
            $credit = $this->node($document, $credits, 'Credito');
            $this->text($document, $credit, 'Identificativo', $line->endToEndId);
            $debtor = $this->node($document, $credit, 'Debitore');
            $this->text($document, $debtor, 'Denominazione', $line->debtorName);
            $this->text($document, $debtor, 'PartitaIvaCodiceFiscale', strtoupper($line->debtorFiscalId));
            $this->text($document, $debtor, 'Paese', $line->debtorCountry);
            $invoice = $this->node($document, $credit, 'Fattura');
            $this->text($document, $invoice, 'Numero', $line->invoiceReference);
            $this->text($document, $invoice, 'Data', $line->invoiceDate);
            $this->text($document, $credit, 'DataScadenza', $line->dueDate);
            $this->text($document, $credit, 'Importo', $line->amount);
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
