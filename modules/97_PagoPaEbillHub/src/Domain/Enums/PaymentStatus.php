<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum PaymentStatus: string
{
    case Unpaid = 'unpaid';
    case PartiallyPaid = 'partially_paid';
    case PaidRt = 'paid_rt';
    case ReconciledFdr = 'reconciled_fdr';
    case Refunded = 'refunded';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
