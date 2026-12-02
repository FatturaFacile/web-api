<?php

declare(strict_types=1);

namespace Modules\Inventory\DTOs;

use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use Modules\Inventory\Enums\ShelfLifeReferenceDate;

/**
 * The minimum residual shelf life that applies to one customer / channel / item combination. `source` is `rule` when
 * a customer or channel agreement matched, `item_default` when only the item's defaults apply and `none` otherwise.
 */
final readonly class ShelfLifeRequirement
{
    public function __construct(
        public ?int $minResidualDays,
        public ?float $minResidualPercent,
        public ShelfLifeEnforcementMode $enforcement,
        public ShelfLifeReferenceDate $referenceDateType,
        public string $source,
        public ?string $ruleId = null,
    ) {}

    public static function none(): self
    {
        return new self(null, null, ShelfLifeEnforcementMode::WarnWithOverride, ShelfLifeReferenceDate::ShipmentDate, 'none');
    }

    public function isDefined(): bool
    {
        return $this->minResidualDays !== null || $this->minResidualPercent !== null;
    }

    /**
     * @return array{source: string, rule_id: ?string, min_residual_days: ?int, min_residual_percent: ?float, enforcement_mode: string, reference_date_type: string}
     */
    public function toArray(): array
    {
        return [
            'source' => $this->source,
            'rule_id' => $this->ruleId,
            'min_residual_days' => $this->minResidualDays,
            'min_residual_percent' => $this->minResidualPercent,
            'enforcement_mode' => $this->enforcement->value,
            'reference_date_type' => $this->referenceDateType->value,
        ];
    }
}
