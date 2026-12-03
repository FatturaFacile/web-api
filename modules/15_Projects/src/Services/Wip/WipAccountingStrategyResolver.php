<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Wip;

use Modules\Projects\Contracts\IProjectWipAccountingStrategy;

final class WipAccountingStrategyResolver
{
    /** @var list<IProjectWipAccountingStrategy> */
    private array $strategies;

    public function __construct(
        ChSwissGaapFer22LongTermContractsStrategy $chStrategy,
        ItOic23LavoriInCorsoSuOrdinazioneArt92_93TuirStrategy $itStrategy,
    ) {
        $this->strategies = [$chStrategy, $itStrategy];
    }

    public function resolve(string $countryCode): IProjectWipAccountingStrategy
    {
        foreach ($this->strategies as $strategy) {
            if ($strategy->supportsCountry($countryCode)) {
                return $strategy;
            }
        }

        return $this->strategies[1]; // Default IT OIC 23
    }
}
