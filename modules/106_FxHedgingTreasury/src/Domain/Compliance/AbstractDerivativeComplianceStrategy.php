<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * What both jurisdictions share: the position of the derivative, the speculative and fair value hedge treatment, and the cash settlement. The
 * cash flow hedge (where the effective portion goes) is the point where the standards differ.
 */
abstract class AbstractDerivativeComplianceStrategy implements TreasuryHedgingComplianceStrategyInterface
{
    public function valuationEntries(DerivativeAccountingContext $context): array
    {
        $delta = Dec::sub($context->newCarrying, $context->previousCarrying);

        if (Dec::isZero(Dec::money($delta))) {
            return [];
        }

        $builder = (new EntryBuilder)->position($context->previousCarrying, $context->newCarrying, $context->description);

        match ($context->purpose) {
            HedgePurpose::SpeculativeNonHedge => $builder->result($delta, $context->description),
            HedgePurpose::FairValueHedge => $this->fairValueHedge($builder, $context, $delta),
            HedgePurpose::CashFlowHedge => $this->cashFlowHedge($builder, $context),
        };

        return $builder->lines();
    }

    public function settlementEntries(SettlementAccountingContext $context): array
    {
        $carrying = Dec::mul($context->carryingAmount, $context->share);
        $cash = Dec::money($context->cashResult);
        $builder = (new EntryBuilder)->release($carrying, $context->description);
        $builder->debit(HedgingAccountRole::BankClearing, $cash, $context->description);
        // The difference between the cash settled and the carrying amount released is a realised result.
        $builder->credit(HedgingAccountRole::RealizedFxResult, Dec::sub($cash, Dec::money($carrying)), $context->description);

        return $builder->lines();
    }

    public function recyclingEntries(SettlementAccountingContext $context): array
    {
        $amount = Dec::mul($context->effectivePortion, $context->share);

        if (Dec::isZero(Dec::money($amount))) {
            return [];
        }

        return match ($context->purpose) {
            HedgePurpose::CashFlowHedge => $this->recycleCashFlowHedge($amount, $context),
            HedgePurpose::FairValueHedge => (new EntryBuilder)
                ->debit(HedgingAccountRole::HedgedItemAdjustment, $amount, $context->description)
                ->credit(HedgingAccountRole::RealizedFxResult, $amount, $context->description)
                ->lines(),
            HedgePurpose::SpeculativeNonHedge => [],
        };
    }

    /**
     * Where the effective portion of a cash flow hedge goes.
     */
    abstract protected function cashFlowHedge(EntryBuilder $builder, DerivativeAccountingContext $context): void;

    /**
     * @return list<ProposedEntryLine>
     */
    abstract protected function recycleCashFlowHedge(string $reserveShare, SettlementAccountingContext $context): array;

    /**
     * Fair value hedge: the change of the derivative goes to the income statement and so does the opposite change of the hedged item, which adjusts
     * the carrying amount of the item. The net effect on the income statement is the ineffective portion.
     */
    private function fairValueHedge(EntryBuilder $builder, DerivativeAccountingContext $context, string $delta): void
    {
        $builder->result($delta, $context->description);
        $builder->credit(HedgingAccountRole::HedgedItemAdjustment, $context->effectiveChange, $context->description);
        $builder->result(Dec::neg($context->effectiveChange), $context->description);
    }
}
