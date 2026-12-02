<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\ValueObjects;

/**
 * A passed exam as the grade point average sees it: the credits, the numeric grade (30 for an Italian 30L) and whether the honours were awarded.
 */
final readonly class GradedCredit
{
    public function __construct(
        public int $credits,
        public float $grade,
        public bool $laude = false,
    ) {}
}
