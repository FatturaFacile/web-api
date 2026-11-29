<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Services;

use Modules\NutritionPractice\Domain\Enums\BiologicalSex;

/**
 * Completes an anthropometric / BIA measurement: every value the practitioner did not type but the equations can give (BMI, ratios, body fat from the
 * skinfolds, phase angle from the raw impedance, the fat and water compartments, ECW/TBW balance, the three resting metabolic rates and the TDEE).
 * Typed values always win over computed ones. Percentages of ECW and ICW are shares of the total body water; TBW and fat percentages are shares of the
 * body weight.
 */
final class MeasurementDerivation
{
    public function __construct(private readonly AnthropometryCalculator $calculator = new AnthropometryCalculator) {}

    /**
     * @param  array<string, mixed>  $m  typed measurement (weight_kg, height_cm, waist_cm, hip_cm, skinfolds, resistance_rz_ohm, reactance_xc_ohm, compartments...)
     * @param  array{balanced_from: float, borderline_from: float, excess_from: float}  $ecwThresholds
     * @return array<string, mixed> column values of the derived measurement (typed values included) plus the `derived` details
     */
    public function derive(array $m, BiologicalSex $sex, int $age, float $pal, array $ecwThresholds): array
    {
        $weight = (float) $m['weight_kg'];
        $height = (float) $m['height_cm'];
        $out = [];
        $details = ['age' => $age, 'pal' => $pal];

        $bmi = $this->calculator->bmi($weight, $height);
        $out['bmi'] = $bmi;

        if ($bmi !== null) {
            $details['bmi_class'] = $this->calculator->bmiClass($bmi)->value;
            $details['bmi_percentile'] = $this->calculator->bmiPercentile($bmi, $age, $sex);
        }

        $whr = $this->number($m, 'waist_cm') !== null && $this->number($m, 'hip_cm') !== null
            ? $this->calculator->whr((float) $m['waist_cm'], (float) $m['hip_cm'])
            : null;
        $out['whr'] = $whr;
        $details['whr_risk'] = $whr === null ? null : $this->calculator->whrRisk($whr, $sex)->value;

        $whtr = $this->number($m, 'waist_cm') !== null ? $this->calculator->whtr((float) $m['waist_cm'], $height) : null;
        $out['whtr'] = $whtr;
        $details['whtr_risk'] = $whtr === null ? null : $this->calculator->whtrRisk($whtr)->value;

        $skinfolds = is_array($m['skinfolds'] ?? null) ? $m['skinfolds'] : [];
        $jp3 = $this->calculator->bodyDensityJacksonPollock($skinfolds, $age, $sex, 3);
        $jp7 = $this->calculator->bodyDensityJacksonPollock($skinfolds, $age, $sex, 7);
        $dw = $this->calculator->bodyDensityDurninWomersley($skinfolds, $age, $sex);
        $out['skinfold_fat_pct_jp3'] = $jp3 === null ? null : $this->calculator->bodyFatFromDensity($jp3);
        $out['skinfold_fat_pct_jp7'] = $jp7 === null ? null : $this->calculator->bodyFatFromDensity($jp7);
        $out['skinfold_fat_pct_dw'] = $dw === null ? null : $this->calculator->bodyFatFromDensity($dw);
        $out['body_density'] = $jp7 ?? $jp3 ?? $dw;
        $skinfoldFat = $out['skinfold_fat_pct_jp7'] ?? $out['skinfold_fat_pct_jp3'] ?? $out['skinfold_fat_pct_dw'];

        $out['phase_angle_deg'] = $this->number($m, 'phase_angle_deg')
            ?? ($this->number($m, 'resistance_rz_ohm') !== null && $this->number($m, 'reactance_xc_ohm') !== null
                ? $this->calculator->phaseAngle((float) $m['resistance_rz_ohm'], (float) $m['reactance_xc_ohm'])
                : null);
        $out['phase_angle_percentile'] = $out['phase_angle_deg'] === null ? null : $this->calculator->phaseAnglePercentile((float) $out['phase_angle_deg'], $age, $sex);

        $out += $this->composition($m, $weight);
        $out += $this->water($m, $weight, $ecwThresholds);

        // Katch-McArdle needs the fat free mass: the BIA one, otherwise the one the skinfolds estimate.
        $ffm = $out['fat_free_mass_kg'] ?? ($skinfoldFat === null ? null : round($weight * (1 - $skinfoldFat / 100), 2));
        $age = max($age, 0);
        $out['bmr_mifflin_kcal'] = $this->calculator->bmrMifflinStJeor($weight, $height, $age, $sex);
        $out['bmr_harris_benedict_kcal'] = $this->calculator->bmrHarrisBenedict($weight, $height, $age, $sex);
        $out['bmr_katch_mcardle_kcal'] = $ffm === null ? null : $this->calculator->bmrKatchMcArdle((float) $ffm);

        $basis = $out['bmr_katch_mcardle_kcal'] === null ? 'mifflin_st_jeor' : 'katch_mcardle';
        $bmr = (int) ($out['bmr_katch_mcardle_kcal'] ?? $out['bmr_mifflin_kcal']);
        $out['tdee_kcal'] = $this->calculator->tdee($bmr, $pal);
        $details['tdee_basis'] = $basis;
        $details['fat_free_mass_source'] = $out['fat_free_mass_kg'] !== null ? 'bia' : ($skinfoldFat === null ? null : 'skinfolds');
        $out['derived'] = $details;

        return $out;
    }

