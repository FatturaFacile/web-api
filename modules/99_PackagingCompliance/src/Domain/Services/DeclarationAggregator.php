<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Services;

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionFact;
use Modules\PackagingCompliance\Domain\ValueObjects\DeclarationDraft;
use Modules\PackagingCompliance\Domain\ValueObjects\DeclarationLineData;

/**
 * Builds the periodic declarations from the contribution entries of a period.
 *
 * Italy (reference reading of the CONAI forms, to be checked against the consortium circulars): Mod. 6.1 is the periodic declaration of the contribution due
 * on the packaging sold in Italy by material; Mod. 6.2 lists the packaging of the goods exported (contribution not charged); the Mod. 6.5 summary lists the
 * exemptions granted to the habitual exporters within their plafond; Mod. 6.10 is the annual recap by material. Switzerland: one report per consortium
 * (SWICO, SENS, INOBAT, VetroSwiss) with the units, the weight and the fee by tariff code, exports excluded.
 */
final class DeclarationAggregator
{
    /**
     * @param  list<ContributionFact>  $facts  the entries of the period
     */
    public function aggregate(DeclarationForm $form, array $facts, string $currency): DeclarationDraft
    {
        $selected = array_values(array_filter($facts, fn (ContributionFact $fact): bool => $this->belongs($form, $fact)));
        $groups = [];

        foreach ($selected as $fact) {
            $key = $fact->tariffCode;
            $groups[$key] ??= ['material' => $fact->material, 'weight' => '0', 'units' => '0', 'exempt_weight' => '0', 'exempt_amount' => '0', 'net_amount' => '0', 'gross_amount' => '0'];
            $groups[$key]['weight'] = Dec::add($groups[$key]['weight'], $fact->weightKg);
            $groups[$key]['units'] = Dec::add($groups[$key]['units'], $fact->units);
            $groups[$key]['exempt_weight'] = Dec::add($groups[$key]['exempt_weight'], $fact->exemptWeightKg);
            $groups[$key]['exempt_amount'] = Dec::add($groups[$key]['exempt_amount'], $fact->exemptAmount);
            $groups[$key]['net_amount'] = Dec::add($groups[$key]['net_amount'], $fact->netAmount);
            $groups[$key]['gross_amount'] = Dec::add($groups[$key]['gross_amount'], $fact->grossAmount);
        }

        ksort($groups);

        $lines = [];
        $weight = '0';
        $units = '0';
        $exempt = '0';
        $amount = '0';

        foreach ($groups as $code => $group) {
            $net = Dec::sub($group['weight'], $group['exempt_weight']);
            $netUnits = Dec::isPositive($group['gross_amount']) ? Dec::mul($group['units'], Dec::div($group['net_amount'], $group['gross_amount'])) : $group['units'];
            $contribution = $form === DeclarationForm::ConaiMod62 ? '0' : $group['net_amount'];

            $lines[] = new DeclarationLineData(
                (string) $code,
                $group['material'],
                Dec::round($group['weight'], 6),
                Dec::round(Dec::div($group['weight'], '1000'), 6),
                Dec::round($group['units'], 4),
                Dec::round($group['exempt_weight'], 6),
                Dec::round($group['exempt_amount'], 2),
                Dec::round($net, 6),
                Dec::round($netUnits, 4),
                Dec::round($contribution, 2),
            );

            $weight = Dec::add($weight, $group['weight']);
            $units = Dec::add($units, $group['units']);
            $exempt = Dec::add($exempt, $group['exempt_amount']);
            $amount = Dec::add($amount, $contribution);
        }

        return new DeclarationDraft($form, $currency, Dec::round($weight, 6), Dec::round($units, 4), Dec::round($exempt, 2), Dec::round($amount, 2), $lines);
    }

    private function belongs(DeclarationForm $form, ContributionFact $fact): bool
    {
        if ($fact->scheme !== $form->scheme()) {
            return false;
        }

        $export = $fact->contactCountry !== null && $fact->contactCountry !== '' && strtoupper($fact->contactCountry) !== $form->country();

        return match ($form) {
            DeclarationForm::ConaiMod61 => ! $export,
            DeclarationForm::ConaiMod62 => $export,
            DeclarationForm::ConaiMod65Summary => $fact->conaiStatus === ConaiStatus::EsportatoreAbitualeMod65->value && Dec::isPositive($fact->exemptAmount),
            DeclarationForm::ConaiMod610 => true,
            DeclarationForm::Swico, DeclarationForm::Sens, DeclarationForm::Inobat, DeclarationForm::VetroSwiss => ! $export,
        };
    }
}
