<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\RegulatoryTariffRepository;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;
use Modules\WorkshopTireShop\Domain\Strategies\ChMfkTypenscheinStrategy;
use Modules\WorkshopTireShop\Domain\Strategies\ItRevisionePfuStrategy;
use Modules\WorkshopTireShop\Domain\ValueObjects\ChDisposalTariff;
use Modules\WorkshopTireShop\Domain\ValueObjects\PfuBracket;

/**
 * Builders of the unit tests of the workshop and tire shop vertical (Mod 124): a fixed clock, an in-memory tariff repository and the two strategies with the
 * reference configuration.
 */
function wtsClock(string $date): Clock
{
    return new readonly class(CarbonImmutable::parse($date)) implements Clock
    {
        public function __construct(private CarbonImmutable $moment) {}

        public function now(): CarbonImmutable
        {
            return $this->moment;
        }

        public function today(): CarbonImmutable
        {
            return $this->moment->startOfDay();
        }
    };
}

/**
 * @param  list<PfuBracket>|null  $pfu
 * @param  list<ChDisposalTariff>|null  $ch
 */
function wtsTariffs(?array $pfu = null, ?array $ch = null): RegulatoryTariffRepository
{
    return new readonly class($pfu ?? [new PfuBracket('PFU_A', 0.0, 3.0, '0.46'), new PfuBracket('PFU_B', 3.0, 7.0, '1.56'), new PfuBracket('PFU_C', 7.0, 12.0, '2.87'), new PfuBracket('PFU_D', 12.0, 20.0, '5.10')], $ch ?? [new ChDisposalTariff('VRG_PASSENGER', TireCategory::PASSENGER, '3.00', VatRegime::STANDARD), new ChDisposalTariff('VRG_MOTORCYCLE', TireCategory::MOTORCYCLE, '1.50', VatRegime::STANDARD)]) implements RegulatoryTariffRepository
    {
        /**
         * @param  list<PfuBracket>  $pfu
         * @param  list<ChDisposalTariff>  $ch
         */
        public function __construct(private array $pfu, private array $ch) {}

        public function pfuBrackets(CarbonImmutable $on): array
        {
            return $this->pfu;
        }

        public function chDisposalTariffs(CarbonImmutable $on): array
        {
            return $this->ch;
        }
    };
}

function wtsCh(string $today = '2027-01-18', ?RegulatoryTariffRepository $tariffs = null): ChMfkTypenscheinStrategy
{
    return new ChMfkTypenscheinStrategy(wtsClock($today), $tariffs ?? wtsTariffs(), (array) config('workshop_tire_shop.inspection.CH'), array_map('floatval', (array) config('workshop_tire_shop.vat.CH')));
}

function wtsIt(string $today = '2027-01-18', ?RegulatoryTariffRepository $tariffs = null): ItRevisionePfuStrategy
{
    return new ItRevisionePfuStrategy(wtsClock($today), $tariffs ?? wtsTariffs(), (array) config('workshop_tire_shop.inspection.IT'), array_map('floatval', (array) config('workshop_tire_shop.vat.IT')));
}
