<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Queries;

use Modules\MasterDataManagement\Domain\Enums\RegistryQueryType;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;

/**
 * Ranked registry results plus the registries that could not be reached (the user still gets the answers of the others).
 */
final readonly class RegistryLookupOutcome
{
    /**
     * @param  list<BusinessRegistryLookupResult>  $results
     * @param  list<array{registry: string, reason: string}>  $warnings  reason is `unavailable` or `circuit_open`
     */
    public function __construct(
        public RegistryQueryType $queryType,
        public string $normalizedTerm,
        public array $results,
        public array $warnings = [],
        public bool $fromCache = false,
    ) {}

    public function asCached(): self
    {
        return new self($this->queryType, $this->normalizedTerm, $this->results, $this->warnings, true);
    }
}
