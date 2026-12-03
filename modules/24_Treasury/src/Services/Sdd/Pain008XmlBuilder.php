<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use DOMDocument;
use DOMElement;
use InvalidArgumentException;

/**
 * Builds the pain.008.001.02 (customer direct debit initiation) document of the SEPA Core and B2B schemes as the Italian
 * CBI guidelines use it. The transactions are grouped by sequence type (a payment information block has one `SeqTp`);
 * the CBI initiating party identifier (CUC) goes into `GrpHdr/InitgPty/Id/OrgId/Othr`.
 */
final class Pain008XmlBuilder
{
    public const string NAMESPACE_URI = 'urn:iso:std:iso:20022:tech:xsd:pain.008.001.02';

    public const string CBI_ISSUER = 'CBI';

    /**
     * @throws InvalidArgumentException when the message has no transactions or an unknown scheme
     */
    public function build(Pain008Message $message): string
    {
        if ($message->transactions === []) {
            throw new InvalidArgumentException('A collection file needs at least one direct debit.');
        }

        if (! in_array($message->scheme, ['CORE', 'B2B'], true)) {
            throw new InvalidArgumentException('The scheme of a collection file is CORE or B2B.');
        }

        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $document = $dom->createElementNS(self::NAMESPACE_URI, 'Document');
        $dom->appendChild($document);
        $root = $this->child($dom, $document, 'CstmrDrctDbtInitn');

        $total = '0.00';

        foreach ($message->transactions as $transaction) {
            $total = bcadd($total, $transaction->amount, 2);
        }

        $header = $this->child($dom, $root, 'GrpHdr');
        $this->child($dom, $header, 'MsgId', $this->text($message->messageId, 35));
        $this->child($dom, $header, 'CreDtTm', $message->createdAt->format('Y-m-d\TH:i:s'));
        $this->child($dom, $header, 'NbOfTxs', (string) count($message->transactions));
        $this->child($dom, $header, 'CtrlSum', $total);
        $initiator = $this->child($dom, $header, 'InitgPty');
        $this->child($dom, $initiator, 'Nm', $this->text($message->creditorName, 70));

        if ($message->cuc !== null && $message->cuc !== '') {
            $other = $this->child($dom, $this->child($dom, $this->child($dom, $initiator, 'Id'), 'OrgId'), 'Othr');
            $this->child($dom, $other, 'Id', $this->text($message->cuc, 35));
            $this->child($dom, $other, 'Issr', self::CBI_ISSUER);
        }

        foreach ($this->bySequence($message->transactions) as $sequence => $transactions) {
            $this->paymentInformation($dom, $root, $message, $sequence, $transactions);
        }

        return (string) $dom->saveXML();
    }

    /**
     * @param  list<Pain008Transaction>  $transactions
     * @return array<string, list<Pain008Transaction>>
     */
    private function bySequence(array $transactions): array
    {
        $groups = [];

        foreach ($transactions as $transaction) {
            $groups[$transaction->sequenceType][] = $transaction;
        }

        ksort($groups);

        return $groups;
    }

    /**
     * @param  list<Pain008Transaction>  $transactions
     */
    private function paymentInformation(DOMDocument $dom, DOMElement $root, Pain008Message $message, string $sequence, array $transactions): void
    {
        $sum = '0.00';

        foreach ($transactions as $transaction) {
            $sum = bcadd($sum, $transaction->amount, 2);
        }

        $information = $this->child($dom, $root, 'PmtInf');
        $this->child($dom, $information, 'PmtInfId', $this->text($message->messageId.'-'.$sequence, 35));
        $this->child($dom, $information, 'PmtMtd', 'DD');
        $this->child($dom, $information, 'BtchBookg', 'true');
        $this->child($dom, $information, 'NbOfTxs', (string) count($transactions));
        $this->child($dom, $information, 'CtrlSum', $sum);
        $type = $this->child($dom, $information, 'PmtTpInf');
        $this->child($dom, $this->child($dom, $type, 'SvcLvl'), 'Cd', 'SEPA');
        $this->child($dom, $this->child($dom, $type, 'LclInstrm'), 'Cd', $message->scheme);
        $this->child($dom, $type, 'SeqTp', $sequence);
        $this->child($dom, $information, 'ReqdColltnDt', $message->collectionDate->format('Y-m-d'));
        $this->child($dom, $this->child($dom, $information, 'Cdtr'), 'Nm', $this->text($message->creditorName, 70));
        $this->child($dom, $this->child($dom, $this->child($dom, $information, 'CdtrAcct'), 'Id'), 'IBAN', $this->iban($message->creditorIban));
        $this->agent($dom, $this->child($dom, $information, 'CdtrAgt'), $message->creditorBic);
        $this->child($dom, $information, 'ChrgBr', 'SLEV');

        $scheme = $this->child($dom, $this->child($dom, $this->child($dom, $information, 'CdtrSchmeId'), 'Id'), 'PrvtId');
        $other = $this->child($dom, $scheme, 'Othr');
        $this->child($dom, $other, 'Id', $this->text($message->creditorIdentifier, 35));
        $this->child($dom, $this->child($dom, $other, 'SchmeNm'), 'Prtry', 'SEPA');

        foreach ($transactions as $transaction) {
            $this->transaction($dom, $information, $message, $transaction);
        }
    }

