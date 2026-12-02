<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\Inventory\DTOs\ShelfLifeRequirement;
use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use Modules\Inventory\Enums\ShelfLifeReferenceDate;
use Modules\Inventory\Models\CustomerShelfLifeRule;
use Modules\Inventory\Models\StockItem;

/**
 * Finds the minimum residual shelf life that applies to an item sold to a customer through a channel. Precedence:
 * customer + item, customer + category, customer, channel + item, channel + category, channel (ties broken by the
 * rule's `priority`, highest first), then the item's own defaults.
 */
final class ShelfLifeRuleResolver
{
    public function resolve(StockItem $item, ?string $customerId, ?string $salesChannel): ShelfLifeRequirement
    {
        $rule = $this->matchingRule($item, $customerId, $salesChannel);

        if ($rule !== null) {
            return new ShelfLifeRequirement(
                minResidualDays: $rule->min_residual_days,
                minResidualPercent: $rule->min_residual_percent === null ? null : (float) $rule->min_residual_percent,
                enforcement: $rule->enforcement(),
                referenceDateType: $rule->referenceDateType(),
                source: 'rule',
                ruleId: (string) $rule->id,
            );
        }

        $days = $item->min_remaining_shelf_life_days;
        $percent = $item->default_min_residual_percent === null ? null : (float) $item->default_min_residual_percent;

        if (($days === null || $days <= 0) && $percent === null) {
            return ShelfLifeRequirement::none();
        }

        return new ShelfLifeRequirement(
            minResidualDays: $days !== null && $days > 0 ? $days : null,
            minResidualPercent: $percent,
            enforcement: ShelfLifeEnforcementMode::WarnWithOverride,
            referenceDateType: ShelfLifeReferenceDate::ShipmentDate,
            source: 'item_default',
        );
    }

    /**
     * The first day a lot must still be good on to satisfy the requirement, or null when it cannot be expressed as a
     * date. A percentage is converted through the item's total shelf life, so it is exact only for lots that really
     * have that life; the pick check measures every lot on its own production date.
     */
    public function expiryFloor(ShelfLifeRequirement $requirement, StockItem $item, CarbonInterface $referenceDate): ?string
    {
        $days = $requirement->minResidualDays ?? 0;

        if ($requirement->minResidualPercent !== null && $item->shelf_life_days !== null && $item->shelf_life_days > 0) {
            $days = max($days, (int) ceil($requirement->minResidualPercent * $item->shelf_life_days / 100));
        }

        if ($days <= 0) {
            return null;
        }

        return CarbonImmutable::parse($referenceDate->toDateString())->addDays($days)->toDateString();
    }

    private function matchingRule(StockItem $item, ?string $customerId, ?string $salesChannel): ?CustomerShelfLifeRule
    {
        if ($customerId === null && $salesChannel === null) {
            return null;
        }

        $rules = CustomerShelfLifeRule::query()
            ->where('is_active', true)
            ->where(function ($scope) use ($customerId, $salesChannel): void {
                if ($customerId !== null) {
                    $scope->orWhere('customer_id', $customerId);
                }

                if ($salesChannel !== null) {
                    $scope->orWhere(function ($channel) use ($salesChannel): void {
                        $channel->whereNull('customer_id')->where('sales_channel', $salesChannel);
                    });
                }
            })
            ->where(function ($product) use ($item): void {
                $product->where(function ($any): void {
                    $any->whereNull('stock_item_id')->whereNull('stock_item_category_id');
                })->orWhere('stock_item_id', $item->id);

                $product->orWhere(function ($category) use ($item): void {
                    $category->whereNull('stock_item_id')->where('stock_item_category_id', $item->category_id);
                });
            })
            ->get();

        return $rules
            ->sort(static fn (CustomerShelfLifeRule $a, CustomerShelfLifeRule $b): int => [$a->tier(), -$a->priority, (string) $a->id] <=> [$b->tier(), -$b->priority, (string) $b->id])
            ->first();
    }
}
