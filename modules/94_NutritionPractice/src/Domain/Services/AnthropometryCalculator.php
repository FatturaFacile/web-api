<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Services;

use DateTimeImmutable;
use Modules\NutritionPractice\Domain\Enums\BiologicalSex;
use Modules\NutritionPractice\Domain\Enums\BmiClass;
use Modules\NutritionPractice\Domain\Enums\HydrationStatus;
use Modules\NutritionPractice\Domain\Enums\RiskLevel;

/**
 * Pure anthropometric and metabolic equations: BMI with the WHO classes, waist ratios with sex specific risk thresholds, body density and body fat from
 * skinfolds (Jackson-Pollock 3 and 7 sites, Durnin-Womersley, Siri), resting metabolic rate (Mifflin-St Jeor, Harris-Benedict revised by Roza and Shizgal,
 * Katch-McArdle), total daily energy expenditure, and the bioelectrical impedance readings (phase angle, ECW/TBW balance, reference percentiles).
 * The reference ranges are population approximations used as a screening aid; they never replace the clinical judgement of the practitioner.
 */
final class AnthropometryCalculator
{
    /** Phase angle (degrees) reference mean and standard deviation of healthy adults by sex and age band (50 kHz single frequency BIA, reference values). */
    private const array PHASE_ANGLE_REFERENCE = [
        'male' => [[29, 7.9, 0.9], [39, 7.7, 0.9], [49, 7.4, 0.9], [59, 7.0, 0.9], [69, 6.5, 0.9], [200, 6.0, 0.9]],
        'female' => [[29, 7.0, 0.8], [39, 6.8, 0.8], [49, 6.6, 0.8], [59, 6.3, 0.8], [69, 5.9, 0.8], [200, 5.4, 0.8]],
    ];

    /** Adult BMI reference mean and standard deviation by sex (screening approximation of the adult population). */
    private const array BMI_REFERENCE = ['male' => [26.5, 4.3], 'female' => [25.5, 5.2]];

    /** Durnin-Womersley constants [upper age, c, m] of the body density BD = c - m * log10(sum of four skinfolds). */
    private const array DURNIN_WOMERSLEY = [
        'male' => [[19, 1.1620, 0.0630], [29, 1.1631, 0.0632], [39, 1.1422, 0.0544], [49, 1.1620, 0.0700], [200, 1.1715, 0.0779]],
        'female' => [[19, 1.1549, 0.0678], [29, 1.1599, 0.0717], [39, 1.1423, 0.0632], [49, 1.1333, 0.0612], [200, 1.1339, 0.0645]],
    ];

    public function bmi(float $weightKg, float $heightCm): ?float
    {
        if ($weightKg <= 0 || $heightCm <= 0) {
            return null;
        }

        $meters = $heightCm / 100;

        return round($weightKg / ($meters * $meters), 2);
    }

    public function bmiClass(float $bmi): BmiClass
    {
        return match (true) {
            $bmi < 18.5 => BmiClass::UNDERWEIGHT,
            $bmi < 25.0 => BmiClass::NORMAL,
            $bmi < 30.0 => BmiClass::OVERWEIGHT,
            $bmi < 35.0 => BmiClass::OBESE_I,
            $bmi < 40.0 => BmiClass::OBESE_II,
            default => BmiClass::OBESE_III,
        };
    }

    public function whr(float $waistCm, float $hipCm): ?float
    {
        return $waistCm > 0 && $hipCm > 0 ? round($waistCm / $hipCm, 3) : null;
    }

    /**
     * WHO abdominal obesity cut-offs: men 0.90 and 1.00, women 0.80 and 0.85.
     */
    public function whrRisk(float $whr, BiologicalSex $sex): RiskLevel
    {
        [$moderate, $high] = $sex === BiologicalSex::MALE ? [0.90, 1.00] : [0.80, 0.85];

        return match (true) {
            $whr >= $high => RiskLevel::HIGH,
            $whr >= $moderate => RiskLevel::MODERATE,
            default => RiskLevel::LOW,
        };
    }

