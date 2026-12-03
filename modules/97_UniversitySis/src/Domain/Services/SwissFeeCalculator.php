<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\FeeComponent;
use Modules\UniversitySis\Domain\ValueObjects\FeeAssessment;

/**
 * Swiss university fees: the semester fee depends on the fiscal domicile of the student (cantonal, other Swiss canton, foreign) and the administrative fee is
 * charged once a year. For a Swiss student from another canton than the host canton the intercantonal agreement on universities (CIU / FHV for the universities
 * of applied sciences) makes the canton of origin pay an annual contribution by field group: it is billed to the canton, never to the student.
 */
final class SwissFeeCalculator
{
    public const string CANTONAL = 'cantonal';

    public const string SWISS = 'swiss';

    public const string FOREIGN = 'foreign';

    /**
     * @param  array<string, mixed>  $config  The `university_sis.tuition.ch` configuration, possibly overridden by the program.
     */
    public function __construct(private readonly array $config) {}

    public function domicileCategory(string $taxDomicileCountry, ?string $cantonOfOrigin, ?string $hostCanton): string
    {
        if (strtoupper($taxDomicileCountry) !== 'CH') {
            return self::FOREIGN;
        }

        return $cantonOfOrigin !== null && $hostCanton !== null && strtoupper($cantonOfOrigin) === strtoupper($hostCanton) ? self::CANTONAL : self::SWISS;
    }

    public function assess(string $taxDomicileCountry, ?string $cantonOfOrigin, ?string $hostCanton, ?string $fieldGroup): FeeAssessment
    {
        $category = $this->domicileCategory($taxDomicileCountry, $cantonOfOrigin, $hostCanton);
        $semesters = max(1, (int) ($this->config['installments'] ?? 2));
        $semesterFee = (int) round((float) $this->config['semester_fee'][$category] * 100);
        $notes = ['domicile_'.$category];
        $ciu = 0;
        $debtor = null;

        if ($category === self::SWISS && $cantonOfOrigin !== null) {
            $group = $fieldGroup !== null && isset($this->config['ciu_rate_by_field_group'][$fieldGroup]) ? $fieldGroup : (string) $this->config['default_field_group'];
            $ciu = (int) round((float) $this->config['ciu_rate_by_field_group'][$group] * 100);
            $debtor = strtoupper($cantonOfOrigin);
            $notes[] = 'ciu_contribution_billed_to_canton';
        }

        return new FeeAssessment(
            [FeeComponent::SemesterFee->value => $semesterFee * $semesters, FeeComponent::AdminFee->value => (int) round((float) $this->config['admin_fee'] * 100)],
            ciuContributionCents: $ciu,
            ciuDebtorCanton: $debtor,
            notes: $notes,
        );
    }
}
