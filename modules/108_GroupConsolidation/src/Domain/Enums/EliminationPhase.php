<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Category of a consolidation journal.
 */
enum EliminationPhase: string
{
    use ListsValues;

    case Phase1Reciprocal = 'phase_1_reciprocal';
    case Phase1InTransitFx = 'phase_1_in_transit_fx';
    case Phase2UpiInventory = 'phase_2_upi_inventory';
    case Phase2UpiFixedAssets = 'phase_2_upi_fixed_assets';
    case Phase2DeferredTax = 'phase_2_deferred_tax';
    case Phase3EquityInvestment = 'phase_3_equity_investment';
    case Phase3GoodwillAmortization = 'phase_3_goodwill_amortization';
    case Phase3MinorityInterest = 'phase_3_minority_interest';
    case GaapAdjustment = 'gaap_adjustment';

    /**
     * Matrix column the journals of the phase are shown in.
     */
    public function column(): string
    {
        return match ($this) {
            self::Phase1Reciprocal, self::Phase1InTransitFx => 'phase_1',
            self::Phase2UpiInventory, self::Phase2UpiFixedAssets, self::Phase2DeferredTax => 'phase_2',
            self::Phase3EquityInvestment, self::Phase3GoodwillAmortization, self::Phase3MinorityInterest => 'phase_3',
            self::GaapAdjustment => 'gaap',
        };
    }
}
