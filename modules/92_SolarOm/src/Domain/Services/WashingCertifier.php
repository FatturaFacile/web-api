<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Services;

/**
 * Verification of a washing: the mean temperature corrected performance ratio of the comparable days before and after it,
 * the recovered energy and the pay-back time. Pure.
 */
final class WashingCertifier
{
    /**
     * @param  list<float>  $preRatios  PR_corr (percent) of the days before the washing
     * @param  list<float>  $postRatios  PR_corr (percent) of the days after the washing
     * @param  list<float>  $postIrradiation  H_poa (kWh/m2) of the post washing days
     * @return array{pr_pre: float|null, pr_post: float|null, gain_percent: float|null, recovered_kwh_per_day: float|null, recovered_kwh: float|null, payback_days: float|null, enough_data: bool}
     */
    public function verify(array $preRatios, array $postRatios, array $postIrradiation, float $nominalKwp, float $tariff, float $cost, int $projectionDays): array
    {
        if ($preRatios === [] || $postRatios === []) {
            return ['pr_pre' => null, 'pr_post' => null, 'gain_percent' => null, 'recovered_kwh_per_day' => null, 'recovered_kwh' => null, 'payback_days' => null, 'enough_data' => false];
        }

        $pre = array_sum($preRatios) / count($preRatios);
        $post = array_sum($postRatios) / count($postRatios);
        $meanIrradiation = $postIrradiation === [] ? 0.0 : array_sum($postIrradiation) / count($postIrradiation);
        $gain = $pre > 0.0 ? ($post - $pre) / $pre * 100.0 : null;
        $perDay = max(0.0, ($post - $pre) / 100.0 * $nominalKwp * $meanIrradiation);
        $money = $perDay * $tariff;

        return [
            'pr_pre' => round($pre, 3),
            'pr_post' => round($post, 3),
            'gain_percent' => $gain === null ? null : round($gain, 3),
            'recovered_kwh_per_day' => round($perDay, 3),
            'recovered_kwh' => round($perDay * $projectionDays, 3),
            'payback_days' => $money > 0.0 ? round($cost / $money, 1) : null,
            'enough_data' => true,
        ];
    }

    /**
     * Whether the rinse water is demineralised enough (microsiemens per centimetre).
     */
    public function waterQualityOk(?float $conductivityUsCm, float $maxUsCm): ?bool
    {
        return $conductivityUsCm === null ? null : $conductivityUsCm <= $maxUsCm;
    }
}
