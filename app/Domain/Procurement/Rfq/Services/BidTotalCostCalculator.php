<?php

declare(strict_types=1);

namespace App\Domain\Procurement\Rfq\Services;

use App\Domain\Procurement\Rfq\ValueObjects\BidCostBreakdown;
use Modules\Procurement\Support\Decimal;

/**
 * Pure calculator turning a bid's net amount and cost add-ons into landed cost and total cost of ownership.
 *
 * Customs duty is levied on the customs value (net + shipping + insurance, i.e. CIF basis). The financing
 * cost prices the payment terms: landed * annual cost of capital * (reference days - payment days) / 365.
 */
final class BidTotalCostCalculator
{
    private const DAYS_PER_YEAR = '365';

    public function calculate(
        string $netAmount,
        string $shippingCost,
        string $customsDutyPercent,
        string $insuranceCost,
        string $otherLandedCharges,
        int $paymentTermsDays,
        string $annualCostOfCapitalPercent,
        int $referencePaymentTermsDays,
    ): BidCostBreakdown {
        $net = Decimal::of($netAmount, 4);
        $shipping = Decimal::of($shippingCost, 4);
        $insurance = Decimal::of($insuranceCost, 4);
        $other = Decimal::of($otherLandedCharges, 4);
        $dutyPercent = Decimal::of($customsDutyPercent, 4);

        $customsValue = Decimal::add(Decimal::add($net, $shipping, 4), $insurance, 4);
        $duty = Decimal::div(Decimal::mul($customsValue, $dutyPercent, 6), '100', 4);

        $landed = Decimal::add(Decimal::add($customsValue, $duty, 4), $other, 4);

        $dayDelta = $referencePaymentTermsDays - max(0, $paymentTermsDays);
        $annualRate = Decimal::div(Decimal::of($annualCostOfCapitalPercent, 4), '100', 8);
        $financing = Decimal::div(
            Decimal::mul(Decimal::mul($landed, $annualRate, 8), (string) $dayDelta, 8),
            self::DAYS_PER_YEAR,
            4,
        );

        return new BidCostBreakdown(
            netAmount: $net,
            shippingCost: $shipping,
            insuranceCost: $insurance,
            customsDuty: $duty,
            otherLandedCharges: $other,
            landedCost: $landed,
            financingCost: $financing,
            totalCostOfOwnership: Decimal::add($landed, $financing, 4),
        );
    }
}
