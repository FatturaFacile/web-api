<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Services;

use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;

/**
 * The Codice Lotteria degli Scontrini: exactly eight upper case letters and digits. The customer shows it as a barcode; the till reads it with a
 * scanner or the cashier types it.
 */
final class LotteryCode
{
    public const string Pattern = '/^[A-Z0-9]{8}$/';

    public static function isValid(string $code): bool
    {
        return preg_match(self::Pattern, $code) === 1;
    }

    /**
     * @throws FiscalComplianceException
     */
    public static function assertValid(string $code, string $field = 'lottery_code'): string
    {
        if (! self::isValid($code)) {
            throw FiscalComplianceException::invalid($field, 'lottery_invalid');
        }

        return $code;
    }
}
