<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\ValueObjects;

use Modules\MasterDataManagement\Domain\Enums\MatchReason;

/**
 * Outcome of comparing an incoming partner with a stored one: the weighted score (0 to 100) and the reasons that produced it.
 */
final readonly class ScoredMatch
{
    /**
     * @param  list<MatchReason>  $reasons
     */
    public function __construct(
        public float $similarityScorePercentage,
        public array $reasons,
        public float $nameSimilarity = 0.0,
    ) {}

    /**
     * @return list<string>
     */
    public function reasonValues(): array
    {
        return array_map(static fn (MatchReason $reason): string => $reason->value, $this->reasons);
    }
}
