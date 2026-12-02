<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\ValueObjects;

/**
 * Configuration of the graduation base score of a degree program: the credits of the worst grades that are dropped, the bonus for finishing within the
 * regular duration, the bonus for the honours earned in exams, the weight of the thesis (Swiss scale), the rounding step of the Swiss final grade and the
 * highest bonus the commission may award.
 */
final readonly class GraduationFormula
{
    public function __construct(
        public int $worstCfuDrop = 0,
        public float $inCourseBonus = 2.0,
        public float $honorsBonusPerLaude = 0.2,
        public float $honorsBonusCap = 2.0,
        public float $thesisWeightCh = 0.0,
        public float $chRoundingStep = 0.25,
        public float $maxCommissionBonus = 8.0,
    ) {}

    /**
     * @param  array<string, mixed>|null  $overrides
     * @param  array<string, mixed>  $defaults
     */
    public static function fromArray(?array $overrides, array $defaults = []): self
    {
        $values = array_merge($defaults, $overrides ?? []);

        return new self(
            worstCfuDrop: max(0, (int) ($values['worst_cfu_drop'] ?? 0)),
            inCourseBonus: max(0.0, (float) ($values['in_course_bonus'] ?? 2.0)),
            honorsBonusPerLaude: max(0.0, (float) ($values['honors_bonus_per_laude'] ?? 0.2)),
            honorsBonusCap: max(0.0, (float) ($values['honors_bonus_cap'] ?? 2.0)),
            thesisWeightCh: min(1.0, max(0.0, (float) ($values['thesis_weight_ch'] ?? 0.0))),
            chRoundingStep: max(0.01, (float) ($values['ch_rounding_step'] ?? 0.25)),
            maxCommissionBonus: max(0.0, (float) ($values['max_commission_bonus'] ?? 8.0)),
        );
    }
}
