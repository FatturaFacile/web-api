<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;

/**
 * The purchase cost of a product with its currency: the unit price of the latest purchase order that was actually placed (draft and cancelled
 * orders do not count) in the currency of that order, falling back to the standard cost of the product (kept in the currency of the company).
 */
final class PurchaseCostResolver
{
    /** Orders that never reached the supplier. */
    private const array UNPLACED_STATUSES = ['draft', 'cancelled', 'rejected'];

    /**
     * @return array{cost: string, currency: string, basis: string}|null null when the product has no cost at all
     */
    public function resolve(Product $product, PegSourceType $basis = PegSourceType::LAST_PURCHASE_COST): ?array
    {
        if ($basis !== PegSourceType::STANDARD_COST) {
            $last = $this->lastPurchase((string) $product->id);

            if ($last !== null) {
                return $last;
            }
        }

        $standard = Decimal::of((string) ($product->cost_price ?? '0'), 4);

        if (! Decimal::isPositive($standard)) {
            return null;
        }

        return ['cost' => $standard, 'currency' => $this->companyCurrency($product->tenant_id === null ? null : (string) $product->tenant_id), 'basis' => PegSourceType::STANDARD_COST->value];
    }

    /**
     * @return array{cost: string, currency: string, basis: string}|null
     */
    private function lastPurchase(string $productId): ?array
    {
        $row = DB::table('purchase_order_items as item')
            ->join('purchase_orders as po', 'po.id', '=', 'item.purchase_order_id')
            ->where('item.product_id', $productId)
            ->where('item.unit_price', '>', 0)
            ->whereNull('po.deleted_at')
            ->whereNotIn('po.status', self::UNPLACED_STATUSES)
            ->when(app(TenantContext::class)->getTenantId(), static fn ($query, $tenantId) => $query->where('po.tenant_id', $tenantId))
            ->orderByDesc('po.date')
            ->orderByDesc('item.created_at')
            ->first(['item.unit_price', 'po.currency']);

        if ($row === null) {
            return null;
        }

        return ['cost' => Decimal::of((string) $row->unit_price, 4), 'currency' => strtoupper((string) $row->currency), 'basis' => PegSourceType::LAST_PURCHASE_COST->value];
    }

    private function companyCurrency(?string $tenantId): string
    {
        $tenantId ??= app(TenantContext::class)->getTenantId();
        $currency = $tenantId === null ? null : Tenant::query()->whereKey($tenantId)->value('default_currency');

        return strtoupper((string) ($currency ?: 'EUR'));
    }
}