    private function transaction(DOMDocument $dom, DOMElement $information, Pain008Message $message, Pain008Transaction $transaction): void
    {
        $node = $this->child($dom, $information, 'DrctDbtTxInf');
        $this->child($dom, $this->child($dom, $node, 'PmtId'), 'EndToEndId', $this->text($transaction->endToEndId, 35));
        $amount = $this->child($dom, $node, 'InstdAmt', bcadd($transaction->amount, '0', 2));
        $amount->setAttribute('Ccy', $message->currency);

        $mandate = $this->child($dom, $this->child($dom, $node, 'DrctDbtTx'), 'MndtRltdInf');
        $this->child($dom, $mandate, 'MndtId', $this->text($transaction->mandateId, 35));
        $this->child($dom, $mandate, 'DtOfSgntr', $transaction->signatureDate);

        if ($transaction->amendment !== null) {
            $this->child($dom, $mandate, 'AmdmntInd', 'true');
            $details = $this->child($dom, $mandate, 'AmdmntInfDtls');
            $original = $transaction->amendment['original_mandate_id'] ?? null;
            $account = $transaction->amendment['original_debtor_iban'] ?? null;

            if ($original !== null && $original !== '') {
                $this->child($dom, $details, 'OrgnlMndtId', $this->text($original, 35));
            }

            if ($account !== null && $account !== '') {
                $this->child($dom, $this->child($dom, $this->child($dom, $details, 'OrgnlDbtrAcct'), 'Id'), 'IBAN', $this->iban($account));
            }
        }

        $this->agent($dom, $this->child($dom, $node, 'DbtrAgt'), $transaction->debtorBic);
        $this->child($dom, $this->child($dom, $node, 'Dbtr'), 'Nm', $this->text($transaction->debtorName, 70));
        $this->child($dom, $this->child($dom, $this->child($dom, $node, 'DbtrAcct'), 'Id'), 'IBAN', $this->iban($transaction->debtorIban));

        if ($transaction->remittanceInfo !== null && $transaction->remittanceInfo !== '') {
            $this->child($dom, $this->child($dom, $node, 'RmtInf'), 'Ustrd', $this->text($transaction->remittanceInfo, 140));
        }
    }

    private function agent(DOMDocument $dom, DOMElement $agent, ?string $bic): void
    {
        $institution = $this->child($dom, $agent, 'FinInstnId');

        if ($bic !== null && $bic !== '') {
            $this->child($dom, $institution, 'BIC', strtoupper($bic));

            return;
        }

        $this->child($dom, $this->child($dom, $institution, 'Othr'), 'Id', 'NOTPROVIDED');
    }

    private function iban(string $iban): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $iban));
    }

    private function text(string $value, int $maxLength): string
    {
        $folded = iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', trim($value)) ?: '';
        $clean = (string) preg_replace('/[^A-Za-z0-9\/\-?:().,\'+ ]/', '', $folded);

        return substr(trim((string) preg_replace('/\s+/', ' ', $clean)), 0, $maxLength);
    }

    private function child(DOMDocument $dom, DOMElement $parent, string $name, ?string $value = null): DOMElement
    {
        $element = $dom->createElementNS(self::NAMESPACE_URI, $name);

        if ($value !== null) {
            $element->appendChild($dom->createTextNode($value));
        }

        $parent->appendChild($element);

        return $element;
    }
}
