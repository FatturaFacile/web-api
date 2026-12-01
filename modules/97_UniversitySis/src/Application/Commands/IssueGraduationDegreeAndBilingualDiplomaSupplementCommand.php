<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Issues the degree of a scheduled graduation: the commission grade, the graduated status of the career, the bilingual Diploma Supplement and the Open Badge.
 */
final readonly class IssueGraduationDegreeAndBilingualDiplomaSupplementCommand
{
    public function __construct(
        public string $thesisGraduationId,
        public CarbonImmutable $graduationDate,
        public float $commissionBonusPoints,
        public bool $commissionLaude,
        public string $primaryLanguage,
        public ?string $virtualStampDutyAuth = null,
        public ?float $thesisGrade = null,
    ) {}
}
