<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services;

use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * The mapping rule that applies to a field: the company rule, else the system default rule, else the default of the survey catalog.
 */
final readonly class ResolvedRule
{
    /**
     * @param  array<string, mixed>  $criteria
     */
    public function __construct(
        public ?string $id,
        public SourceDomain $domain,
        public array $criteria,
        public AggregationMethod $aggregation,
        public RoundingRule $rounding,
        public int $sign,
        public string $origin,
    ) {}
}
