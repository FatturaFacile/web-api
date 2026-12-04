<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Illuminate\Support\Collection;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * Adds up the receipts of an open day into the totals of a Z closure. The takings are net of the voids and the returns: a sale adds, a void or a
 * return subtracts, in the totals and in every VAT row.
 */
final class ZClosureCalculator
{
    /**
     * @param  Collection<int, FiscalReceiptEmission>  $emissions
     */
    public function totals(Collection $emissions, int $zReportNumber): ZReportTotals
    {
        $cash = '0.00';
        $electronic = '0.00';
        $total = '0.00';
        $vat = [];

        foreach ($emissions as $emission) {
            $sign = $emission->document_type === ReceiptDocumentType::SaleReceipt ? '1' : '-1';
            $cash = bcadd($cash, bcmul($sign, (string) $emission->cash_amount, 2), 2);
            $electronic = bcadd($electronic, bcmul($sign, (string) $emission->electronic_amount, 2), 2);
            $total = bcadd($total, bcmul($sign, (string) $emission->total_amount, 2), 2);

            foreach ($emission->vat_breakdown_json ?? [] as $row) {
                $key = $row['rate'].'|'.($row['nature'] ?? '');
                $vat[$key] ??= ['rate' => $row['rate'], 'nature' => $row['nature'] ?? null, 'department' => $row['department'] ?? null, 'net' => '0.00', 'vat' => '0.00', 'gross' => '0.00'];

                foreach (['net', 'vat', 'gross'] as $field) {
                    $vat[$key][$field] = bcadd($vat[$key][$field], bcmul($sign, (string) $row[$field], 2), 2);
                }
            }
        }

        $rows = array_values($vat);
        usort($rows, static fn (array $a, array $b): int => bccomp($b['rate'], $a['rate'], 2) ?: strcmp((string) $a['nature'], (string) $b['nature']));

        return new ZReportTotals(
            zReportNumber: $zReportNumber,
            receiptsCount: $emissions->where('document_type', ReceiptDocumentType::SaleReceipt)->count(),
            voidsCount: $emissions->where('document_type', ReceiptDocumentType::VoidReceipt)->count(),
            returnsCount: $emissions->where('document_type', ReceiptDocumentType::ReturnReceipt)->count(),
            totalCash: $cash,
            totalElectronic: $electronic,
            totalAmount: $total,
            vatBreakdown: $rows,
        );
    }
}
