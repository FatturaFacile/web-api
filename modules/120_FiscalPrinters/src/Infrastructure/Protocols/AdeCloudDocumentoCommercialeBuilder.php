<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Protocols;

use Modules\FiscalPrinters\Domain\Contracts\FiscalProtocolBuilder;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceReceiptResult;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The "Documento Commerciale Online" of the Agenzia delle Entrate (service Fatture e Corrispettivi): the receipt is a JSON document sent to the cloud,
 * which numbers it, and the day is closed with a closure request that returns the totals. There is no hardware: the "device" is the AdE channel.
 */
final class AdeCloudDocumentoCommercialeBuilder implements FiscalProtocolBuilder
{
    public function protocol(): DriverProtocol
    {
        return DriverProtocol::AdeCloudDocumentoCommerciale;
    }

    public function buildReceipt(PreparedReceipt $receipt, FiscalPrinterDevice $device): string
    {
        $original = $receipt->original;

        return $this->encode([
            'tipo_documento' => match ($receipt->documentType) {
                ReceiptDocumentType::SaleReceipt => 'VENDITA',
                ReceiptDocumentType::VoidReceipt => 'ANNULLAMENTO',
                ReceiptDocumentType::ReturnReceipt => 'RESO',
            },
            'documento_riferimento' => $original !== null && $receipt->documentType->isReversal() ? [
                'matricola_rt' => $original->matricolaRt,
                'data' => $original->emissionDate,
                'numero_chiusura' => $original->zClosureNumber,
                'numero_documento' => $original->receiptNumber,
            ] : null,
            'righe' => array_map(static fn ($line): array => [
                'descrizione' => $line->description,
                'quantita' => $line->quantity,
                'prezzo_unitario' => $line->unitPrice,
                'aliquota_iva' => bcadd($line->taxRate, '0', 2),
                'natura' => $line->vatNature,
                'importo_lordo' => $line->gross(),
            ], $receipt->lines),
            'riepilogo_iva' => array_map(static fn (array $row): array => [
                'aliquota_iva' => $row['rate'],
                'natura' => $row['nature'],
                'imponibile' => $row['net'],
                'imposta' => $row['vat'],
            ], $receipt->vatBreakdown),
            'pagamenti' => ['contanti' => $receipt->cashAmount, 'elettronico' => $receipt->electronicAmount],
            'totale' => $receipt->totalAmount,
            'lotteria' => $receipt->lotteryCode,
            'codice_fiscale_cliente' => $receipt->customerTaxId,
        ]);
    }

    public function buildZClosure(FiscalPrinterDevice $device, string $date): string
    {
        return $this->encode(['operazione' => 'chiusura_giornaliera', 'data' => $date]);
    }

    public function buildStatusRequest(FiscalPrinterDevice $device): string
    {
        return $this->encode(['operazione' => 'stato_servizio']);
    }

    public function parseReceiptResponse(string $raw): DeviceReceiptResult
    {
        $data = $this->decode($raw);

        return new DeviceReceiptResult(
            accepted: ($data['esito'] ?? null) === 'OK',
            progressiveNumber: isset($data['progressivo']) ? (int) $data['progressivo'] : null,
            zClosureNumber: isset($data['numero_chiusura']) ? (int) $data['numero_chiusura'] : null,
            message: isset($data['messaggio']) ? (string) $data['messaggio'] : null,
        );
    }

    public function reportsZClosure(): bool
    {
        return true;
    }

    public function parseZReport(string $raw): ZReportTotals
    {
        $data = $this->decode($raw);

        if (($data['esito'] ?? null) !== 'OK') {
            throw FiscalComplianceException::invalid('device', 'z_closure_refused', ['message' => (string) ($data['messaggio'] ?? 'invalid_response')]);
        }

        $totals = (array) ($data['totali'] ?? []);

        return new ZReportTotals(
            zReportNumber: (int) ($data['numero_chiusura'] ?? 0),
            receiptsCount: (int) ($totals['documenti'] ?? 0),
            voidsCount: (int) ($totals['annullamenti'] ?? 0),
            returnsCount: (int) ($totals['resi'] ?? 0),
            totalCash: bcadd((string) ($totals['contanti'] ?? '0'), '0', 2),
            totalElectronic: bcadd((string) ($totals['elettronico'] ?? '0'), '0', 2),
            totalAmount: bcadd((string) ($totals['totale'] ?? '0'), '0', 2),
            vatBreakdown: array_values(array_map(static fn (array $row): array => [
                'rate' => bcadd((string) ($row['aliquota_iva'] ?? '0'), '0', 2),
                'nature' => ($row['natura'] ?? null) === null || $row['natura'] === '' ? null : (string) $row['natura'],
                'department' => null,
                'net' => bcadd((string) ($row['imponibile'] ?? '0'), '0', 2),
                'vat' => bcadd((string) ($row['imposta'] ?? '0'), '0', 2),
                'gross' => bcadd(bcadd((string) ($row['imponibile'] ?? '0'), '0', 2), (string) ($row['imposta'] ?? '0'), 2),
            ], (array) ($totals['riepilogo_iva'] ?? []))),
            transmissionId: isset($data['id_trasmissione']) ? (string) $data['id_trasmissione'] : null,
        );
    }

    public function parseStatus(string $raw): DeviceStatusReport
    {
        $data = $this->decode($raw);

        if (($data['esito'] ?? null) !== 'OK') {
            return new DeviceStatusReport(DeviceStatus::Error, null, 0, true, false);
        }

        return new DeviceStatusReport(
            status: DeviceStatus::tryFrom((string) ($data['stato'] ?? '')) ?? DeviceStatus::Error,
            firmwareVersion: isset($data['versione']) ? (string) $data['versione'] : null,
            fiscalMemoryUsedPercent: 0,
            paperOk: true,
            zClosureRequired: (bool) ($data['chiusura_richiesta'] ?? false),
        );
    }

    public function simulateReceiptResponse(int $zClosureNumber, int $progressiveNumber): string
    {
        return $this->encode(['esito' => 'OK', 'progressivo' => $progressiveNumber, 'numero_chiusura' => $zClosureNumber, 'id_documento' => 'SIM-'.$zClosureNumber.'-'.$progressiveNumber]);
    }

    public function simulateZResponse(ZReportTotals $totals): string
    {
        return $this->encode([
            'esito' => 'OK',
            'numero_chiusura' => $totals->zReportNumber,
            'id_trasmissione' => 'SIM-Z-'.$totals->zReportNumber,
            'totali' => [
                'documenti' => $totals->receiptsCount,
                'annullamenti' => $totals->voidsCount,
                'resi' => $totals->returnsCount,
                'contanti' => $totals->totalCash,
                'elettronico' => $totals->totalElectronic,
                'totale' => $totals->totalAmount,
                'riepilogo_iva' => array_map(static fn (array $row): array => [
                    'aliquota_iva' => $row['rate'],
                    'natura' => $row['nature'],
                    'imponibile' => $row['net'],
                    'imposta' => $row['vat'],
                ], $totals->vatBreakdown),
            ],
        ]);
    }

    public function simulateStatusResponse(DeviceStatusReport $status): string
    {
        return $this->encode(['esito' => 'OK', 'stato' => $status->status->value, 'versione' => $status->firmwareVersion, 'chiusura_richiesta' => $status->zClosureRequired]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function encode(array $data): string
    {
        return json_encode($data, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR);
    }

    /**
     * @return array<string, mixed>
     */
    private function decode(string $raw): array
    {
        $data = json_decode($raw, true);

        return is_array($data) ? $data : [];
    }
}
