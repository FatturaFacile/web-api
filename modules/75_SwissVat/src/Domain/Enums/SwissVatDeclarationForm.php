<?php

declare(strict_types=1);

namespace Modules\SwissVat\Domain\Enums;

/**
 * The ESTV declaration form the return is filed on: 050 for the effective method, 051 for the Saldosteuersatz method with one
 * rate, 052 for the Saldosteuersatz method with two rates (the second rate line, boxes 332 / 333, is filled).
 */
enum SwissVatDeclarationForm: string
{
    case Effective = '050';
    case SaldosteuersatzSingleRate = '051';
    case SaldosteuersatzTwoRates = '052';

    public static function resolve(SwissVatMethod $method, bool $twoRates): self
    {
        return match (true) {
            $method === SwissVatMethod::Effective => self::Effective,
            $twoRates => self::SaldosteuersatzTwoRates,
            default => self::SaldosteuersatzSingleRate,
        };
    }
}
