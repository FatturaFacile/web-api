<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\ValueObjects;

/** The margin ladder of a job order. Percentages are on revenue (null when the revenue is zero). */
final readonly class ThreeLevelMargins
{
    /**
     * @param  numeric-string  $directCosts
     * @param  numeric-string  $firstMargin  revenue - direct costs (contribution margin)
     * @param  numeric-string  $secondMargin  first margin - indirect labour - industrial overhead (industrial margin)
     * @param  numeric-string  $thirdMargin  second margin - general and administrative overhead (net job margin)
     * @param  numeric-string|null  $firstMarginPct
     * @param  numeric-string|null  $secondMarginPct
     * @param  numeric-string|null  $thirdMarginPct
     */
    public function __construct(
        public JobMarginFigures $figures,
        public string $directCosts,
        public string $firstMargin,
        public string $secondMargin,
        public string $thirdMargin,
        public ?string $firstMarginPct,
        public ?string $secondMarginPct,
        public ?string $thirdMarginPct,
    ) {}
}
