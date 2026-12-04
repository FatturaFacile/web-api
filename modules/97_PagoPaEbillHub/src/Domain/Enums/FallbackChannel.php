<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum FallbackChannel: string
{
    case EmailQrBill = 'email_qr_bill';
    case PostalMod190 = 'postal_mod190';
    case Both = 'both';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
