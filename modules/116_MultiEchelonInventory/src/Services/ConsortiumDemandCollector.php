<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\MultiEchelonInventory\Models\PurchaseDraftExecution;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

/**
 * The net purchase requirements of the consenting members: the suggested purchase quantity (after the inter-branch transfers) of the latest
 * optimization of each of their warehouses, summed per item SKU. Each member is read in its own company context, so only what the member itself
 * could read is taken; what a member already turned into a purchase requisition draft is not counted again.
 */
final readonly class ConsortiumDemandCollector
{
    public function __construct(private TenantContext $tenants) {}

    /**
     * @param  list<string>  $memberTenantIds  consenting members
     * @return array<string, array{name: string|null, members: array<string, array{quantity: float, value: float}>}> per item SKU, then per member
     */
    public function collect(array $memberTenantIds): array
    {
        $demand = [];

        foreach ($memberTenantIds as $memberTenantId) {
            $tenant = Tenant::query()->find($memberTenantId);
            if ($tenant === null) {
                continue;
            }

            $rows = $this->tenants->runWithTenant($tenant, static function (): array {
                $drafted = PurchaseDraftExecution::query()->pluck('safety_stock_calculation_id')->all();

                return SafetyStockCalculation::query()
                    ->latestPerWarehouse()
                    ->where('suggested_po_qty', '>', 0)
                    ->whereNotIn('id', $drafted)
                    ->with('item:id,sku,name')
                    ->get()
                    ->map(static fn (SafetyStockCalculation $calculation): array => [
                        'sku' => (string) data_get($calculation, 'item.sku', ''),
                        'name' => $calculation->item?->name,
                        'quantity' => $calculation->suggested_po_qty,
                        'cost' => $calculation->unit_cost,
                    ])
                    ->all();
            });

            foreach ($rows as $row) {
                if ($row['sku'] === '') {
                    continue;
                }

                $demand[$row['sku']]['name'] ??= $row['name'];
                $slot = $demand[$row['sku']]['members'][$memberTenantId] ?? ['quantity' => 0.0, 'value' => 0.0];
                $slot['quantity'] += $row['quantity'];
                $slot['value'] += $row['quantity'] * $row['cost'];
                $demand[$row['sku']]['members'][$memberTenantId] = $slot;
            }
        }

        ksort($demand);

        return $demand;
    }
}
