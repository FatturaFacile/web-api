<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Interest basis of a facility: fixed, Euribor or SARON plus spread.
 */
enum RateBenchmark: string
{
    use HasValues;

    case FIXED = 'fixed';
    case EURIBOR = 'euribor';
    case SARON = 'saron';
}
