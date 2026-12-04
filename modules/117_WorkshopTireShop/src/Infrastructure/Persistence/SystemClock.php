<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Persistence;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;

/**
 * The application clock (respects the test clock of the framework).
 */
final class SystemClock implements Clock
{
    public function now(): CarbonImmutable
    {
        return CarbonImmutable::now();
    }

    public function today(): CarbonImmutable
    {
        return CarbonImmutable::now()->startOfDay();
    }
}
