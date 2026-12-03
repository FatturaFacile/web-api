<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

/**
 * The pseudonymised text, the token mapping (the content of the vault: never persisted) and what was found, by kind.
 */
final readonly class RedactionResult
{
    /**
     * @param  array<string, string>  $mapping  placeholder ([IBAN_1]) => original value
     * @param  array<string, int>  $counts  PiiEntityType value => occurrences
     * @param  list<DetectedEntity>  $entities
     */
    public function __construct(
        public string $original,
        public string $redactedText,
        public array $mapping,
        public array $counts,
        public array $entities,
    ) {}

    public function entityCount(): int
    {
        return array_sum($this->counts);
    }

    public function hasEntities(): bool
    {
        return $this->entities !== [];
    }
}
