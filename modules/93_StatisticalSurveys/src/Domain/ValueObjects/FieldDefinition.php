<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\ValueObjects;

use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\FieldUnit;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * One cell of an official questionnaire. A mapped field is extracted from operational data through its (overridable) mapping rule; a derived field is
 * computed from other fields of the same survey: either a signed sum of fields or a ratio of two fields.
 */
final readonly class FieldDefinition
{
    /**
     * @param  array<string, mixed>  $criteria  default source filter of the system mapping rule
     * @param  array{type: 'sum', terms: array<string, int>}|array{type: 'ratio', numerator: string, denominator: string, factor: float}|null  $formula
     */
    public function __construct(
        public string $section,
        public string $field,
        public FieldUnit $unit,
        public RoundingRule $rounding,
        public ?SourceDomain $domain = null,
        public array $criteria = [],
        public AggregationMethod $aggregation = AggregationMethod::NET_BALANCE,
        public int $sign = 1,
        public ?array $formula = null,
    ) {}

    public function isDerived(): bool
    {
        return $this->formula !== null;
    }

    public function labelKey(): string
    {
        return 'STATSURVEY.FIELD.'.$this->field;
    }
}
