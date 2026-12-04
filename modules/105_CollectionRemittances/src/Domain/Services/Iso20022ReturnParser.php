<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Services;

use DOMDocument;
use DOMNode;
use DOMXPath;
use Modules\CollectionRemittances\Domain\Data\ParsedReturn;
use Modules\CollectionRemittances\Domain\Enums\ReturnType;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * Parser of the ISO 20022 bank answers to a direct debit: the customer payment status report `pain.002.001.03` / `.10` (rejects, `RJCT`) and the
 * bank to customer debit / credit notification `camt.054.001.04` / `.08` (returns, refunds, reversals and the bank charges). It reads the original
 * `EndToEndId` and `MndtId`, the amount, the reason code (`AM04`, `MS02`, `MD01`, ...) and the charges, ignoring the namespace version.
 */
final class Iso20022ReturnParser
{
    /**
     * @return list<ParsedReturn>
     */
    public function parse(string $xml): array
    {
        $document = new DOMDocument;
        $previous = libxml_use_internal_errors(true);
        $loaded = $document->loadXML($xml, LIBXML_NONET | LIBXML_NOBLANKS);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if (! $loaded || $document->documentElement === null) {
            throw CollectionException::because('invalid_return_file');
        }

        $xpath = new DOMXPath($document);

        if ($xpath->query('//*[local-name()="CstmrPmtStsRpt"]')->length > 0) {
            return $this->pain002($xpath);
        }

        if ($xpath->query('//*[local-name()="BkToCstmrDbtCdtNtfctn"]')->length > 0) {
            return $this->camt054($xpath);
        }

        throw CollectionException::because('unsupported_return_file');
    }

    /**
     * @return list<ParsedReturn>
     */
    private function pain002(DOMXPath $xpath): array
    {
        $returns = [];

        foreach ($xpath->query('//*[local-name()="TxInfAndSts"]') ?: [] as $transaction) {
            $status = $this->value($xpath, './*[local-name()="TxSts"]', $transaction);

            if ($status !== 'RJCT') {
                continue;
            }

            $reason = $this->value($xpath, './*[local-name()="StsRsnInf"]/*[local-name()="Rsn"]/*[local-name()="Cd"]', $transaction) ?? 'NARR';
            $returns[] = new ParsedReturn(
                endToEndId: (string) $this->value($xpath, './*[local-name()="OrgnlEndToEndId"]', $transaction),
                reasonCode: ReasonCodeCatalog::toIso($reason, 'ISO'),
                reasonSource: 'ISO',
                returnType: ReturnType::SDD_R_TRANSACTION,
                rTransaction: RTransaction::REJECT,
                mandateId: $this->value($xpath, './/*[local-name()="MndtId"]', $transaction),
                amount: $this->value($xpath, './/*[local-name()="OrgnlTxRef"]/*[local-name()="Amt"]/*[local-name()="InstdAmt"]', $transaction),
                returnDate: $this->value($xpath, './/*[local-name()="OrgnlTxRef"]/*[local-name()="ReqdColltnDt"]', $transaction),
            );
        }

        return array_values(array_filter($returns, static fn (ParsedReturn $return): bool => $return->endToEndId !== ''));
    }

    /**
     * @return list<ParsedReturn>
     */
    private function camt054(DOMXPath $xpath): array
    {
        $returns = [];

        foreach ($xpath->query('//*[local-name()="Ntry"]') ?: [] as $entry) {
            $subFamily = $this->value($xpath, './*[local-name()="BkTxCd"]/*[local-name()="Domn"]/*[local-name()="Fmly"]/*[local-name()="SubFmlyCd"]', $entry);
            $reversal = strtolower((string) $this->value($xpath, './*[local-name()="RvslInd"]', $entry)) === 'true';
            $details = $xpath->query('.//*[local-name()="TxDtls"]', $entry);
            $entryBooked = $this->value($xpath, './*[local-name()="BookgDt"]/*[local-name()="Dt"]', $entry);

            foreach ($details ?: [] as $detail) {
                $reason = $this->value($xpath, './/*[local-name()="RtrInf"]/*[local-name()="Rsn"]/*[local-name()="Cd"]', $detail);

                // Only the returns: a successful collection has no return information, no reversal flag and no unpaid sub-family.
                if ($reason === null && ! $reversal && ! in_array($subFamily, ['UPDD', 'PRDD', 'RRTN', 'RDDR'], true)) {
                    continue;
                }

                $reason = ReasonCodeCatalog::toIso($reason ?? 'NARR', 'ISO');
                $fallback = $reversal || $subFamily === 'PRDD' ? RTransaction::REVERSAL : RTransaction::RETURN;
                $charge = $this->value($xpath, './/*[local-name()="Chrgs"]/*[local-name()="TtlChrgsAndTaxAmt"]', $detail)
                    ?? $this->value($xpath, './/*[local-name()="Chrgs"]/*[local-name()="Rcrd"]/*[local-name()="Amt"]', $detail)
                    ?? $this->value($xpath, './/*[local-name()="Chrgs"]/*[local-name()="Amt"]', $detail)
                    ?? '0.00';

                $returns[] = new ParsedReturn(
                    endToEndId: (string) $this->value($xpath, './/*[local-name()="Refs"]/*[local-name()="EndToEndId"]', $detail),
                    reasonCode: $reason,
                    reasonSource: 'ISO',
                    returnType: ReturnType::SDD_R_TRANSACTION,
                    rTransaction: ReasonCodeCatalog::rTransactionFor($reason, $fallback),
                    mandateId: $this->value($xpath, './/*[local-name()="Refs"]/*[local-name()="MndtId"]', $detail),
                    amount: $this->value($xpath, './/*[local-name()="AmtDtls"]/*[local-name()="TxAmt"]/*[local-name()="Amt"]', $detail)
                        ?? $this->value($xpath, './/*[local-name()="Amt"]', $detail)
                        ?? $this->value($xpath, './*[local-name()="Amt"]', $entry),
                    returnDate: $this->value($xpath, './/*[local-name()="RltdDts"]/*[local-name()="IntrBkSttlmDt"]', $detail) ?? $entryBooked,
                    bankCharges: number_format((float) $charge, 2, '.', ''),
                );
            }
        }

        return array_values(array_filter($returns, static fn (ParsedReturn $return): bool => $return->endToEndId !== ''));
    }

    private function value(DOMXPath $xpath, string $expression, DOMNode $context): ?string
    {
        $nodes = $xpath->query($expression, $context);

        if ($nodes === false || $nodes->length === 0) {
            return null;
        }

        $text = trim((string) $nodes->item(0)?->textContent);

        return $text === '' ? null : $text;
    }
}
