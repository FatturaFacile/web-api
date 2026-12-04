<?php

declare(strict_types=1);

namespace Modules\Wms\Contracts;

use Carbon\CarbonInterface;

/**
 * Read-only view of the inventory, goods receiving, supplier portal and transfer data that the WMS dashboard needs, so the
 * dashboard depends on this contract and not on those modules' tables. Every method is a pure read.
 */
interface WmsOperationsFeed
{
    /**
     * Stock that needs attention: items at or under their reorder point (available stock, quarantine excluded), lots that
     * expire within the horizon (or already expired) and still hold stock, and quarantined stock.
     *
     * @return array{totals: array{low_stock: int, critical: int, expiring_lots: int, expired_lots: int, quarantined: int}, low_stock: list<array<string, mixed>>, expiring_lots: list<array<string, mixed>>, quarantined: list<array<string, mixed>>}
     */
    public function stockAlerts(string $tenantId, ?string $warehouseId, CarbonInterface $now, int $expiryHorizonDays, int $limit): array;

    /**
     * What is coming in: submitted advance shipping notices, goods receipts that are not posted yet, and stock transfers in transit.
     *
     * @return array{totals: array{asns: int, asns_overdue: int, receipts: int, in_transit: int, units_in_transit: int}, asns: list<array<string, mixed>>, receipts: list<array<string, mixed>>, in_transit: list<array<string, mixed>>}
     */
    public function inboundQueue(string $tenantId, ?string $warehouseId, CarbonInterface $now, int $horizonDays, int $limit): array;
}
