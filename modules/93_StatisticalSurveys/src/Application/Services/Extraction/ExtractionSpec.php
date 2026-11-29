<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use DateTimeImmutable;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;

/**
 * Everything an extractor needs to read one value: the tenant, the data window, the mapping filter and the aggregation. It is persisted in the lineage of
 * the field so that the drill-down rebuilds exactly the same query.
 */
final readonly class ExtractionSpec
{
    /**
     * @param  array<string, mixed>  $criteria
     */
    public function __construct(
        public string $tenantId,
        public string $homeCountry,
        public SourceDomain $domain,
        public DateTimeImmutable $from,
        public DateTimeImmutable $to,
        public array $criteria,
        public AggregationMethod $aggregation,
        public int $sign,
    ) {}

    /**
     * @param  array<string, mixed>  $lineage
     */
    public static function fromLineage(array $lineage, string $tenantId, string $homeCountry): self
    {
        return new self(
            $tenantId,
            $homeCountry,
            SourceDomain::from((string) $lineage['domain']),
            new DateTimeImmutable((string) $lineage['from']),
            new DateTimeImmutable((string) $lineage['to']),
            (array) ($lineage['criteria'] ?? []),
            AggregationMethod::from((string) $lineage['aggregation']),
            (int) ($lineage['sign'] ?? 1),
        );
    }

    public function criterion(string $key, mixed $default = null): mixed
    {
        return $this->criteria[$key] ?? $default;
    }

    public function metric(): string
    {
        return (string) ($this->criteria['metric'] ?? '');
    }

    public function fromDate(): string
    {
        return $this->from->format('Y-m-d');
    }

    public function toDate(): string
    {
        return $this->to->format('Y-m-d');
    }

    /**
     * Calendar months touched by the window.
     */
    public function months(): int
    {
        return ((int) $this->to->format('Y') - (int) $this->from->format('Y')) * 12 + (int) $this->to->format('n') - (int) $this->from->format('n') + 1;
    }

    public function days(): int
    {
        return (int) $this->from->diff($this->to)->days + 1;
    }
}