    public function whtr(float $waistCm, float $heightCm): ?float
    {
        return $waistCm > 0 && $heightCm > 0 ? round($waistCm / $heightCm, 3) : null;
    }

    /**
     * Waist-to-height ratio: below 0.5 low risk, from 0.5 moderate, from 0.6 high (the same cut-offs for both sexes).
     */
    public function whtrRisk(float $whtr): RiskLevel
    {
        return match (true) {
            $whtr >= 0.6 => RiskLevel::HIGH,
            $whtr >= 0.5 => RiskLevel::MODERATE,
            default => RiskLevel::LOW,
        };
    }

    public function bmrMifflinStJeor(float $weightKg, float $heightCm, int $age, BiologicalSex $sex): int
    {
        return (int) round(10 * $weightKg + 6.25 * $heightCm - 5 * $age + ($sex === BiologicalSex::MALE ? 5 : -161));
    }

    /**
     * Harris-Benedict equation revised by Roza and Shizgal (1984).
     */
    public function bmrHarrisBenedict(float $weightKg, float $heightCm, int $age, BiologicalSex $sex): int
    {
        $value = $sex === BiologicalSex::MALE
            ? 88.362 + 13.397 * $weightKg + 4.799 * $heightCm - 5.677 * $age
            : 447.593 + 9.247 * $weightKg + 3.098 * $heightCm - 4.330 * $age;

        return (int) round($value);
    }

    /**
     * Katch-McArdle: resting rate from the fat free mass, so it needs the body composition.
     */
    public function bmrKatchMcArdle(float $fatFreeMassKg): int
    {
        return (int) round(370 + 21.6 * $fatFreeMassKg);
    }

    public function tdee(int $bmr, float $pal): int
    {
        return (int) round($bmr * $pal);
    }

    /**
     * Body density by Jackson-Pollock. Three sites: chest, abdominal and thigh for men; triceps, suprailiac and thigh for women. Seven sites: chest,
     * midaxillary, triceps, subscapular, abdominal, suprailiac and thigh.
     *
     * @param  array<string, float|int|string|null>  $skinfolds  millimetres by site
     */
    public function bodyDensityJacksonPollock(array $skinfolds, int $age, BiologicalSex $sex, int $sites): ?float
    {
        $keys = match ($sites) {
            3 => $sex === BiologicalSex::MALE ? ['chest', 'abdominal', 'thigh'] : ['triceps', 'suprailiac', 'thigh'],
            7 => ['chest', 'midaxillary', 'triceps', 'subscapular', 'abdominal', 'suprailiac', 'thigh'],
            default => [],
        };

        $sum = $this->sum($skinfolds, $keys);

        if ($sum === null) {
            return null;
        }

        $male = $sex === BiologicalSex::MALE;
        $density = match ($sites) {
            3 => $male
                ? 1.10938 - 0.0008267 * $sum + 0.0000016 * $sum ** 2 - 0.0002574 * $age
                : 1.0994921 - 0.0009929 * $sum + 0.0000023 * $sum ** 2 - 0.0001392 * $age,
            default => $male
                ? 1.112 - 0.00043499 * $sum + 0.00000055 * $sum ** 2 - 0.00028826 * $age
                : 1.097 - 0.00046971 * $sum + 0.00000056 * $sum ** 2 - 0.00012828 * $age,
        };

        return round($density, 4);
    }

    /**
     * Body density by Durnin-Womersley from the biceps, triceps, subscapular and suprailiac skinfolds.
     *
     * @param  array<string, float|int|string|null>  $skinfolds
     */
    public function bodyDensityDurninWomersley(array $skinfolds, int $age, BiologicalSex $sex): ?float
    {
        $sum = $this->sum($skinfolds, ['biceps', 'triceps', 'subscapular', 'suprailiac']);

        if ($sum === null) {
            return null;
        }

        foreach (self::DURNIN_WOMERSLEY[$sex->value] as [$upper, $c, $m]) {
            if ($age <= $upper) {
                return round($c - $m * log10($sum), 4);
            }
        }

        return null;
    }

