<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum FdrStatus: string
{
    case Imported = 'imported';
    case MatchedIur = 'matched_iur';
    case ReconciledLedger = 'reconciled_ledger';
    case Discrepancy = 'discrepancy';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
