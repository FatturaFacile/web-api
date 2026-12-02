<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Queries;

/**
 * Asks whether a student may book an exam session: the study plan, the prerequisites, the tuition regularity and the ANVUR survey.
 */
final readonly class ValidateExamBookingEligibilityQuery
{
    public function __construct(
        public string $studentCareerId,
        public string $examSessionId,
    ) {}
}
