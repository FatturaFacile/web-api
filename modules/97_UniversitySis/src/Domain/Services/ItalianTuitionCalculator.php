<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\FeeComponent;
use Modules\UniversitySis\Domain\ValueObjects\FeeAssessment;

/**
 * Italian university fees by ISEE-U (INPS equivalent economic situation for university benefits). Student No-Tax Area: up to the ISEE-U threshold the
 * contribution is waived, provided the student earned the required CFU by 10 August (none in the first year, 10 in the second, 25 afterwards); above the
 * threshold the contribution rises linearly from the minimum to the maximum at the progressive ceiling (a missing ISEE-U pays the maximum); a student who earned
 * enough CFU by 10 August gets the merit reduction; a regional right to study (DSU) scholarship holder is exempt from the contribution and the regional tax.
 * The regional tax and the stamp duty are always due (the stamp duty also to scholarship holders).
 */
final class ItalianTuitionCalculator
{
    /**
     * @param  array<string, mixed>  $config  The `university_sis.tuition.it` configuration, possibly overridden by the program.
     */
    public function __construct(private readonly array $config) {}

    public function assess(?float $iseeU, int $studyYear, ?int $meritCfuByAugust10, bool $dsuScholarship): FeeAssessment
    {
        $notes = [];
        $regional = $this->cents('regional_tax');
        $stamp = $this->cents('stamp_duty');

        if ($dsuScholarship) {
            return new FeeAssessment([FeeComponent::Tuition->value => 0, FeeComponent::RegionalTax->value => 0, FeeComponent::StampDuty->value => $stamp], dsuExempt: true, notes: ['dsu_scholarship_exempt']);
        }

        $threshold = (float) $this->config['no_tax_threshold'];
        $noTax = false;
        $reduction = 0;

        if ($iseeU === null) {
            $tuition = $this->cents('max_tuition');
            $notes[] = 'isee_missing_maximum_applied';
        } elseif ($iseeU <= $threshold) {
            if ($this->meritMet($studyYear, $meritCfuByAugust10)) {
                $tuition = 0;
                $noTax = true;
                $notes[] = 'no_tax_area';
            } else {
                $tuition = $this->cents('min_tuition');
                $notes[] = 'no_tax_area_merit_not_met';
            }
        } else {
            $tuition = $this->progressive($iseeU);
            $notes[] = 'progressive_bracket';
        }

        if ($tuition > 0 && $studyYear >= 2 && $meritCfuByAugust10 !== null && $meritCfuByAugust10 >= (int) $this->config['merit_reduction_cfu']) {
            $reduction = (int) round($tuition * (float) $this->config['merit_reduction_rate']);
            $tuition -= $reduction;
            $notes[] = 'merit_reduction';
        }

        return new FeeAssessment(
            [FeeComponent::Tuition->value => $tuition, FeeComponent::RegionalTax->value => $regional, FeeComponent::StampDuty->value => $stamp],
            noTaxAreaApplied: $noTax,
            meritReductionCents: $reduction,
            notes: $notes,
        );
    }

    private function meritMet(int $studyYear, ?int $cfu): bool
    {
        if ($studyYear <= 1) {
            return true;
        }

        $required = $studyYear === 2 ? (int) $this->config['merit_cfu_year_2'] : (int) $this->config['merit_cfu_year_3_plus'];

        return $cfu !== null && $cfu >= $required;
    }

    private function progressive(float $iseeU): int
    {
        $min = (float) $this->config['min_tuition'];
        $max = (float) $this->config['max_tuition'];
        $threshold = (float) $this->config['no_tax_threshold'];
        $ceiling = max($threshold + 1, (float) $this->config['progressive_ceiling']);
        $ratio = min(1.0, max(0.0, ($iseeU - $threshold) / ($ceiling - $threshold)));
        $step = max(1, (int) $this->config['rounding']);

        return (int) (round(($min + ($max - $min) * $ratio) / $step) * $step * 100);
    }

    private function cents(string $key): int
    {
        return (int) round((float) $this->config[$key] * 100);
    }
}
