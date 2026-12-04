<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use Modules\IndustrialCostAccounting\Domain\Contracts\CostAccountingMethodologyStrategyInterface;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Strategies\ChBebBabKaeferFullCostingStrategy;
use Modules\IndustrialCostAccounting\Domain\Strategies\ItDirectFullCostingValutazioneRimanenzeOic13Strategy;

/**
 * Picks the valuation strategy of an accounting standard.
 */
final class MethodologyResolver
{
    public function for(AccountingStandard $standard): CostAccountingMethodologyStrategyInterface
    {
        return match ($standard) {
            AccountingStandard::CH_BAB_FER => new ChBebBabKaeferFullCostingStrategy,
            AccountingStandard::IT_OIC13 => new ItDirectFullCostingValutazioneRimanenzeOic13Strategy,
        };
    }
}
