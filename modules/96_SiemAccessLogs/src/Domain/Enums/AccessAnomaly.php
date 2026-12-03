<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Enums;

/** Anomaly detected on an access event. */
enum AccessAnomaly: string
{
    case BruteForce = 'BruteForce';
    case ImpossibleTravel = 'ImpossibleTravel';
}
