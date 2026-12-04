<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Services;

use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Exceptions\PosException;

/**
 * Settles the payment lines of an order: non-cash tenders may never exceed what is due, cash is the only tender that may be handed over in excess
 * (the change is taken off the cash lines) and, in Switzerland, the cash part is rounded to 0.05 CHF.
 */
final class TenderSettlement
{
    /**
     * @param  list<array{tender_type: TenderType, amount: string, cash_tendered?: ?string, terminal_transaction_ref?: ?string, gift_card_code?: ?string, loyalty_points_redeemed?: ?string, unverified?: bool}>  $payments
     * @return array{
     *     cash_rounding_adjustment: string,
     *     payable_total: string,
     *     change_given: string,
     *     lines: list<array{tender_type: TenderType, amount: string, cash_tendered: ?string, change_given: ?string, terminal_transaction_ref: ?string, gift_card_code: ?string, loyalty_points_redeemed: ?string, unverified: bool}>
     * }
     */
    public function settle(string $totalGross, bool $roundCash, array $payments): array
    {
        $nonCash = '0.00';
        $tendered = '0.00';
        $lines = [];

        foreach ($payments as $payment) {
            if ($payment['tender_type']->isCash()) {
                $handed = PosMoney::norm($payment['cash_tendered'] ?? $payment['amount']);

                if (! PosMoney::isPositive($handed)) {
                    continue;
                }

                $tendered = PosMoney::add($tendered, $handed);
                $lines[] = $this->line($payment, $handed, $handed, '0.00');

                continue;
            }

            $amount = PosMoney::norm($payment['amount']);

            if (! PosMoney::isPositive($amount)) {
                continue;
            }

            $nonCash = PosMoney::add($nonCash, $amount);
            $lines[] = $this->line($payment, $amount, null, null);
        }

        if (PosMoney::cmp($nonCash, $totalGross) > 0) {
            throw PosException::because('payment_excess', ['total' => $totalGross, 'paid' => $nonCash]);
        }

        $due = PosMoney::sub($totalGross, $nonCash);
        $cashDue = $roundCash && PosMoney::isPositive($due) ? PosMoney::roundToFiveCentimes($due) : $due;

        if (PosMoney::isZero($cashDue) && PosMoney::isPositive($tendered)) {
            throw PosException::because('payment_excess', ['total' => $totalGross, 'paid' => PosMoney::add($nonCash, $tendered)]);
        }

        if (PosMoney::cmp($tendered, $cashDue) < 0) {
            throw PosException::because('payment_short', ['due' => $cashDue, 'paid' => $tendered]);
        }

        $change = PosMoney::sub($tendered, $cashDue);
        $remainingChange = $change;

        // The change comes off the last cash lines first.
        foreach (array_reverse(array_keys($lines)) as $index) {
            if ($lines[$index]['tender_type'] !== TenderType::CASH || PosMoney::isZero($remainingChange)) {
                continue;
            }

            $taken = PosMoney::min($remainingChange, $lines[$index]['amount']);
            $lines[$index]['amount'] = PosMoney::sub($lines[$index]['amount'], $taken);
            $lines[$index]['change_given'] = $taken;
            $remainingChange = PosMoney::sub($remainingChange, $taken);
        }

        $adjustment = PosMoney::sub($cashDue, $due);

        return [
            'cash_rounding_adjustment' => $adjustment,
            'payable_total' => PosMoney::add($totalGross, $adjustment),
            'change_given' => $change,
            'lines' => array_values(array_filter($lines, static fn (array $line): bool => PosMoney::isPositive($line['amount']))),
        ];
    }

    /**
     * @param  array{tender_type: TenderType, amount: string, cash_tendered?: ?string, terminal_transaction_ref?: ?string, gift_card_code?: ?string, loyalty_points_redeemed?: ?string, unverified?: bool}  $payment
     * @return array{tender_type: TenderType, amount: string, cash_tendered: ?string, change_given: ?string, terminal_transaction_ref: ?string, gift_card_code: ?string, loyalty_points_redeemed: ?string, unverified: bool}
     */
    private function line(array $payment, string $amount, ?string $tendered, ?string $change): array
    {
        return [
            'tender_type' => $payment['tender_type'],
            'amount' => $amount,
            'cash_tendered' => $tendered,
            'change_given' => $change,
            'terminal_transaction_ref' => $payment['terminal_transaction_ref'] ?? null,
            'gift_card_code' => $payment['gift_card_code'] ?? null,
            'loyalty_points_redeemed' => $payment['loyalty_points_redeemed'] ?? null,
            'unverified' => (bool) ($payment['unverified'] ?? false),
        ];
    }
}
