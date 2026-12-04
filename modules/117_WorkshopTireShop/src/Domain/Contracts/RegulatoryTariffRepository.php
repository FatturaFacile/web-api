<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\ValueObjects\ChDisposalTariff;
use Modules\WorkshopTireShop\Domain\ValueObjects\PfuBracket;

/**
 * The regulatory tariffs valid on a date: the rows of the company first, then the global reference rows.
 */
interface RegulatoryTariffRepository
{
    /**
     * @return list<PfuBracket> ordered by minimum weight
     */
    public function pfuBrackets(CarbonImmutable $on): array;

    /**
     * @return list<ChDisposalTariff>
     */
    public function chDisposalTariffs(CarbonImmutable $on): array;
}
