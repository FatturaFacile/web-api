<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

enum TerminalTransactionStatus: string
{
    case Initiated = 'Initiated';
    case AwaitingCustomer = 'AwaitingCustomer';
    case Approved = 'Approved';
    case Declined = 'Declined';
    case Cancelled = 'Cancelled';
    case Timeout = 'Timeout';
    case Error = 'Error';

    public function isFinal(): bool
    {
        return ! in_array($this, [self::Initiated, self::AwaitingCustomer], true);
    }
}
