<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptLine;

/**
 * Groups the lines of a receipt by VAT rate (and exemption nature) and adds up net, VAT and gross. The rows are ordered by rate, highest first, then
 * by nature, so the same receipt always produces the same breakdown.
 */
final class VatBreakdownCalculator
{
    /**
     * @param  list<ReceiptLine>  $lines
     * @param  callable(ReceiptLine): ?string  $natureOf  the exemption nature the line is booked under, null for a taxed line
     * @param  callable(string, ?string): ?int  $departmentOf  the RT department of a rate and nature, null where departments do not apply
     * @return list<array{rate: string, nature: string|null, department: int|null, net: string, vat: string, gross: string}>
     */
    public function calculate(array $lines, callable $natureOf, callable $departmentOf): array
    {
        $buckets = [];

        foreach ($lines as $line) {
            $rate = bcadd($line->taxRate, '0', 2);
            $nature = $natureOf($line);
            $key = $rate.'|'.($nature ?? '');

            $buckets[$key] ??= ['rate' => $rate, 'nature' => $nature, 'department' => $departmentOf($rate, $nature), 'net' => '0.00', 'vat' => '0.00', 'gross' => '0.00'];
            $buckets[$key]['net'] = bcadd($buckets[$key]['net'], $line->net(), 2);
            $buckets[$key]['vat'] = bcadd($buckets[$key]['vat'], $line->tax(), 2);
            $buckets[$key]['gross'] = bcadd($buckets[$key]['gross'], $line->gross(), 2);
        }

        $rows = array_values($buckets);
        usort($rows, static fn (array $a, array $b): int => bccomp($b['rate'], $a['rate'], 2) ?: strcmp((string) $a['nature'], (string) $b['nature']));

        return $rows;
    }

    /**
     * @param  list<ReceiptLine>  $lines
     */
    public function total(array $lines): string
    {
        return array_reduce($lines, static fn (string $sum, ReceiptLine $line): string => bcadd($sum, $line->gross(), 2), '0.00');
    }
}
