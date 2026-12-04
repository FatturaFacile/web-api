<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Services;

use Modules\PagoPaEbillHub\Domain\Enums\SplitKind;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;

/**
 * Spreads the amount of a payment over the beneficiary accounts (the transfers of a pagoPA payment, at most five per SANP v3): the secondary and TEFA
 * beneficiaries take a fixed amount or a percentage of the total (rounded down to the cent), the primary beneficiary receives the rest, so the transfers
 * always add up to the amount of the payment.
 */
final class SplitCalculator
{
    public const int MAX_TRANSFERS = 5;

    /**
     * @param  list<array{iban: string, label?: string|null, kind?: string|null, percentage?: float|int|string|null, amount_cents?: int|string|null}>  $rules
     * @return list<array{iban: string, label: string, kind: string, amount_cents: int}>
     *
     * @throws HubException
     */
    public function allocate(int $amountCents, array $rules, ?string $primaryIban): array
    {
        $primary = null;
        $others = [];

        foreach ($rules as $rule) {
            $kind = SplitKind::tryFrom((string) ($rule['kind'] ?? 'secondary')) ?? SplitKind::Secondary;

            if ($kind === SplitKind::Primary) {
                $primary = $rule;

                continue;
            }

            $others[] = ['rule' => $rule, 'kind' => $kind];
        }

        $primaryIban = (string) ($primary['iban'] ?? $primaryIban ?? '');

        if ($primaryIban === '') {
            throw HubException::because('primary_iban_missing');
        }

        if (count($others) + 1 > self::MAX_TRANSFERS) {
            throw HubException::because('too_many_transfers', ['max' => self::MAX_TRANSFERS]);
        }

        $transfers = [];
        $allocated = 0;

        foreach ($others as $other) {
            $rule = $other['rule'];
            $cents = isset($rule['amount_cents']) && (int) $rule['amount_cents'] > 0
                ? (int) $rule['amount_cents']
                : (int) floor($amountCents * (float) ($rule['percentage'] ?? 0) / 100);

            if ($cents <= 0) {
                continue;
            }

            $allocated += $cents;
            $transfers[] = ['iban' => self::iban((string) $rule['iban']), 'label' => (string) ($rule['label'] ?? ''), 'kind' => $other['kind']->value, 'amount_cents' => $cents];
        }

        $rest = $amountCents - $allocated;

        if ($rest <= 0) {
            throw HubException::because('split_exceeds_amount', ['amount_cents' => $amountCents, 'allocated_cents' => $allocated]);
        }

        return [['iban' => self::iban($primaryIban), 'label' => (string) ($primary['label'] ?? ''), 'kind' => SplitKind::Primary->value, 'amount_cents' => $rest], ...$transfers];
    }

    /**
     * Splits an amount in installments of (nearly) the same size; the first installment takes the cents that do not divide evenly.
     *
     * @return list<int>
     */
    public function evenInstallments(int $amountCents, int $count): array
    {
        $count = max(1, $count);
        $base = intdiv($amountCents, $count);
        $parts = array_fill(0, $count, $base);
        $parts[0] += $amountCents - $base * $count;

        return $parts;
    }

    private static function iban(string $iban): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $iban));
    }
}
