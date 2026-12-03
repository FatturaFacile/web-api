<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum LotStatus: string
{
    use HasValues;

    case Open = 'open';
    case PartiallyConsumed = 'partially_consumed';
    case Closed = 'closed';
    case ExpiredInvoiced = 'expired_invoiced';

    /** A lot still holding goods at the partner. */
    public function isOpen(): bool
    {
        return $this === self::Open || $this === self::PartiallyConsumed;
    }

    /**
     * @return list<string>
     */
    public static function openValues(): array
    {
        return [self::Open->value, self::PartiallyConsumed->value];
    }
}
