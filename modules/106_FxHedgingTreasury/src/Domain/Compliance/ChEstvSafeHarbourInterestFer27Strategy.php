<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Enums\Jurisdiction;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Switzerland: ESTV safe harbour interest rates and Swiss GAAP FER 27 / Art. 960b CO.
 *
 * Safe harbour (annual ESTV / AFC circular on interest rates for advances and loans in CHF and foreign currencies): the Swiss company must charge at
 * least the minimum rate on an advance to a shareholder or related party and may deduct at most the maximum rate on a loan from one. A rate outside
 * the safe harbour risks the requalification of the difference as a hidden profit distribution (geldwerte Leistung) subject to the 35% withholding tax
 * (Verrechnungssteuer / Imposta preventiva).
 *
 * Valuation: derivatives are measured at market value when an active market exists (Art. 960b para. 1 CO); without one the lower of cost or market
 * applies (para. 2), so a speculative derivative without observable market points is carried at no more than zero (losses recognised, gains
 * disclosed as unrecognised). A hedging derivative follows the hedged item under FER 27: the effective portion is deferred in a balance sheet
 * account until the hedged transaction is recognised.
 */
final class ChEstvSafeHarbourInterestFer27Strategy extends AbstractDerivativeComplianceStrategy
{
    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::Ch;
    }

    public function standard(): string
    {
        return 'FER27';
    }

    public function carryingAmount(HedgePurpose $purpose, string $fairValue, bool $observableMarket): string
    {
        if ($purpose === HedgePurpose::SpeculativeNonHedge && ! $observableMarket && Dec::isPositive($fairValue)) {
            return '0.00';
        }

        return Dec::money($fairValue);
    }

    public function validateIntercompanyRate(RateCheckInput $input): SafeHarbourVerdict
    {
        $applied = Dec::round($input->appliedRatePercent, 4);
        $taxRate = (string) config('fx_hedging.ch.withholding_tax_rate', '35');
        $limit = $input->direction === SafeHarbourDirection::AdvanceToRelated ? $input->minLendingRate : $input->maxBorrowingRate;

        if (! $input->rateKnown || $limit === null) {
            return new SafeHarbourVerdict(SafeHarbourStatus::MissingRate, $applied, null, null, '0.00', Dec::round($taxRate, 2), '0.00', '0.00', 'safe_harbour_rate_missing', $input->circularReference);
        }

        $limit = Dec::round($limit, 4);
        $tolerance = (string) config('fx_hedging.ch.safe_harbour_tolerance', '0');
        // Seen from the Swiss company: a lender must reach the minimum, a borrower must not pay more than the maximum.
        $delta = $input->direction === SafeHarbourDirection::AdvanceToRelated ? Dec::sub($applied, $limit) : Dec::sub($limit, $applied);
        $breach = Dec::cmp($delta, Dec::neg($tolerance)) < 0;

        if (! $breach) {
            return new SafeHarbourVerdict(SafeHarbourStatus::Compliant, $applied, $limit, Dec::round($delta, 4), '0.00', Dec::round($taxRate, 2), '0.00', '0.00', 'safe_harbour_compliant', $input->circularReference);
        }

        $gap = Dec::abs($delta);
        $base = Dec::money(Dec::mul(Dec::mul($input->averagePrincipal, Dec::div($gap, '100')), $input->yearFraction));
        $tax = Dec::money(Dec::mul($base, Dec::div($taxRate, '100')));
        $grossedUp = Dec::money(Dec::mul($base, Dec::div($taxRate, Dec::sub('100', $taxRate))));

        return new SafeHarbourVerdict(
            SafeHarbourStatus::Breach,
            $applied,
            $limit,
            Dec::round($delta, 4),
            $base,
            Dec::round($taxRate, 2),
            $tax,
            $grossedUp,
            $input->direction === SafeHarbourDirection::AdvanceToRelated ? 'safe_harbour_breach_min_lending' : 'safe_harbour_breach_max_borrowing',
            $input->circularReference,
        );
    }

    public function disclosure(array $derivatives, int $year): array
    {
        $positive = '0';
        $negative = '0';
        $notional = [];
        $unrecognised = '0';
        $deferred = '0';

        foreach ($derivatives as $row) {
            $fairValue = (string) $row['fair_value'];
            $carrying = (string) ($row['carrying_amount'] ?? $fairValue);

            if (Dec::isNegative($fairValue)) {
                $negative = Dec::add($negative, $fairValue);
            } else {
                $positive = Dec::add($positive, $fairValue);
            }

            $pair = $row['buy_currency'].'/'.$row['sell_currency'];
            $notional[$pair] = Dec::add($notional[$pair] ?? '0', (string) $row['notional_amount']);
            $unrecognised = Dec::add($unrecognised, Dec::sub($fairValue, $carrying));

            if ($row['hedge_purpose'] === HedgePurpose::CashFlowHedge->value) {
                $deferred = Dec::add($deferred, (string) ($row['reserve_closing'] ?? '0'));
            }
        }

        return [
            'standard' => 'Swiss GAAP FER 27',
            'legal_reference' => 'Art. 960b CO; Art. 959c para. 2 CO; Swiss GAAP FER 27',
            'year' => $year,
            'derivatives' => $derivatives,
            'positive_replacement_value_total' => Dec::money($positive),
            'negative_replacement_value_total' => Dec::money($negative),
            'net_replacement_value_total' => Dec::money(Dec::add($positive, $negative)),
            'contract_volume_by_pair' => array_map(static fn (string $value): string => Dec::money($value), $notional),
            'unrecognised_gains' => Dec::money($unrecognised),
            'deferred_hedge_result' => Dec::money($deferred),
            'measurement_basis' => ['market_value' => 'Art. 960b para. 1 CO', 'lower_of_cost_or_market' => 'Art. 960b para. 2 CO'],
        ];
    }

    public function withholdingOnIntercompanyInterest(string $grossInterest, string $payeeJurisdiction, bool $associatedCompany): WithholdingResult
    {
        // Interest on an intercompany loan at an arm's length rate is not subject to the withholding tax; only a hidden distribution is (see the safe harbour).
        return new WithholdingResult('0.00', '0.00', 'ch_interest_intercompany_no_vt');
    }

    public function withholdingOnSecurityIncome(AssetClass $class, string $grossIncome): WithholdingResult
    {
        $interestBearing = in_array($class, [AssetClass::TimeDeposit, AssetClass::GovernmentBond, AssetClass::CorporateBond, AssetClass::MoneyMarketFund], true);
        $rate = $interestBearing ? (string) config('fx_hedging.ch.securities_interest_withholding', '35') : (string) config('fx_hedging.ch.withholding_tax_rate', '35');

        return new WithholdingResult(Dec::round($rate, 2), Dec::money(Dec::mul($grossIncome, Dec::div($rate, '100'))), 'ch_securities_vt');
    }

    protected function cashFlowHedge(EntryBuilder $builder, DerivativeAccountingContext $context): void
    {
        $builder->credit(HedgingAccountRole::DeferredHedgeResult, $context->effectiveChange, $context->description);
        $builder->result($context->ineffectiveChange, $context->description);
    }

    protected function recycleCashFlowHedge(string $reserveShare, SettlementAccountingContext $context): array
    {
        return (new EntryBuilder)
            ->debit(HedgingAccountRole::DeferredHedgeResult, $reserveShare, $context->description)
            ->credit(HedgingAccountRole::RealizedFxResult, $reserveShare, $context->description)
            ->lines();
    }
}
