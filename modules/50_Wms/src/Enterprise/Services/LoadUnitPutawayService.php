<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use App\Exceptions\BusinessRuleException;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\PutawayService;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Models\WmsLoadUnitItem;

/**
 * Directed putaway of a whole load unit. The inventory putaway engine proposes bins for the main product of the unit; this
 * service keeps those that can physically take the unit (weight, footprint, handling units, hazmat, lock) and scores them
 * on velocity class, remaining capacity, consolidation with the same SKU and distance from the receiving dock. Each
 * suggestion carries the breakdown of its score so an operator sees why it is on top.
 */
final class LoadUnitPutawayService
{
    /** Weight of each criterion in the 0..100 score. */
    public const array WEIGHTS = ['velocity' => 30, 'capacity' => 25, 'consolidation' => 25, 'distance' => 20];

    public function __construct(
        private readonly PutawayService $putaway,
        private readonly LoadUnitPlacementGuard $placement,
        private readonly LoadUnitMetrics $metrics,
    ) {}

    /**
     * @return list<array{bin_id: string, code: string, full_path_code: ?string, zone_code: ?string, score: float, breakdown: array<string, float>, distance_to_dock: ?float, reasons: list<string>}>
     */
    public function suggest(WmsLoadUnit $unit, int $limit = 5): array
    {
        $lines = WmsLoadUnitItem::query()->whereIn('load_unit_id', $this->metrics->family($unit))->get();

        if ($lines->isEmpty()) {
            throw new BusinessRuleException(__('wms_enterprise.errors.putaway_needs_content'));
        }

        /** @var WmsLoadUnitItem $main */
        $main = $lines->sortByDesc(static fn (WmsLoadUnitItem $line): float => (float) $line->quantity)->first();
        $item = StockItem::query()->findOrFail($main->stock_item_id);
        $warehouse = Warehouse::query()->findOrFail($unit->warehouse_id);
        $quantity = (string) $lines->where('stock_item_id', $main->stock_item_id)->sum('quantity');

        $candidates = $this->putaway->suggest($warehouse, $item, $quantity, 50, ['lot_id' => $main->lot_id !== null ? (string) $main->lot_id : null]);
        $bins = WarehouseBin::query()->with('rack.aisle.zone')->whereIn('id', array_column($candidates, 'bin_id'))->get()->keyBy('id');
        $maxDistance = max(1.0, (float) max([0.0, ...array_map(static fn (array $row): float => (float) ($row['distance_to_dock'] ?? 0), $candidates)]));
        $scored = [];

        foreach ($candidates as $candidate) {
            $bin = $bins->get($candidate['bin_id']);

            if ($bin === null || (string) $bin->id === (string) $unit->bin_id || $this->placement->rejection($unit, $bin) !== null) {
                continue;
            }

            $breakdown = [
                'velocity' => $this->velocity((string) $item->abc_class, (string) $bin->abc_velocity_class) * self::WEIGHTS['velocity'],
                'capacity' => $this->capacityFit($candidate) * self::WEIGHTS['capacity'],
                'consolidation' => (StockQuant::query()->where('warehouse_bin_id', $bin->id)->where('stock_item_id', $item->id)->where('quantity_on_hand', '>', 0)->exists() ? 1.0 : 0.0) * self::WEIGHTS['consolidation'],
                'distance' => (1 - min(1.0, (float) ($candidate['distance_to_dock'] ?? $maxDistance) / $maxDistance)) * self::WEIGHTS['distance'],
            ];
            $breakdown = array_map(static fn (float $value): float => round($value, 1), $breakdown);

            $scored[] = [
                'bin_id' => (string) $bin->id,
                'code' => (string) $bin->code,
                'full_path_code' => $bin->full_path_code,
                'zone_code' => $bin->rack?->aisle?->zone?->code,
                'score' => round(array_sum($breakdown), 1),
                'breakdown' => $breakdown,
                'distance_to_dock' => $candidate['distance_to_dock'] ?? null,
                'reasons' => $candidate['reasons'],
            ];
        }

        usort($scored, static fn (array $a, array $b): int => $b['score'] <=> $a['score']);

        return array_slice($scored, 0, max(1, $limit));
    }

    /**
     * 1 for the same velocity class, 0.5 for the neighbour class, 0.2 when the bin has no class, else 0.
     */
    private function velocity(string $itemClass, string $binClass): float
    {
        if ($itemClass === '' || $binClass === '') {
            return 0.2;
        }

        $distance = abs(ord(strtoupper($itemClass)) - ord(strtoupper($binClass)));

        return match (true) {
            $distance === 0 => 1.0,
            $distance === 1 => 0.5,
            default => 0.0,
        };
    }

    /**
     * Share of capacity left after the putaway: the tighter of weight and volume.
     *
     * @param  array<string, mixed>  $candidate
     */
    private function capacityFit(array $candidate): float
    {
        $used = array_filter([$candidate['weight_utilization_pct'] ?? null, $candidate['volume_utilization_pct'] ?? null], static fn ($value): bool => $value !== null);

        return $used === [] ? 0.5 : max(0.0, 1 - (float) max($used) / 100);
    }
}
