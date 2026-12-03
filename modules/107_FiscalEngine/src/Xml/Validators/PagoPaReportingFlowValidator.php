<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Validators;

use DOMDocument;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\PayloadReader;

/**
 * pagoPA reporting flow (FdR, flusso di rendicontazione). Same approach as the receipt validator: the elements FdrParser consumes
 * (flow and settlement identifiers, the single payments with IUV, amount, outcome and date, the totals) are collected by local name
 * into a canonical document and validated against resources/xsd/pagopa-fdr-profile-v1.xsd.
 */
final class PagoPaReportingFlowValidator extends AbstractXsdValidator
{
    public const string PROFILE = 'pagopa-fdr-profile-v1.xsd';

    public function schema(): string
    {
        return 'pagopa-fdr';
    }

    public function version(): string
    {
        return 'pagoPA FdR profile v1';
    }

    public function errors(string $xml): array
    {
        try {
            $reader = PayloadReader::from($xml, 'xml');
        } catch (HubException) {
            return [__('fiscal_engine.errors.xml_malformed')];
        }

        $document = new DOMDocument('1.0', 'UTF-8');
        $root = $document->createElement('flow');
        $document->appendChild($root);

        $iur = $reader->text(['iur', 'identificativoUnivocoRegolamento']);
        $this->append($document, $root, 'flowId', $reader->text(['flow_id', 'identificativoFlusso']));
        $this->append($document, $root, 'iur', $iur);
        $this->append($document, $root, 'flowDate', $reader->text(['flow_date', 'dataOraFlusso']));
        $this->append($document, $root, 'pspId', $reader->text(['psp_id', 'codiceIdentificativoUnivoco']));
        $this->append($document, $root, 'pspName', $reader->text(['psp_name', 'denominazioneMittente']));
        $this->append($document, $root, 'regulationDate', $reader->text(['regulation_date', 'dataRegolamento']));
        $this->append($document, $root, 'totalPaymentsCount', $reader->text(['total_payments_count', 'numeroTotalePagamenti']));

        $totalCents = $reader->text(['total_amount_cents']);
        $this->append($document, $root, $totalCents !== null ? 'totalAmountCents' : 'totalAmountEuro', $totalCents ?? $reader->text(['importoTotalePagamenti', 'total_amount']));

        $payments = $document->createElement('payments');

        foreach ($reader->entries('datiSingoliPagamenti', 'items') as $entry) {
            $payment = $document->createElement('payment');
            $this->append($document, $payment, 'iuv', $reader->entryText($entry, ['iuv', 'identificativoUnivocoVersamento']));
            $this->append($document, $payment, 'iur', $reader->entryText($entry, ['iur', 'identificativoUnivocoRiscossione']));

            $cents = $reader->entryText($entry, ['paid_amount_cents']);
            $this->append($document, $payment, $cents !== null ? 'amountCents' : 'amountEuro', $cents ?? $reader->entryText($entry, ['singoloImportoPagato', 'paid_amount']));

            $this->append($document, $payment, 'outcomeCode', $reader->entryText($entry, ['outcome_code', 'codiceEsitoSingoloPagamento']));
            $this->append($document, $payment, 'settlementDate', $reader->entryText($entry, ['settlement_date', 'dataEsitoSingoloPagamento']));
            $payments->appendChild($payment);
        }

        $root->appendChild($payments);

        return $this->validateCanonical($document, self::PROFILE);
    }
}
