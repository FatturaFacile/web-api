<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Enums\Jurisdiction;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Italy: OIC 32 and art. 2426 co. 1 n. 11-bis c.c. Derivatives are measured at fair value. A cash flow hedge books the effective portion to the
 * equity reserve "Riserva per operazioni di copertura dei flussi finanziari attesi" (SP A.VII), net of deferred taxes, and the ineffective portion
 * to the income statement (D.18.d revaluations / D.19.d write-downs of derivative financial instruments); the reserve is released to the income
 * statement when the hedged cash flow occurs. A fair value hedge and a non-hedging derivative go to D.18.d / D.19.d. The notes (art. 2427-bis c.c.)
 * report notional, fair value, hierarchy level, underlying and the movement of the reserve.
 */
final class ItOic32StrumentiFinanziariDerivatiStrategy extends AbstractDerivativeComplianceStrategy
{
    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::It;
    }

    public function standard(): string
    {
        return 'OIC32';
    }

    public function carryingAmount(HedgePurpose $purpose, string $fairValue, bool $observableMarket): string
    {
        return Dec::money($fairValue);
    }

    public function disclosure(array $derivatives, int $year): array
    {
        $assets = '0';
        $liabilities = '0';
        $notional = [];
        $levels = ['level_1' => 0, 'level_2' => 0, 'level_3' => 0];
        $reserve = ['opening' => '0', 'increase' => '0', 'release' => '0', 'closing' => '0'];

        foreach ($derivatives as $row) {
            $fairValue = (string) $row['fair_value'];
            if (Dec::isNegative($fairValue)) {
                $liabilities = Dec::add($liabilities, $fairValue);
            } else {
                $assets = Dec::add($assets, $fairValue);
            }

            $pair = $row['buy_currency'].'/'.$row['sell_currency'];
            $notional[$pair] = Dec::add($notional[$pair] ?? '0', (string) $row['notional_amount']);
            $levels[(string) $row['hierarchy_level']] = ($levels[(string) $row['hierarchy_level']] ?? 0) + 1;

            if ($row['hedge_purpose'] === HedgePurpose::CashFlowHedge->value) {
                $reserve['opening'] = Dec::add($reserve['opening'], (string) ($row['reserve_opening'] ?? '0'));
                $movement = (string) ($row['reserve_movement'] ?? '0');
                $bucket = Dec::isNegative($movement) ? 'release' : 'increase';
                $reserve[$bucket] = Dec::add($reserve[$bucket], $movement);
                $reserve['closing'] = Dec::add($reserve['closing'], (string) ($row['reserve_closing'] ?? '0'));
            }
        }

        $rate = (string) config('fx_hedging.it.reserve_deferred_tax_rate', '24.00');

        return [
            'standard' => 'OIC 32',
            'legal_reference' => 'art. 2426 co. 1 n. 11-bis c.c.; art. 2427-bis c.c.; OIC 32',
            'year' => $year,
            'derivatives' => $derivatives,
            'positive_fair_value_total' => Dec::money($assets),
            'negative_fair_value_total' => Dec::money($liabilities),
            'net_fair_value_total' => Dec::money(Dec::add($assets, $liabilities)),
            'notional_by_pair' => array_map(static fn (string $value): string => Dec::money($value), $notional),
            'fair_value_hierarchy' => $levels,
            'cash_flow_hedge_reserve' => [
                'balance_sheet_reference' => 'SP A.VII',
                'opening' => Dec::money($reserve['opening']),
                'increase' => Dec::money($reserve['increase']),
                'release' => Dec::money($reserve['release']),
                'closing' => Dec::money($reserve['closing']),
                'deferred_tax_rate' => $rate,
                'deferred_tax_on_closing' => Dec::money(Dec::mul($reserve['closing'], Dec::div($rate, '100'))),
            ],
            'income_statement_references' => ['revaluations' => 'CE D.18.d', 'write_downs' => 'CE D.19.d'],
        ];
    }

    /** Italy knows no safe harbour table: the arm's length of intercompany interest is outside the scope of this check. */
    public function validateIntercompanyRate(RateCheckInput $input): SafeHarbourVerdict
    {
        return new SafeHarbourVerdict(
            SafeHarbourStatus::NotApplicable,
            Dec::round($input->appliedRatePercent, 4),
            null,
            null,
            '0.00',
            '0.00',
            '0.00',
            '0.00',
            'it_no_safe_harbour',
            null,
        );
    }

    public function withholdingOnIntercompanyInterest(string $grossInterest, string $payeeJurisdiction, bool $associatedCompany): WithholdingResult
    {
        $rules = (array) config('fx_hedging.it.intercompany_interest_withholding', []);

        if (strtoupper($payeeJurisdiction) === Jurisdiction::It->value) {
            [$rate, $code] = [(string) ($rules['resident'] ?? '0'), 'it_interest_resident_no_withholding'];
        } elseif ($associatedCompany) {
            [$rate, $code] = [(string) ($rules['non_resident_associated'] ?? '0'), 'it_interest_associated_directive'];
        } else {
            [$rate, $code] = [(string) ($rules['non_resident'] ?? '26'), 'it_interest_non_resident_26'];
        }

        return new WithholdingResult(Dec::round($rate, 2), Dec::money(Dec::mul($grossInterest, Dec::div($rate, '100'))), $code);
    }

    public function withholdingOnSecurityIncome(AssetClass $class, string $grossIncome): WithholdingResult
    {
        $rates = (array) config('fx_hedging.it.securities_interest_withholding', []);
        $rate = (string) ($rates[$class->value] ?? '26.00');

        return new WithholdingResult(Dec::round($rate, 2), Dec::money(Dec::mul($grossIncome, Dec::div($rate, '100'))), 'it_securities_'.$class->value);
    }

    protected function cashFlowHedge(EntryBuilder $builder, DerivativeAccountingContext $context): void
    {
        $taxRate = Dec::div((string) config('fx_hedging.it.reserve_deferred_tax_rate', '24.00'), '100');
        $tax = Dec::mul($context->effectiveChange, $taxRate);
        $net = Dec::sub($context->effectiveChange, Dec::money($tax));

        $builder->credit(HedgingAccountRole::CashFlowHedgeReserve, $net, $context->description);
        $builder->credit(HedgingAccountRole::DeferredTaxLiability, $tax, $context->description);
        $builder->result($context->ineffectiveChange, $context->description);
    }

    protected function recycleCashFlowHedge(string $reserveShare, SettlementAccountingContext $context): array
    {
        $taxRate = Dec::div((string) config('fx_hedging.it.reserve_deferred_tax_rate', '24.00'), '100');
        $tax = Dec::money(Dec::mul($reserveShare, $taxRate));
        $net = Dec::sub($reserveShare, $tax);

        return (new EntryBuilder)
            ->debit(HedgingAccountRole::CashFlowHedgeReserve, $net, $context->description)
            ->debit(HedgingAccountRole::DeferredTaxLiability, $tax, $context->description)
            ->credit(HedgingAccountRole::RealizedFxResult, $reserveShare, $context->description)
            ->lines();
    }
}
