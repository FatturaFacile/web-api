<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;

/**
 * Read side of the vendor rating for the other streams and modules: the current tier and score of suppliers (one indexed
 * query), the history of a supplier and the points of its trend line. Nothing here writes or recalculates.
 *
 * The tier is deliberately not copied onto the supplier of the procurement module: readers that need it (supplier lists,
 * purchase order screens, a purchasing hold of a BLOCKED supplier) call `current()` / `currentFor()` or listen to the
 * VendorRatingTierChanged event.
 */
final class VendorRatingReader
{
    public function current(string $tenantId, string $supplierId): ?VendorRatingSnapshot
    {
        return VendorRatingSnapshot::withoutGlobalScopes()->where('tenant_id', $tenantId)->where('supplier_id', $supplierId)->where('is_latest', true)->first();
    }

    /**
     * Tier and score of many suppliers at once; suppliers without a rating are absent.
     *
     * @param  list<string>  $supplierIds
     * @return array<string, array{tier: ?string, score: ?string, computed_at: ?string}>
     */
    public function currentFor(string $tenantId, array $supplierIds): array
    {
        $map = [];

        foreach (VendorRatingSnapshot::withoutGlobalScopes()->where('tenant_id', $tenantId)->where('is_latest', true)->whereIn('supplier_id', $supplierIds)->get() as $snapshot) {
            $map[(string) $snapshot->supplier_id] = ['tier' => $snapshot->tier, 'score' => $snapshot->total_score, 'computed_at' => $snapshot->computed_at->toIso8601String()];
        }

        return $map;
    }

    /**
     * @param  array{trigger?: ?string, from?: ?string, to?: ?string, per_page?: int}  $filters
     * @return LengthAwarePaginator<int, VendorRatingSnapshot>
     */
    public function history(string $tenantId, string $supplierId, array $filters = []): LengthAwarePaginator
    {
        return VendorRatingSnapshot::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->when(($filters['trigger'] ?? null) !== null, static fn ($query) => $query->where('trigger', $filters['trigger']))
            ->when(($filters['from'] ?? null) !== null, static fn ($query) => $query->whereDate('period_to', '>=', $filters['from']))
            ->when(($filters['to'] ?? null) !== null, static fn ($query) => $query->whereDate('period_to', '<=', $filters['to']))
            ->orderByDesc('computed_at')
            ->orderByDesc('id')
            ->paginate(max(1, min(100, (int) ($filters['per_page'] ?? 25))));
    }

    /**
     * The points of the trend line, oldest first: the last snapshots of the supplier, one point per snapshot.
     *
     * @return Collection<int, array{snapshot_id: string, period_to: string, computed_at: string, trigger: string, total_score: ?string, tier: ?string}>
     */
    public function trend(string $tenantId, string $supplierId, int $points = 24): Collection
    {
        return VendorRatingSnapshot::withoutGlobalScopes()
            ->where('tenant_id', $tenantId)
            ->where('supplier_id', $supplierId)
            ->orderByDesc('computed_at')
            ->orderByDesc('id')
            ->limit(max(1, min(120, $points)))
            ->get()
            ->reverse()
            ->values()
            ->map(static fn (VendorRatingSnapshot $snapshot): array => [
                'snapshot_id' => (string) $snapshot->id,
                'period_to' => $snapshot->period_to->toDateString(),
                'computed_at' => $snapshot->computed_at->toIso8601String(),
                'trigger' => $snapshot->trigger,
                'total_score' => $snapshot->total_score,
                'tier' => $snapshot->tier,
            ]);
    }
}
