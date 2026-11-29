<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Services;

use Modules\NutritionPractice\Domain\Enums\ServiceKind;

/**
 * Pure billing arithmetic of the practice, in integer cents.
 *
 * Italy: the integrative social security contribution (ENPAB 4 % for biologist nutritionists, ENPAM 2 % for medical dietologists) is added to the fee
 * and follows its VAT treatment; healthcare services are VAT exempt under art. 10, comma 1, n. 18 D.P.R. 633/72 (natura N4), non-therapeutic wellness
 * and coaching services carry the standard VAT; the stamp duty is due above the threshold on the exempt amounts.
 * Switzerland: the tariff 590 services are units of five minutes times the tax point value, VAT exempt (medical services).
 */
final class NutritionBillingCalculator
{
    /**
     * @param  list<array{description: string, amount_cents: int}>  $fees  professional fees before the contribution
     * @param  float  $socialSecurityRate  percent of the fee (ENPAB 4, ENPAM 2, 0 for none)
     * @param  float  $vatRate  standard VAT percent, applied to wellness services only
     * @param  array{threshold_cents: int, amount_cents: int}  $stampDuty
     * @return array{jurisdiction: string, service_kind: string, vat_nature: string|null, net_cents: int, social_security_cents: int, vat_cents: int, stamp_duty_cents: int, stamp_duty_charged: bool, total_cents: int, exempt_base_cents: int, vat_rate: float, social_security_rate: float, lines: list<array{code: string, description: string, amount_cents: int, tax_rate: float}>}
     */
    public function italian(array $fees, ServiceKind $kind, float $socialSecurityRate, float $vatRate, array $stampDuty, bool $stampDutyCharged, string $healthcareVatNature = 'N4'): array
    {
        $net = (int) array_sum(array_column($fees, 'amount_cents'));
        $contribution = (int) round($net * $socialSecurityRate / 100);
        $taxable = $net + $contribution;
        $healthcare = $kind === ServiceKind::HEALTHCARE;
        $rate = $healthcare ? 0.0 : $vatRate;
        $vat = $healthcare ? 0 : (int) round($taxable * $vatRate / 100);
        $exemptBase = $healthcare ? $taxable : 0;
        $stampDue = $exemptBase > $stampDuty['threshold_cents'];
        $stamp = $stampDue ? $stampDuty['amount_cents'] : 0;

        $lines = [];

        foreach ($fees as $fee) {
            $lines[] = ['code' => 'professional_fee', 'description' => $fee['description'], 'amount_cents' => $fee['amount_cents'], 'tax_rate' => $rate];
        }

        if ($contribution > 0) {
            $lines[] = ['code' => 'social_security_contribution', 'description' => 'social_security_contribution', 'amount_cents' => $contribution, 'tax_rate' => $rate];
        }

        return [
            'jurisdiction' => 'IT',
            'service_kind' => $kind->value,
            'vat_nature' => $healthcare ? $healthcareVatNature : null,
            'net_cents' => $net,
            'social_security_cents' => $contribution,
            'vat_cents' => $vat,
            'stamp_duty_cents' => $stamp,
            'stamp_duty_charged' => $stampDue && $stampDutyCharged,
            'total_cents' => $taxable + $vat + ($stampDue && $stampDutyCharged ? $stamp : 0),
            'exempt_base_cents' => $exemptBase,
            'vat_rate' => $rate,
            'social_security_rate' => $socialSecurityRate,
            'lines' => $lines,
        ];
    }

    /**
     * @param  list<array{code: string, description: string, units: int, quantity: int}>  $services  tariff 590 services: units of five minutes per session
     * @return array{jurisdiction: string, tax_point_value: float, net_cents: int, vat_cents: int, total_cents: int, total_units: int, lines: list<array{code: string, description: string, units: int, quantity: int, tax_points: int, amount_cents: int}>}
     */
    public function swiss(array $services, float $taxPointValue): array
    {
        $lines = [];
        $net = 0;
        $units = 0;

        foreach ($services as $service) {
            $taxPoints = $service['units'] * $service['quantity'];
            $amount = (int) round($taxPoints * $taxPointValue * 100);
            $lines[] = ['code' => $service['code'], 'description' => $service['description'], 'units' => $service['units'], 'quantity' => $service['quantity'], 'tax_points' => $taxPoints, 'amount_cents' => $amount];
            $net += $amount;
            $units += $taxPoints;
        }

        return ['jurisdiction' => 'CH', 'tax_point_value' => $taxPointValue, 'net_cents' => $net, 'vat_cents' => 0, 'total_cents' => $net, 'total_units' => $units, 'lines' => $lines];
    }
}
