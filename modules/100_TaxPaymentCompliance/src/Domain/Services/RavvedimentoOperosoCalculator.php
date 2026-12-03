<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\InterestRatePeriod;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\RavvedimentoResult;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\SanctionTierRule;

/**
 * Actuarial ravvedimento operoso (Art. 13 D.Lgs. 472/1997, D.Lgs. 87/2024): reduced sanction of the band that matches the delay plus the statutory legal
 * interest accrued day by day across the calendar years. The band table is chosen by the caller for the regime in force on the violation date.
 */
final readonly class RavvedimentoOperosoCalculator
{
    public function __construct(private DayCountInterestCalculator $interest) {}

    /**
     * @param  list<SanctionTierRule>  $tierRules
     * @param  list<InterestRatePeriod>  $legalRates
     */
    public function calculate(int $taxCents, CarbonImmutable $dueDate, CarbonImmutable $paymentDate, array $tierRules, array $legalRates): RavvedimentoResult
    {
        if ($taxCents <= 0) {
            throw TaxPaymentRuleViolation::because('RAVV_AMOUNT_POSITIVE');
        }

        $delayDays = (int) $dueDate->startOfDay()->diffInDays($paymentDate->startOfDay(), false);

        if ($delayDays <= 0) {
            throw TaxPaymentRuleViolation::because('RAVV_NOT_LATE', ['days' => $delayDays]);
        }

        $rule = $this->ruleFor($delayDays, $tierRules);
        $percent = $rule->percentFor($delayDays);
        $segments = $this->interest->segments($taxCents, $dueDate, $paymentDate, $legalRates);

        return new RavvedimentoResult(
            delayDays: $delayDays,
            tier: $rule->tier,
            tierRuleCode: $rule->code,
            reducedPenaltyPercent: $percent,
            penaltyCents: (int) round($taxCents * $percent / 100),
            interestSegments: $segments,
            interestCents: $this->interest->totalCents($segments),
        );
    }

    /**
     * @param  list<SanctionTierRule>  $tierRules
     */
    private function ruleFor(int $delayDays, array $tierRules): SanctionTierRule
    {
        foreach ($tierRules as $rule) {
            if ($rule->covers($delayDays)) {
                return $rule;
            }
        }

        throw TaxPaymentRuleViolation::because('RAVV_NO_TIER', ['days' => $delayDays]);
    }
}
