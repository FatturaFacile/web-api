<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Services;

/**
 * Totals of a POS order: per line net = quantity × unit price × (1 − discount %), rounded to 2 decimals; VAT per line rounded to 2 decimals
 * (the same arithmetic as the till of the web client, so the receipt and the ledger always agree).
 */
final class OrderTotalsCalculator
{
    /**
     * @param  list<array{quantity: string, unit_price_net: string, discount_percent: string, vat_rate: string}>  $lines
     * @return array{
     *     lines: list<array{net_amount: string, vat_amount: string, line_total_gross: string}>,
     *     subtotal_net: string,
     *     total_vat: string,
     *     total_gross: string,
     *     vat_breakdown: list<array{rate: string, net: string, vat: string, gross: string}>
     * }
     */
    public function calculate(array $lines): array
    {
        $computed = [];
        $subtotal = '0.00';
        $vatTotal = '0.00';
        $byRate = [];

        foreach ($lines as $line) {
            $factor = bcsub('1', bcdiv(PosMoney::norm($line['discount_percent'], 4), '100', 8), 8);
            $net = bcround(bcmul(bcmul(PosMoney::norm($line['quantity'], 4), PosMoney::norm($line['unit_price_net'], 4), 8), $factor, 8), 2);
            $vat = bcround(bcdiv(bcmul($net, PosMoney::norm($line['vat_rate'], 4), 8), '100', 8), 2);
            $gross = PosMoney::add($net, $vat);

            $computed[] = ['net_amount' => $net, 'vat_amount' => $vat, 'line_total_gross' => $gross];
            $subtotal = PosMoney::add($subtotal, $net);
            $vatTotal = PosMoney::add($vatTotal, $vat);

            $rate = PosMoney::norm($line['vat_rate']);
            $byRate[$rate] ??= ['rate' => $rate, 'net' => '0.00', 'vat' => '0.00', 'gross' => '0.00'];
            $byRate[$rate]['net'] = PosMoney::add($byRate[$rate]['net'], $net);
            $byRate[$rate]['vat'] = PosMoney::add($byRate[$rate]['vat'], $vat);
            $byRate[$rate]['gross'] = PosMoney::add($byRate[$rate]['gross'], $gross);
        }

        uksort($byRate, static fn (string $a, string $b): int => bccomp($a, $b, 2));

        return [
            'lines' => $computed,
            'subtotal_net' => $subtotal,
            'total_vat' => $vatTotal,
            'total_gross' => PosMoney::add($subtotal, $vatTotal),
            'vat_breakdown' => array_values($byRate),
        ];
    }
}
