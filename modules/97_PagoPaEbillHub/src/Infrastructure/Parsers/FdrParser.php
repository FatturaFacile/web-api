<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Parsers;

use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Throwable;

/**
 * Reads a daily PSP reporting flow (FDR): the flow header (identifier, date, PSP, cumulative wire reference IUR, regulation date, totals) and one entry
 * per payment (IUV, the IUR of the payment, amount, outcome code, settlement date).
 */
final class FdrParser
{
    /**
     * @return array{flow_id: string, flow_date: Carbon, psp_id: string|null, psp_name: string|null, iur: string, regulation_date: Carbon|null, total_payments_count: int, total_amount_cents: int, items: list<array{iuv: string, iur: string, paid_amount_cents: int, outcome_code: string, settlement_date: Carbon|null}>}
     *
     * @throws HubException payload_invalid
     */
    public function parse(string $payload, string $format): array
    {
        $reader = PayloadReader::from($payload, $format);

        $flowId = $reader->text(['flow_id', 'identificativoFlusso']);
        $iur = $reader->text(['iur', 'identificativoUnivocoRegolamento']);

        if ($flowId === null || $iur === null) {
            throw HubException::because('payload_invalid');
        }

        $items = [];

        foreach ($reader->entries('datiSingoliPagamenti', 'items') as $entry) {
            $iuv = $reader->entryText($entry, ['iuv', 'identificativoUnivocoVersamento']);

            if ($iuv === null) {
                throw HubException::because('payload_invalid');
            }

            $cents = $reader->entryText($entry, ['paid_amount_cents']);
            $outcome = $reader->entryText($entry, ['outcome_code', 'codiceEsitoSingoloPagamento']) ?? '0';

            $items[] = [
                'iuv' => $iuv,
                'iur' => $reader->entryText($entry, ['iur', 'identificativoUnivocoRiscossione']) ?? $iur,
                'paid_amount_cents' => $cents !== null ? PayloadReader::cents($cents, true) : PayloadReader::cents($reader->entryText($entry, ['singoloImportoPagato', 'paid_amount'])),
                'outcome_code' => $outcome === '9' ? '9' : '0',
                'settlement_date' => $this->date($reader->entryText($entry, ['settlement_date', 'dataEsitoSingoloPagamento'])),
            ];
        }

        $count = $reader->text(['total_payments_count', 'numeroTotalePagamenti']);
        $total = $reader->text(['total_amount_cents']);
        $totalEuros = $reader->text(['importoTotalePagamenti', 'total_amount']);
        $computedCents = array_sum(array_map(static fn (array $item): int => $item['outcome_code'] === '0' ? $item['paid_amount_cents'] : 0, $items));

        return [
            'flow_id' => $flowId,
            'flow_date' => $this->date($reader->text(['flow_date', 'dataOraFlusso'])) ?? Carbon::today(),
            'psp_id' => $reader->text(['psp_id', 'codiceIdentificativoUnivoco']),
            'psp_name' => $reader->text(['psp_name', 'denominazioneMittente']),
            'iur' => $iur,
            'regulation_date' => $this->date($reader->text(['regulation_date', 'dataRegolamento'])),
            'total_payments_count' => $count !== null ? (int) $count : count($items),
            'total_amount_cents' => $total !== null ? PayloadReader::cents($total, true) : ($totalEuros !== null ? PayloadReader::cents($totalEuros) : $computedCents),
            'items' => $items,
        ];
    }

    private function date(?string $value): ?Carbon
    {
        if ($value === null) {
            return null;
        }

        try {
            return Carbon::parse($value)->startOfDay();
        } catch (Throwable) {
            throw HubException::because('payload_invalid');
        }
    }
}
