<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

enum ClosureTransmissionStatus: string
{
    case Pending = 'Pending';
    case Transmitted = 'Transmitted';
    case Accepted = 'Accepted';
    case Rejected = 'Rejected';

    /**
     * A closure whose totals the Agenzia delle Entrate has not accepted yet can be sent again.
     */
    public function canRetry(): bool
    {
        return in_array($this, [self::Pending, self::Rejected], true);
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
