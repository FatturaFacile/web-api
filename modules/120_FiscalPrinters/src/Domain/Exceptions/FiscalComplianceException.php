<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Exceptions;

use Illuminate\Validation\ValidationException;

/**
 * A request the fiscal rules of the country (or the state of the device) refuse. It is a validation error on the field that caused it, with the
 * message taken from `lang/{locale}/fiscal_printers.php` (`errors.<key>`).
 */
final class FiscalComplianceException extends ValidationException
{
    /**
     * @param  array<string, scalar>  $params
     */
    public static function invalid(string $field, string $key, array $params = []): self
    {
        return self::withMessages([$field => [__('fiscal_printers.errors.'.$key, $params)]]);
    }
}
