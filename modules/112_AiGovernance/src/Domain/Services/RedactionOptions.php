<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;

/**
 * What the detector looks for: the mode, the detectors the tenant switched off, its own patterns and its dictionary of names.
 */
final readonly class RedactionOptions
{
    /**
     * @param  list<string>  $disabledTypes  PiiEntityType values switched off by the tenant policy
     * @param  array<string, list<string>>  $customPatterns  PiiEntityType value => PCRE patterns (with delimiters) of the tenant
     * @param  list<string>  $persons  known person names (any order)
     * @param  list<string>  $organizations  known company names
     */
    public function __construct(
        public RedactionMode $mode = RedactionMode::STRICT,
        public array $disabledTypes = [],
        public array $customPatterns = [],
        public array $persons = [],
        public array $organizations = [],
    ) {}

    public function detects(PiiEntityType $type): bool
    {
        if (in_array($type->value, $this->disabledTypes, true)) {
            return false;
        }

        return $this->mode !== RedactionMode::BALANCED || $type->isRedactedWhenBalanced();
    }

    public function withMode(RedactionMode $mode): self
    {
        return new self($mode, $this->disabledTypes, $this->customPatterns, $this->persons, $this->organizations);
    }
}
