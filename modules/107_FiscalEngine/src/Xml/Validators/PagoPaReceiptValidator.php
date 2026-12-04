<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Validators;

use DOMDocument;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\PayloadReader;

/**
 * pagoPA telematic receipt (RT). The receipt is read by the PagoPA hub with PayloadReader, which finds the elements by local name
 * whatever the namespace. This validator does the same lookup (same names and aliases as RtParser) to build a canonical document
 * and validates that against the versioned profile resources/xsd/pagopa-rt-profile-v1.xsd: required identifiers, typed amounts,
 * IUV and timestamp shapes. A receipt that passes is one RtParser can consume.
 */
final class PagoPaReceiptValidator extends AbstractXsdValidator
{
    public const string PROFILE = 'pagopa-rt-profile-v1.xsd';

    public function schema(): string
    {
        return 'pagopa-rt';
    }

    public function version(): string
    {
        return 'pagoPA RT profile v1';
    }

    public function errors(string $xml): array
    {
        try {
            $reader = PayloadReader::from($xml, 'xml');
        } catch (HubException) {
            return [__('fiscal_engine.errors.xml_malformed')];
        }

        $document = new DOMDocument('1.0', 'UTF-8');
        $root = $document->createElement('receipt');
        $document->appendChild($root);

        $this->append($document, $root, 'iuv', $reader->text(['iuv', 'identificativoUnivocoVersamento']));
        $this->append($document, $root, 'ccp', $reader->text(['ccp', 'codiceContestoPagamento']));
        $this->append($document, $root, 'noticeNumber', $reader->text(['notice_number', 'numeroAvviso']));
        $this->append($document, $root, 'pspId', $reader->text(['psp_id', 'identificativoPSP', 'codiceIdentificativoUnivoco']));
        $this->append($document, $root, 'pspName', $reader->text(['psp_name', 'denominazioneAttestante', 'ragioneSociale']));
        $this->append($document, $root, 'paymentChannel', $reader->text(['payment_channel', 'canalePagamento', 'tipoVersamento']));

        $cents = $reader->text(['paid_amount_cents']);
        $this->append($document, $root, $cents !== null ? 'paidAmountCents' : 'paidAmountEuro', $cents ?? $reader->text(['importoTotalePagato', 'paid_amount']));

        $feeCents = $reader->text(['fee_cents']);
        $fee = $feeCents ?? $reader->text(['commissioniApplicatePSP', 'fee']);
        $this->append($document, $root, $feeCents !== null ? 'feeCents' : 'feeEuro', $fee);

        $this->append($document, $root, 'paymentTimestamp', $reader->text(['payment_timestamp', 'dataEsitoSingoloPagamento', 'dataOraMessaggioRicevuta', 'dataOraMessaggio']));

        return $this->validateCanonical($document, self::PROFILE);
    }
}
