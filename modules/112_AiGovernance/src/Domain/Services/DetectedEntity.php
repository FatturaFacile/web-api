<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

use Modules\AiGovernance\Domain\Enums\PiiEntityType;

/**
 * One piece of personal data found in a text: kind, original value and byte span.
 */
final readonly class DetectedEntity
{
    public function __construct(
        public PiiEntityType $type,
        public string $value,
        public int $start,
        public int $end,
    ) {}

    public function length(): int
    {
        return $this->end - $this->start;
    }
}
