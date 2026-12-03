<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

use Modules\UniversalBankStatementImporter\Domain\DTOs\ParsedLine;
use Modules\UniversalBankStatementImporter\Domain\Enums\BalanceStatus;

/**
 * Opening balance + sum of the movements = closing balance. The tolerance is an explicit decimal ("0.00" is strict); a file without an opening or a
 * closing balance cannot be verified and is reported as such, never as verified.
 */
final class BalanceVerifier
{
    /**
     * @param  list<ParsedLine>  $lines
     * @return array{status: BalanceStatus, opening_balance: string|null, closing_balance: string|null, calculated_closing_balance: string|null, discrepancy: string|null, verified: bool|null}
     */
    public static function verify(?string $opening, ?string $closing, array $lines, string $tolerance = '0.00'): array
    {
        if ($opening === null || $closing === null) {
            return [
                'status' => BalanceStatus::NOT_VERIFIABLE,
                'opening_balance' => $opening !== null ? Money::amount($opening) : null,
                'closing_balance' => $closing !== null ? Money::amount($closing) : null,
                'calculated_closing_balance' => null,
                'discrepancy' => null,
                'verified' => null,
            ];
        }

        $sum = '0';

        foreach ($lines as $line) {
            $sum = Money::add($sum, $line->amount);
        }

        $calculated = Money::add($opening, $sum);
        $discrepancy = Money::sub($closing, $calculated);
        $verified = Money::compare(Money::abs($discrepancy), Money::abs($tolerance)) <= 0;

        return [
            'status' => $verified ? BalanceStatus::VERIFIED : BalanceStatus::MISMATCH,
            'opening_balance' => Money::amount($opening),
            'closing_balance' => Money::amount($closing),
            'calculated_closing_balance' => $calculated,
            'discrepancy' => $discrepancy,
            'verified' => $verified,
        ];
    }
}
