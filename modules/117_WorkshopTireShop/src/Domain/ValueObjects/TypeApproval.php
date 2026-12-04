<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

/**
 * Result of the parsing of a type approval code (position 24 of the Swiss registration certificate, the Italian homologation number).
 */
final readonly class TypeApproval
{
    /**
     * @param  list<string>  $issues  codes (type_approval.*) of what is wrong
     */
    public function __construct(
        public string $raw,
        public string $normalized,
        public bool $valid,
        public ?string $kind,
        public array $issues = [],
    ) {}

    /**
     * @return array{raw: string, normalized: string, valid: bool, kind: string|null, issues: list<string>}
     */
    public function toArray(): array
    {
        return ['raw' => $this->raw, 'normalized' => $this->normalized, 'valid' => $this->valid, 'kind' => $this->kind, 'issues' => $this->issues];
    }
}
