<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\ValueObjects\GradedCredit;

/**
 * Grade point averages of a career: the arithmetic mean of the grades (every exam counts once) and the mean weighted by the credits (CFU / ECTS).
 */
final class GpaCalculator
{
    /**
     * @param  list<GradedCredit>  $exams
     */
    public function arithmetic(array $exams): ?float
    {
        if ($exams === []) {
            return null;
        }

        return round(array_sum(array_map(static fn (GradedCredit $e): float => $e->grade, $exams)) / count($exams), 3);
    }

    /**
     * @param  list<GradedCredit>  $exams
     */
    public function weighted(array $exams): ?float
    {
        $credits = array_sum(array_map(static fn (GradedCredit $e): int => $e->credits, $exams));

        if ($credits <= 0) {
            return null;
        }

        return round(array_sum(array_map(static fn (GradedCredit $e): float => $e->grade * $e->credits, $exams)) / $credits, 3);
    }

    /**
     * @param  list<GradedCredit>  $exams
     */
    public function credits(array $exams): int
    {
        return (int) array_sum(array_map(static fn (GradedCredit $e): int => $e->credits, $exams));
    }
}
