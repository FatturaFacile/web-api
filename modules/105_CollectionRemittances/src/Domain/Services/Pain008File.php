<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use Carbon\CarbonImmutable;
use DOMDocument;
use DOMElement;
use Modules\CollectionRemittances\Domain\Data\RemittanceContext;
use Modules\CollectionRemittances\Domain\Data\RemittanceLine;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * ISO 20022 SEPA Direct Debit initiation (`pain.008.001.02` and `pain.008.001.08`): `CstmrDrctDbtInitn` with the group header and one payment
 * information block per sequence type (FRST / RCUR / OOFF / FNAL) and local instrument (CORE / B2B), each with its direct debit transactions and
 * the mandate related information. The two schemes are never mixed in a block: a Core block is the general (consumer and business) debit with the
 * 8-week unconditional refund right of the debtor; a B2B block is business only and has no refund after settlement.
 */
final class Pain008File
{
    public const array VERSIONS = ['001.02', '001.08'];

    /**
     * @param  list<RemittanceLine>  $lines
     */
    public function generate(RemittanceContext $context, array $lines): string
    {
        $version = in_array($context->pain008Version, self::VERSIONS, true) ? $context->pain008Version : '001.08';

        if ($lines === []) {
            throw CollectionException::because('empty_batch');
        }

        if ($context->creditorIdentifier === null || ! BankingIdentifiers::isValidSepaCreditorId($context->creditorIdentifier)) {
            throw CollectionException::because('invalid_creditor_identifier');
        }

        $groups = [];

        foreach ($lines as $line) {
            $this->assertLine($line);
            $key = $line->scheme?->localInstrument().'|'.$line->sequenceType?->value;
            $groups[$key][] = $line;
        }

        $namespace = 'urn:iso:std:iso:20022:tech:xsd:pain.008.'.$version;
        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;
        $root = $document->createElementNS($namespace, 'Document');
        $document->appendChild($root);
        $initiation = $this->child($document, $root, 'CstmrDrctDbtInitn');

        $total = '0.00';
        foreach ($lines as $line) {
            $total = bcadd($total, $line->amount, 2);
        }

        $messageId = sprintf('SDD%06d%s', $context->batchNumber, CarbonImmutable::parse($context->generatedAt ?? $context->remittanceDate)->format('YmdHis'));
        $header = $this->child($document, $initiation, 'GrpHdr');
        $this->text($document, $header, 'MsgId', $messageId);
        $this->text($document, $header, 'CreDtTm', CarbonImmutable::parse($context->generatedAt ?? $context->remittanceDate.' 00:00:00')->format('Y-m-d\TH:i:s'));
        $this->text($document, $header, 'NbOfTxs', (string) count($lines));
        $this->text($document, $header, 'CtrlSum', $total);
        $initiatingParty = $this->child($document, $header, 'InitgPty');
        $this->text($document, $initiatingParty, 'Nm', $this->name($context->creditorName));

        $index = 0;
        foreach ($groups as $group) {
            $index++;
            $first = $group[0];
            $sum = '0.00';
            foreach ($group as $line) {
                $sum = bcadd($sum, $line->amount, 2);
            }

            $block = $this->child($document, $initiation, 'PmtInf');
            $this->text($document, $block, 'PmtInfId', $messageId.'-'.$index);
            $this->text($document, $block, 'PmtMtd', 'DD');
            $this->text($document, $block, 'BtchBookg', 'true');
            $this->text($document, $block, 'NbOfTxs', (string) count($group));
            $this->text($document, $block, 'CtrlSum', $sum);

            $type = $this->child($document, $block, 'PmtTpInf');
            $this->text($document, $this->child($document, $type, 'SvcLvl'), 'Cd', 'SEPA');
            $this->text($document, $this->child($document, $type, 'LclInstrm'), 'Cd', (string) $first->scheme?->localInstrument());
            $this->text($document, $type, 'SeqTp', (string) $first->sequenceType?->value);

            $this->text($document, $block, 'ReqdColltnDt', $context->executionDate);

            $creditor = $this->child($document, $block, 'Cdtr');
            $this->text($document, $creditor, 'Nm', $this->name($context->creditorName));
            if ($context->creditorStreet !== '' || $context->creditorCity !== '') {
                $address = $this->child($document, $creditor, 'PstlAdr');
                $this->text($document, $address, 'Ctry', $context->creditorCountry);
                foreach (array_filter([$context->creditorStreet, trim($context->creditorPostalCode.' '.$context->creditorCity)]) as $addressLine) {
                    $this->text($document, $address, 'AdrLine', $addressLine);
                }
            }

            $this->text($document, $this->child($document, $this->child($document, $block, 'CdtrAcct'), 'Id'), 'IBAN', BankingIdentifiers::normalizeIban($context->creditorIban));
            $this->agent($document, $block, 'CdtrAgt', $context->creditorBic, $version);
            $this->text($document, $block, 'ChrgBr', 'SLEV');

            $scheme = $this->child($document, $this->child($document, $block, 'CdtrSchmeId'), 'Id');
            $other = $this->child($document, $this->child($document, $scheme, 'PrvtId'), 'Othr');
            $this->text($document, $other, 'Id', (string) $context->creditorIdentifier);
            $this->text($document, $this->child($document, $other, 'SchmeNm'), 'Prtry', 'SEPA');

            foreach ($group as $line) {
                $transaction = $this->child($document, $block, 'DrctDbtTxInf');
                $this->text($document, $this->child($document, $transaction, 'PmtId'), 'EndToEndId', $line->endToEndId);
                $amount = $this->text($document, $transaction, 'InstdAmt', $line->amount);
                $amount->setAttribute('Ccy', $context->currency);

                $mandate = $this->child($document, $this->child($document, $transaction, 'DrctDbtTx'), 'MndtRltdInf');
                $this->text($document, $mandate, 'MndtId', (string) $line->mandateReference);
                $this->text($document, $mandate, 'DtOfSgntr', (string) $line->mandateSignedAt);

                $this->agent($document, $transaction, 'DbtrAgt', $line->debtorBic, $version);
                $this->text($document, $this->child($document, $transaction, 'Dbtr'), 'Nm', $this->name($line->debtorName));
                $this->text($document, $this->child($document, $this->child($document, $transaction, 'DbtrAcct'), 'Id'), 'IBAN', BankingIdentifiers::normalizeIban($line->debtorIban));
                $this->text($document, $this->child($document, $transaction, 'RmtInf'), 'Ustrd', mb_substr('Fattura '.$line->invoiceReference.' del '.CarbonImmutable::parse($line->invoiceDate)->format('d/m/Y'), 0, 140));
            }
        }

        return (string) $document->saveXML();
    }

