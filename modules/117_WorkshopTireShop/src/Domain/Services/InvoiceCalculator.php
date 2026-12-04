<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Services;

/**
 * Money arithmetic of the work order invoice: decimal strings, two digits, half up, VAT per line (the way the invoicing engine posts it).
 */
final class InvoiceCalculator
{
    public static function round(string $value): string
    {
        $negative = bccomp($value, '0', 8) < 0;
        $abs = ltrim($value, '-');
        $rounded = bcadd(bcadd($abs, '0.005', 3), '0', 2);

        return $negative && bccomp($rounded, '0', 2) !== 0 ? '-'.$rounded : $rounded;
    }

    /**
     * Net amount of a line: quantity times unit price.
     */
    public static function net(string $quantity, string $unitPrice): string
    {
        return self::round(bcmul($quantity, $unitPrice, 6));
    }

    /**
     * VAT of a net amount at a percent rate.
     */
    public static function vat(string $net, string $ratePercent): string
    {
        return self::round(bcdiv(bcmul($net, $ratePercent, 6), '100', 6));
    }

    /**
     * @param  list<array{quantity: string, unit_price: string, vat_rate: string}>  $lines
     * @return array{net: string, vat: string, gross: string, lines: list<array{net: string, vat: string, gross: string}>}
     */
    public static function totals(array $lines): array
    {
        $net = '0.00';
        $vat = '0.00';
        $detail = [];

        foreach ($lines as $line) {
            $lineNet = self::net($line['quantity'], $line['unit_price']);
            $lineVat = self::vat($lineNet, $line['vat_rate']);
            $net = bcadd($net, $lineNet, 2);
            $vat = bcadd($vat, $lineVat, 2);
            $detail[] = ['net' => $lineNet, 'vat' => $lineVat, 'gross' => bcadd($lineNet, $lineVat, 2)];
        }

        return ['net' => $net, 'vat' => $vat, 'gross' => bcadd($net, $vat, 2), 'lines' => $detail];
    }
}
