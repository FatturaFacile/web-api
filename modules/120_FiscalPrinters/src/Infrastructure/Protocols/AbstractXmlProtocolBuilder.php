<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Protocols;

use Modules\FiscalPrinters\Domain\Contracts\FiscalProtocolBuilder;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceReceiptResult;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use SimpleXMLElement;

/**
 * The XML dialects of the Italian Registratori Telematici (Epson, Custom, RCH) differ in how a request is written but answer alike: a `response`
 * element with a `success` flag and an `addInfo` block carrying the numbers. The reading and the simulated answers are shared here.
 */
abstract class AbstractXmlProtocolBuilder implements FiscalProtocolBuilder
{
    public function reportsZClosure(): bool
    {
        return true;
    }

    public function parseReceiptResponse(string $raw): DeviceReceiptResult
    {
        $response = $this->load($raw);

        if (! $response instanceof SimpleXMLElement) {
            return new DeviceReceiptResult(false, null, null, 'invalid_response');
        }

        $info = $response->addInfo;

        return new DeviceReceiptResult(
            accepted: $this->succeeded($response),
            progressiveNumber: isset($info->fiscalReceiptNumber) ? (int) $info->fiscalReceiptNumber : null,
            zClosureNumber: isset($info->zRepNumber) ? (int) $info->zRepNumber : null,
            message: isset($info->message) ? (string) $info->message : (string) ($response['status'] ?? ''),
        );
    }

    public function parseZReport(string $raw): ZReportTotals
    {
        $response = $this->load($raw);

        if (! $response instanceof SimpleXMLElement || ! $this->succeeded($response)) {
            throw FiscalComplianceException::invalid('device', 'z_closure_refused', ['message' => $response instanceof SimpleXMLElement ? (string) ($response->addInfo->message ?? $response['status'] ?? '') : 'invalid_response']);
        }

        $info = $response->addInfo;
        $vat = [];

        foreach ($info->vat as $row) {
            $nature = (string) $row['nature'];
            $vat[] = [
                'rate' => bcadd((string) $row['rate'], '0', 2),
                'nature' => $nature === '' ? null : $nature,
                'department' => (string) $row['department'] === '' ? null : (int) $row['department'],
                'net' => bcadd((string) $row['net'], '0', 2),
                'vat' => bcadd((string) $row['vat'], '0', 2),
                'gross' => bcadd((string) $row['gross'], '0', 2),
            ];
        }

        return new ZReportTotals(
            zReportNumber: (int) $info->zRepNumber,
            receiptsCount: (int) $info->receipts,
            voidsCount: (int) $info->voids,
            returnsCount: (int) $info->returns,
            totalCash: bcadd((string) $info->cash, '0', 2),
            totalElectronic: bcadd((string) $info->electronic, '0', 2),
            totalAmount: bcadd((string) $info->total, '0', 2),
            vatBreakdown: $vat,
        );
    }

    public function parseStatus(string $raw): DeviceStatusReport
    {
        $response = $this->load($raw);

        if (! $response instanceof SimpleXMLElement || ! $this->succeeded($response)) {
            return new DeviceStatusReport(DeviceStatus::Error, null, 0, true, false);
        }

        $info = $response->addInfo;

        return new DeviceStatusReport(
            status: DeviceStatus::tryFrom((string) $info->deviceStatus) ?? DeviceStatus::Error,
            firmwareVersion: (string) $info->firmware === '' ? null : (string) $info->firmware,
            fiscalMemoryUsedPercent: (int) $info->memoryUsed,
            paperOk: (string) $info->paper !== 'out',
            zClosureRequired: (string) $info->zRequired === 'true',
        );
    }

    public function simulateReceiptResponse(int $zClosureNumber, int $progressiveNumber): string
    {
        return $this->answer(sprintf('<fiscalReceiptNumber>%d</fiscalReceiptNumber><zRepNumber>%d</zRepNumber>', $progressiveNumber, $zClosureNumber));
    }

    public function simulateZResponse(ZReportTotals $totals): string
    {
        $vat = '';

        foreach ($totals->vatBreakdown as $row) {
            $vat .= sprintf(
                '<vat rate="%s" nature="%s" department="%s" net="%s" vat="%s" gross="%s"/>',
                $row['rate'],
                $this->escape((string) $row['nature']),
                (string) $row['department'],
                $row['net'],
                $row['vat'],
                $row['gross'],
            );
        }

        return $this->answer(sprintf(
            '<zRepNumber>%d</zRepNumber><receipts>%d</receipts><voids>%d</voids><returns>%d</returns><cash>%s</cash><electronic>%s</electronic><total>%s</total>%s',
            $totals->zReportNumber,
            $totals->receiptsCount,
            $totals->voidsCount,
            $totals->returnsCount,
            $totals->totalCash,
            $totals->totalElectronic,
            $totals->totalAmount,
            $vat,
        ));
    }

    public function simulateStatusResponse(DeviceStatusReport $status): string
    {
        return $this->answer(sprintf(
            '<deviceStatus>%s</deviceStatus><firmware>%s</firmware><memoryUsed>%d</memoryUsed><paper>%s</paper><zRequired>%s</zRequired>',
            $status->status->value,
            $this->escape((string) $status->firmwareVersion),
            $status->fiscalMemoryUsedPercent,
            $status->paperOk ? 'ok' : 'out',
            $status->zClosureRequired ? 'true' : 'false',
        ));
    }

    /**
     * The name of the root element of the answers of this dialect.
     */
    abstract protected function responseRoot(): string;

    protected function answer(string $info): string
    {
        $root = $this->responseRoot();

        return sprintf('<?xml version="1.0" encoding="UTF-8"?><%1$s success="true" status="0"><addInfo>%2$s</addInfo></%1$s>', $root, $info);
    }

    /**
     * Amounts travel as integer cents in the Epson dialect and as decimals elsewhere; this is the cents form.
     */
    protected function cents(string $amount): int
    {
        return (int) bcmul(bcround($amount, 2), '100', 0);
    }

    protected function escape(string $value): string
    {
        return htmlspecialchars($value, ENT_XML1 | ENT_QUOTES, 'UTF-8');
    }

    /**
     * A line sold in a quantity other than one is sent as a single line of its gross amount: an RT prices in gross cents and a unit price rounded
     * from the line would drift from the receipt total.
     */
    protected function lineText(string $description, string $quantity): string
    {
        $text = mb_substr($description, 0, 38);

        $shown = str_contains($quantity, '.') ? rtrim(rtrim($quantity, '0'), '.') : $quantity;

        return bccomp($quantity, '1', 4) === 0 ? $text : mb_substr($text.' x'.$shown, 0, 46);
    }

    private function succeeded(SimpleXMLElement $response): bool
    {
        return strtolower((string) $response['success']) === 'true';
    }

    private function load(string $raw): ?SimpleXMLElement
    {
        $clean = trim((string) preg_replace('/[\x00-\x08\x0B\x0C\x0E-\x1F]/', '', $raw));

        if ($clean === '') {
            return null;
        }

        $previous = libxml_use_internal_errors(true);
        $xml = simplexml_load_string($clean);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if ($xml === false) {
            return null;
        }

        // The Epson answer comes wrapped in a SOAP envelope; the response is the first `response` element below it.
        $inner = $xml->xpath('//*[local-name()="response" or local-name()="Response" or local-name()="CustomResponse" or local-name()="RchResponse"]');

        return $inner === null || $inner === [] ? $xml : $inner[0];
    }
}
