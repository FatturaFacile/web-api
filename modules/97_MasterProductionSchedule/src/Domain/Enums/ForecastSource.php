<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Enums;

/**
 * Where the forecast demand of a bucket comes from: the AI forecast of Mod 094, the sales quotas of Mod 035, or the AI forecast with the quotas filling the buckets it does not cover.
 */
enum ForecastSource: string
{
    case Auto = 'Auto';
    case AiForecast = 'AiForecast';
    case SalesQuota = 'SalesQuota';

}
