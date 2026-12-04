<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Carbon\CarbonImmutable;

/**
 * The current moment, injectable so that the regulatory and campaign rules are deterministic.
 */
interface Clock
{
    public function now(): CarbonImmutable;

    public function today(): CarbonImmutable;
}