    /**
     * Siri equation: body fat percentage from the body density.
     */
    public function bodyFatFromDensity(float $density): ?float
    {
        if ($density <= 0) {
            return null;
        }

        return round(max(0.0, min(100.0, 495 / $density - 450)), 2);
    }

    /**
     * Phase angle in degrees from the resistance and the reactance of the body: arctan(Xc / R).
     */
    public function phaseAngle(float $resistanceOhm, float $reactanceOhm): ?float
    {
        return $resistanceOhm > 0 && $reactanceOhm > 0 ? round(rad2deg(atan($reactanceOhm / $resistanceOhm)), 2) : null;
    }

    /**
     * Percentile (0-100) of a phase angle against the healthy adult reference of the same sex and age band.
     */
    public function phaseAnglePercentile(float $phaseAngle, int $age, BiologicalSex $sex): float
    {
        $band = self::PHASE_ANGLE_REFERENCE[$sex->value][count(self::PHASE_ANGLE_REFERENCE[$sex->value]) - 1];

        foreach (self::PHASE_ANGLE_REFERENCE[$sex->value] as $candidate) {
            if ($age <= $candidate[0]) {
                $band = $candidate;
                break;
            }
        }

        return $this->percentile(($phaseAngle - $band[1]) / $band[2]);
    }

    /**
     * Adult BMI percentile against a population reference; null for under 18 (the paediatric growth charts are not part of this engine).
     */
    public function bmiPercentile(float $bmi, int $age, BiologicalSex $sex): ?float
    {
        if ($age < 18) {
            return null;
        }

        [$mean, $deviation] = self::BMI_REFERENCE[$sex->value];

        return $this->percentile(($bmi - $mean) / $deviation);
    }

    public function ecwTbwRatio(float $ecw, float $tbw): ?float
    {
        return $tbw > 0 && $ecw >= 0 ? round($ecw / $tbw, 3) : null;
    }

    /**
     * @param  array{balanced_from: float, borderline_from: float, excess_from: float}  $thresholds
     */
    public function hydrationStatus(float $ratio, array $thresholds): HydrationStatus
    {
        return match (true) {
            $ratio > $thresholds['excess_from'] => HydrationStatus::EXCESS,
            $ratio > $thresholds['borderline_from'] => HydrationStatus::BORDERLINE,
            $ratio < $thresholds['balanced_from'] => HydrationStatus::LOW,
            default => HydrationStatus::BALANCED,
        };
    }

    public function ageOn(string $birthDate, string $on): int
    {
        $birth = new DateTimeImmutable($birthDate);
        $date = new DateTimeImmutable($on);

        return max(0, (int) $birth->diff($date)->y);
    }

    /**
     * @param  array<string, float|int|string|null>  $skinfolds
     * @param  list<string>  $keys
     */
    private function sum(array $skinfolds, array $keys): ?float
    {
        if ($keys === []) {
            return null;
        }

        $sum = 0.0;

        foreach ($keys as $key) {
            $value = $skinfolds[$key] ?? null;

            if (! is_numeric($value) || (float) $value <= 0) {
                return null;
            }

            $sum += (float) $value;
        }

        return $sum;
    }

    /**
     * Standard normal cumulative distribution (Abramowitz-Stegun 7.1.26 error function approximation), as a percentile with one decimal.
     */
    private function percentile(float $z): float
    {
        $x = abs($z) / sqrt(2);
        $t = 1 / (1 + 0.3275911 * $x);
        $erf = 1 - (((((1.061405429 * $t - 1.453152027) * $t) + 1.421413741) * $t - 0.284496736) * $t + 0.254829592) * $t * exp(-$x * $x);
        $cdf = 0.5 * (1 + ($z >= 0 ? $erf : -$erf));

        return round(max(0.0, min(1.0, $cdf)) * 100, 1);
    }
}
