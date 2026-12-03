<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;

/**
 * Deterministic SHA-256 of a movement: (bank account, booking date, amount with four decimals, upper case currency, normalized transaction reference).
 * Without a usable reference (empty, NONREF, NOTPROVIDED) the reference component is a fingerprint of the movement content, so the same movement read
 * from an overlapping file always gets the same hash. Identical movements inside one file (two coffees on the same day) are told apart by their
 * running number, which is stable across overlapping files that list them in the same order.
 */
final class StatementDeduplicationHash
{
    private const array EMPTY_REFERENCES = ['', 'NONREF', 'NOTPROVIDED', 'NOTAVAILABLE', 'NOTAVAIL', 'NOREF', 'N/A', 'NA', '0'];

    public static function compute(string $bankAccountId, string $bookingDate, string $amount, string $currency, string $referenceComponent): string
    {
        return hash('sha256', implode('|', [
            $bankAccountId,
            $bookingDate,
            Money::amount($amount),
            strtoupper(trim($currency)),
            $referenceComponent,
        ]));
    }

    public static function normalizeReference(?string $reference): ?string
    {
        $normalized = strtoupper((string) preg_replace('/\s+/u', '', (string) $reference));

        return in_array($normalized, self::EMPTY_REFERENCES, true) ? null : $normalized;
    }

    /**
     * Content fingerprint of a movement that carries no reference.
     */
    public static function fingerprint(ParsedLine $line): string
    {
        $text = mb_strtolower((string) preg_replace('/[^\p{L}\p{N}]+/u', ' ', $line->description));

        return 'FP:'.hash('sha256', implode('|', [
            $line->valueDate,
            trim($text),
            strtoupper(str_replace(' ', '', (string) $line->counterpartyIban)),
            mb_strtolower(trim((string) $line->counterpartyName)),
            $line->feeAmount !== null ? Money::amount($line->feeAmount) : '',
        ]));
    }

    /**
     * The hash of every line, in order.
     *
     * @param  list<ParsedLine>  $lines
     * @return list<string>
     */
    public static function forLines(string $bankAccountId, array $lines): array
    {
        $seen = [];
        $hashes = [];

        foreach ($lines as $line) {
            $reference = self::normalizeReference($line->externalTxRef) ?? self::fingerprint($line);
            $key = implode('|', [$line->bookingDate, Money::amount($line->amount), strtoupper($line->currency), $reference]);
            $seen[$key] = ($seen[$key] ?? 0) + 1;

            $hashes[] = self::compute($bankAccountId, $line->bookingDate, $line->amount, $line->currency, $reference.($seen[$key] > 1 ? '#'.$seen[$key] : ''));
        }

        return $hashes;
    }
}
