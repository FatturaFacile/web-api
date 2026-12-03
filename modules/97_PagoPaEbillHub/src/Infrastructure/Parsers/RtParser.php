<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Parsers;

use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Throwable;

/**
 * Reads a telematic receipt (RT) of the national node: the IUV, the payment context code (CCP), the PSP, the channel, the amount and the fee.
 */
final class RtParser
{
    /**
     * @return array{iuv: string, notice_number: string|null, ccp: string, psp_id: string|null, psp_name: string|null, payment_channel: string|null, paid_amount_cents: int, fee_cents: int, payment_timestamp: Carbon}
     *
     * @throws HubException payload_invalid
     */
    public function parse(string $payload, string $format): array
    {
        $reader = PayloadReader::from($payload, $format);

        $iuv = $reader->text(['iuv', 'identificativoUnivocoVersamento']);
        $ccp = $reader->text(['ccp', 'codiceContestoPagamento']);
        $paid = $reader->text(['paid_amount_cents']);
        $euros = $reader->text(['importoTotalePagato', 'paid_amount']);

        if ($iuv === null || $ccp === null || ($paid === null && $euros === null)) {
            throw HubException::because('payload_invalid');
        }

        $timestamp = $reader->text(['payment_timestamp', 'dataEsitoSingoloPagamento', 'dataOraMessaggioRicevuta', 'dataOraMessaggio']);

        try {
            $moment = $timestamp === null ? Carbon::now() : Carbon::parse($timestamp);
        } catch (Throwable) {
            throw HubException::because('payload_invalid');
        }

        return [
            'iuv' => $iuv,
            'notice_number' => $reader->text(['notice_number', 'numeroAvviso']),
            'ccp' => $ccp,
            'psp_id' => $reader->text(['psp_id', 'identificativoPSP', 'codiceIdentificativoUnivoco']),
            'psp_name' => $reader->text(['psp_name', 'denominazioneAttestante', 'ragioneSociale']),
            'payment_channel' => $reader->text(['payment_channel', 'canalePagamento', 'tipoVersamento']),
            'paid_amount_cents' => $paid !== null ? PayloadReader::cents($paid, true) : PayloadReader::cents($euros),
            'fee_cents' => $reader->text(['fee_cents']) !== null ? PayloadReader::cents($reader->text(['fee_cents']), true) : PayloadReader::cents($reader->text(['commissioniApplicatePSP', 'fee'])),
            'payment_timestamp' => $moment,
        ];
    }
}
