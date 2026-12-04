<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum BillingStatus: string
{
    use HasValues;

    case Draft = 'draft';
    case Approved = 'approved';
    case Invoiced = 'invoiced';
    case Cancelled = 'cancelled';

    public function isOpen(): bool
    {
        return $this === self::Draft || $this === self::Approved;
    }
}
