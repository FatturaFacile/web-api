<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingDirection;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\RoundingStrategy;

/**
 * The rules of a rounding profile as the engine reads them (no persistence): strategy, direction, step, decimals and the tier rules.
 * A tier is `[from, to, strategy, step_value?, decimal_places?, direction?]`, `from` inclusive and `to` exclusive, open ended when null.
 */
final readonly class RoundingSpec
{
    /**
     * @param  list<array<string, mixed>>  $tiers
     */
    public function __construct(
        public RoundingStrategy $strategy,
        public RoundingDirection $direction = RoundingDirection::NEAREST,
        public ?string $stepValue = null,
        public int $decimalPlaces = 2,
        public array $tiers = [],
    ) {}
}
