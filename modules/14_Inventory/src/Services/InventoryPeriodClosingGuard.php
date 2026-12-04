<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use DateTimeInterface;
use Illuminate\Support\Carbon;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Models\Warehouse;

/**
 * Keeps closed inventory periods closed. Once a warehouse is closed through a period end, nothing may be dated on or
 * before that day: no stock movement of the warehouse (so no backdated receipt, issue or adjustment) and, tenant wide,
 * no valuation change (landed cost, valuation method change), because they would change a valuation that was already
 * frozen and reconciled with the general ledger. Reopening the period lifts the block.
 */
final class InventoryPeriodClosingGuard
{
    /**
     * @throws StockRuleViolation when the warehouse is closed through the date
     */
    public function assertWarehouseOpen(string $tenantId, string $warehouseId, DateTimeInterface|string $date, string $what = 'stock movement'): void
    {
        $day = Carbon::parse($date)->toDateString();
        $closing = $this->closedThrough($tenantId, $warehouseId, $day);

        if ($closing === null) {
            return;
        }

        $name = Warehouse::withoutGlobalScopes()->whereKey($warehouseId)->value('name') ?? $warehouseId;

        throw new StockRuleViolation("Inventory period {$closing->period} of warehouse [{$name}] is closed: no {$what} may be dated {$day}. Reopen the period to book it.");
    }

    /**
     * Valuation changes touch the stock of every warehouse: any closed period covering the date refuses them.
     *
     * @throws StockRuleViolation when a warehouse of the tenant is closed through the date
     */
    public function assertTenantOpen(string $tenantId, DateTimeInterface|string $date, string $what = 'valuation change'): void
    {
        $day = Carbon::parse($date)->toDateString();
        $closing = $this->closedThrough($tenantId, null, $day);

        if ($closing === null) {
            return;
        }

        throw new StockRuleViolation("Inventory period {$closing->period} is closed: no {$what} may be dated {$day}. Reopen the period to book it.");
    }

    private function closedThrough(string $tenantId, ?string $warehouseId, string $day): ?InventoryPeriodClosing
    {
        return InventoryPeriodClosing::withoutGlobalScopes()
            ->whereNull('deleted_at')
            ->where('tenant_id', $tenantId)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->where('status', InventoryPeriodClosing::CLOSED)
            ->whereDate('period_end', '>=', $day)
            ->orderByDesc('period_end')
            ->first(['id', 'period', 'period_end']);
    }
}
