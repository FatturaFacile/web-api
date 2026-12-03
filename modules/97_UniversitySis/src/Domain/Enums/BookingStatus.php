<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Status of an exam booking.
 */
enum BookingStatus: string
{
    use HasValues;

    private const string LABEL_GROUP = 'BOOKING_STATUS';

    case Booked = 'booked';
    case Graded = 'graded';
    case Closed = 'closed';
    case Cancelled = 'cancelled';
}