    /**
     * @param  array<string, mixed>  $m
     * @return array<string, float|null>
     */
    private function composition(array $m, float $weight): array
    {
        $fatKg = $this->number($m, 'fat_mass_kg');
        $fatPct = $this->number($m, 'fat_mass_pct');
        $fatPct ??= $fatKg !== null && $weight > 0 ? round($fatKg / $weight * 100, 2) : null;
        $fatKg ??= $fatPct !== null ? round($weight * $fatPct / 100, 2) : null;
        $ffmKg = $this->number($m, 'fat_free_mass_kg') ?? ($fatKg !== null ? round($weight - $fatKg, 2) : null);
        $ffmPct = $this->number($m, 'fat_free_mass_pct') ?? ($ffmKg !== null && $weight > 0 ? round($ffmKg / $weight * 100, 2) : null);

        return [
            'fat_mass_kg' => $fatKg, 'fat_mass_pct' => $fatPct, 'fat_free_mass_kg' => $ffmKg, 'fat_free_mass_pct' => $ffmPct,
            'skeletal_muscle_mass_kg' => $this->number($m, 'skeletal_muscle_mass_kg'), 'bcm_kg' => $this->number($m, 'bcm_kg'),
        ];
    }

    /**
     * @param  array<string, mixed>  $m
     * @param  array{balanced_from: float, borderline_from: float, excess_from: float}  $thresholds
     * @return array<string, float|string|null>
     */
    private function water(array $m, float $weight, array $thresholds): array
    {
        $tbw = $this->number($m, 'tbw_liters');
        $ecw = $this->number($m, 'ecw_liters');
        $icw = $this->number($m, 'icw_liters');
        $tbw ??= $ecw !== null && $icw !== null ? round($ecw + $icw, 2) : null;
        $icw ??= $tbw !== null && $ecw !== null ? round($tbw - $ecw, 2) : null;
        $ecw ??= $tbw !== null && $icw !== null ? round($tbw - $icw, 2) : null;
        $ratio = $this->number($m, 'ecw_tbw_ratio') ?? ($ecw !== null && $tbw !== null ? $this->calculator->ecwTbwRatio($ecw, $tbw) : null);

        return [
            'tbw_liters' => $tbw,
            'tbw_pct' => $this->number($m, 'tbw_pct') ?? ($tbw !== null && $weight > 0 ? round($tbw / $weight * 100, 2) : null),
            'ecw_liters' => $ecw,
            'ecw_pct' => $this->number($m, 'ecw_pct') ?? ($ecw !== null && $tbw !== null && $tbw > 0 ? round($ecw / $tbw * 100, 2) : null),
            'icw_liters' => $icw,
            'icw_pct' => $this->number($m, 'icw_pct') ?? ($icw !== null && $tbw !== null && $tbw > 0 ? round($icw / $tbw * 100, 2) : null),
            'ecw_tbw_ratio' => $ratio,
            'hydration_status' => $ratio === null ? null : $this->calculator->hydrationStatus($ratio, $thresholds)->value,
        ];
    }

    /**
     * @param  array<string, mixed>  $m
     */
    private function number(array $m, string $key): ?float
    {
        return isset($m[$key]) && is_numeric($m[$key]) ? (float) $m[$key] : null;
    }
}
