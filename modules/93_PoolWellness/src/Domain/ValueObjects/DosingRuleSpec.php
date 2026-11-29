<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\ValueObjects;

use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\DosingTarget;

/**
 * A dosing rule as the pure dosing engine sees it (loaded from the global or company rows by the application layer).
 */
final readonly class DosingRuleSpec
{
    public function __construct(
        public ?string $ruleId,
        public string $chemicalCode,
        public ?string $productId,
        public ?string $productName,
        public DosingTarget $target,
        public CalculationMode $mode,
        public float $amountPerM3,
        public float $perDelta,
        public string $unit,
        public float $concentrationPercent,
        public int $priority = 100,
    ) {}
}
