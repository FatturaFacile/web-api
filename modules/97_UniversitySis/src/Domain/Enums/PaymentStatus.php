<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Payment status of a fee installment.
 */
enum PaymentStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'PAYMENT_STATUS';

    case Pending = 'pending';
    case Paid = 'paid';
    case Overdue = 'overdue';
    case Cancelled = 'cancelled';
}