    /**
     * Business rules of a line, applied before the XML is built.
     */
    private function assertLine(RemittanceLine $line): void
    {
        if ($line->scheme === null || ! $line->scheme->isSepa()) {
            throw CollectionException::because('scheme_not_sepa', ['invoice' => $line->invoiceReference]);
        }

        if ($line->mandateReference === null || $line->mandateSignedAt === null || $line->sequenceType === null) {
            throw CollectionException::because('mandate_incomplete', ['invoice' => $line->invoiceReference]);
        }

        if (! BankingIdentifiers::isValidIban($line->debtorIban)) {
            throw CollectionException::because('invalid_debtor_iban', ['invoice' => $line->invoiceReference]);
        }
    }

    private function child(DOMDocument $document, DOMElement $parent, string $name): DOMElement
    {
        $element = $document->createElementNS($document->documentElement?->namespaceURI, $name);
        $parent->appendChild($element);

        return $element;
    }

    private function text(DOMDocument $document, DOMElement $parent, string $name, string $value): DOMElement
    {
        $element = $this->child($document, $parent, $name);
        $element->appendChild($document->createTextNode($value));

        return $element;
    }

    /** Financial institution: the BIC (`BIC` in .02, `BICFI` in .08) or `NOTPROVIDED` (SEPA IBAN-only). */
    private function agent(DOMDocument $document, DOMElement $parent, string $name, ?string $bic, string $version): void
    {
        $institution = $this->child($document, $this->child($document, $parent, $name), 'FinInstnId');

        if ($bic !== null && $bic !== '' && BankingIdentifiers::isValidBic($bic)) {
            $this->text($document, $institution, $version === '001.02' ? 'BIC' : 'BICFI', strtoupper($bic));

            return;
        }

        $this->text($document, $this->child($document, $institution, 'Othr'), 'Id', 'NOTPROVIDED');
    }

    /** SEPA name: up to 70 characters, Latin character set. */
    private function name(string $value): string
    {
        $converted = iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', $value);

        return mb_substr(trim(preg_replace('/[^A-Za-z0-9 \/\-?:().,\'+&]/', '', $converted === false ? $value : $converted) ?? ''), 0, 70);
    }
}
