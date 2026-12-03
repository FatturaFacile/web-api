<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Domain\Enums;

/**
 * Periodic checks the Swiss GeBüV requires on preserved records.
 */
enum PeriodicCheckType: string
{
    case Availability = 'availability';
    case Readability = 'readability';
    case Integrity = 'integrity';
}
