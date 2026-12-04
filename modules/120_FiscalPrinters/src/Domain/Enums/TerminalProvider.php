<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

enum TerminalProvider: string
{
    case WorldlineEp2 = 'WorldlineEp2';
    case SixEp2 = 'SixEp2';
    case PostFinance = 'PostFinance';
    case Nexi = 'Nexi';
    case SumUp = 'SumUp';
    case StripeTerminal = 'StripeTerminal';
    case TwintQr = 'TwintQr';

    /**
     * Terminals driven through the ep2 / OPI message bridge.
     */
    public function isEp2(): bool
    {
        return in_array($this, [self::WorldlineEp2, self::SixEp2, self::PostFinance, self::Nexi], true);
    }

    public function isCloud(): bool
    {
        return in_array($this, [self::SumUp, self::StripeTerminal], true);
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
