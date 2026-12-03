<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

/**
 * Exchange rates of one entity: units of the presentation currency for one unit of the functional currency.
 */
final readonly class Rates
{
    public function __construct(
        public string $closing,
        public string $average,
        public string $historical,
        public ?string $opening = null,
    ) {}

    public static function identity(): self
    {
        return new self('1.00000000', '1.00000000', '1.00000000', '1.00000000');
    }

    public function openingOrClosing(): string
    {
        return $this->opening ?? $this->closing;
    }
}
