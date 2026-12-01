<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\GradeScale;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;

/**
 * Grading rules of the two scales: Italian 18-30 with honours (30L) and the failing marks below 18, Swiss 1.0-6.0 in steps of 0.25 (or 0.5) with 4.0 as pass
 * mark. Knows how a grade is validated, whether it passes, the number it counts for in the averages (30L counts 30) and how it is printed.
 */
final readonly class GradePolicy
{
    public function __construct(
        private int $itMinPass = 18,
        private int $itMax = 30,
        private float $chMin = 1.0,
        private float $chMax = 6.0,
        private float $chPass = 4.0,
        private float $chStep = 0.25,
    ) {}

    /**
     * @param  array<string, mixed>  $grading  The `university_sis.grading` configuration.
     */
    public static function fromConfig(array $grading): self
    {
        return new self(
            itMinPass: (int) ($grading['it']['min_pass'] ?? 18),
            itMax: (int) ($grading['it']['max'] ?? 30),
            chMin: (float) ($grading['ch']['min'] ?? 1.0),
            chMax: (float) ($grading['ch']['max'] ?? 6.0),
            chPass: (float) ($grading['ch']['pass'] ?? 4.0),
            chStep: (float) ($grading['ch']['step'] ?? 0.25),
        );
    }

    /**
     * Rejects a grade that does not exist on the scale (out of range, wrong step, honours on a mark other than the maximum).
     *
     * @throws UniversitySisException
     */
    public function assertValid(GradeScale $scale, float $grade, bool $laude): void
    {
        $valid = match ($scale) {
            GradeScale::It30110 => $grade >= 0 && $grade <= $this->itMax && abs($grade - round($grade)) < 1e-9 && (! $laude || (int) round($grade) === $this->itMax),
            GradeScale::Ch16 => $grade >= $this->chMin && $grade <= $this->chMax && $this->onStep($grade) && ! $laude,
        };

        if (! $valid) {
            throw UniversitySisException::because('invalid_grade', ['grade' => $grade, 'scale' => $scale->value]);
        }
    }

    public function passes(GradeScale $scale, float $grade): bool
    {
        return match ($scale) {
            GradeScale::It30110 => $grade >= $this->itMinPass,
            GradeScale::Ch16 => $grade >= $this->chPass,
        };
    }

    /**
     * The number the grade counts for in the averages: the honours count as the maximum mark.
     */
    public function numeric(GradeScale $scale, float $grade): float
    {
        return $scale === GradeScale::It30110 ? (float) round($grade) : round($grade, 2);
    }

    public function display(GradeScale $scale, float $grade, bool $laude = false): string
    {
        if ($scale === GradeScale::It30110) {
            return (string) (int) round($grade).($laude ? 'L' : '');
        }

        $text = rtrim(rtrim(number_format($grade, 2, '.', ''), '0'), '.');

        return str_contains($text, '.') ? $text : $text.'.0';
    }

    public function passMark(GradeScale $scale): float
    {
        return $scale === GradeScale::It30110 ? (float) $this->itMinPass : $this->chPass;
    }

    public function maxMark(GradeScale $scale): float
    {
        return $scale === GradeScale::It30110 ? (float) $this->itMax : $this->chMax;
    }

    private function onStep(float $grade): bool
    {
        $steps = ($grade - $this->chMin) / $this->chStep;

        return abs($steps - round($steps)) < 1e-9;
    }
}
