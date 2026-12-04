<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Modules\Inventory\DTOs\ShelfLifeAssessment;
use Modules\Inventory\DTOs\ShelfLifeRequirement;
use Modules\Inventory\Enums\PickingStrategy;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Support\Decimal;

/**
 * Chooses the lots (and bins) that serve a quantity, in FEFO or FIFO order, for a customer. Stock that cannot be
 * shipped is filtered out and counted by reason (locked bin, quarantine / scrap area, blocked or expired lot, below the
 * customer's minimum residual shelf life), so a shortfall can say whether stock exists but fails the agreement.
 *
 * Order, FEFO: expiry date, best-before date (both NULLS LAST), receipt date, lot id. FIFO: receipt date, production
 * date (NULLS LAST), lot id. LIFO reverses the receipt order. Stock without a lot goes last under FEFO.
 */
final class FefoFifoAllocationEngine
{
    public const array EXCLUSION_REASONS = ['bin_locked', 'restricted_zone', 'lot_blocked', 'expired', 'below_min_shelf_life'];

    public function __construct(
        private readonly ShelfLifeCalculatorService $calculator,
        private readonly ShelfLifeRuleResolver $rules,
        private readonly StockAllocationPlanner $planner,
    ) {}

    /**
     * @return array{
     *     strategy: string,
     *     requirement: array<string, mixed>,
     *     reference_date: string,
     *     requested: string,
     *     allocated: string,
     *     short: string,
     *     lines: list<array<string, mixed>>,
     *     shortfall: ?array<string, mixed>
     * }
     */
    public function plan(
        StockItem $item,
        Warehouse $warehouse,
        string $quantity,
        ?string $customerId = null,
        ?string $salesChannel = null,
        ?CarbonImmutable $referenceDate = null,
    ): array {
        $requirement = $this->rules->resolve($item, $customerId, $salesChannel);
        $reference = $referenceDate ?? CarbonImmutable::today();
        $strategy = $this->planner->strategyFor($item, $warehouse);
        $classified = $this->classify($item, $warehouse, $requirement, $reference, $strategy);

        $quants = collect($classified['eligible'])->map(static fn (array $row): StockQuant => $row['quant'])->values();
        ['shares' => $shares, 'short' => $short] = $this->planner->take($quants, Decimal::of($quantity));

        $byQuant = [];
        foreach ($classified['eligible'] as $row) {
            $byQuant[(string) $row['quant']->id] = $row;
        }

        $lines = [];
        foreach ($shares as $share) {
            $row = $byQuant[(string) $share['quant']->id];
            $lines[] = $this->line($row, $share['quantity']);
        }

        $allocated = Decimal::sub(Decimal::of($quantity), $short);
        $shortfall = null;

        if (Decimal::isPositive($short)) {
            $excluded = $classified['excluded'];
            $shortfall = [
                'requested' => bcadd($quantity, '0', 4),
                'short' => bcadd($short, '0', 4),
                'physical_available' => bcadd($classified['physical'], '0', 4),
                'compliant_available' => bcadd($classified['compliant'], '0', 4),
                'excluded' => array_map(static fn (string $qty): string => bcadd($qty, '0', 4), $excluded),
                'blocked_by_shelf_life' => Decimal::isPositive($excluded['below_min_shelf_life']),
            ];
        }

        return [
            'strategy' => $strategy->value,
            'requirement' => $requirement->toArray(),
            'reference_date' => $reference->toDateString(),
            'requested' => bcadd($quantity, '0', 4),
            'allocated' => bcadd($allocated, '0', 4),
            'short' => bcadd($short, '0', 4),
            'lines' => $lines,
            'shortfall' => $shortfall,
        ];
    }

    /**
     * The eligible quants of an item in picking order, for validating a manual pick against the recommended sequence.
     *
     * @return list<array{quant: StockQuant, lot: ?StockLot, assessment: ?ShelfLifeAssessment, available: string}>
     */
    public function eligibleInOrder(StockItem $item, Warehouse $warehouse, ?string $customerId, ?string $salesChannel, CarbonImmutable $reference): array
    {
        $requirement = $this->rules->resolve($item, $customerId, $salesChannel);
        $strategy = $this->planner->strategyFor($item, $warehouse);

        return $this->classify($item, $warehouse, $requirement, $reference, $strategy)['eligible'];
    }

    /**
     * @return array{eligible: list<array{quant: StockQuant, lot: ?StockLot, assessment: ?ShelfLifeAssessment, available: string}>, excluded: array<string, string>, physical: string, compliant: string}
     */
    private function classify(StockItem $item, Warehouse $warehouse, ShelfLifeRequirement $requirement, CarbonImmutable $reference, PickingStrategy $strategy): array
    {
        /** @var Builder<StockQuant> $query */
        $query = StockQuant::query()
            ->select('stock_quants.*')
            ->addSelect(['z.zone_type as engine_zone_type', 'b.is_locked as engine_bin_locked', 'b.code as engine_bin_code'])
            ->join('warehouse_bins as b', 'b.id', '=', 'stock_quants.warehouse_bin_id')
            ->join('warehouse_racks as r', 'r.id', '=', 'b.warehouse_rack_id')
            ->join('warehouse_aisles as a', 'a.id', '=', 'r.warehouse_aisle_id')
            ->join('warehouse_zones as z', 'z.id', '=', 'a.warehouse_zone_id')
            ->where('z.warehouse_id', $warehouse->id)
            ->where('stock_quants.stock_item_id', $item->id)
            ->whereColumn('stock_quants.quantity_on_hand', '>', 'stock_quants.quantity_reserved')
            ->orderBy('stock_quants.id')
            ->with('lot');

        /** @var Collection<int, StockQuant> $quants */
        $quants = $query->get()->filter(static fn (StockQuant $quant): bool => Decimal::isPositive(StockAllocationPlanner::available($quant)));

        $excluded = array_fill_keys(self::EXCLUSION_REASONS, '0');
        $physical = '0';
        $compliant = '0';
        $eligible = [];

        foreach ($quants as $quant) {
            $available = StockAllocationPlanner::available($quant);
            $physical = Decimal::add($physical, $available);
            $lot = $quant->lot;
            $assessment = $lot === null ? null : $this->calculator->assessLot($lot, $item, $reference);

            $reason = $this->exclusionReason($quant, $lot, $assessment, $requirement);

            if ($reason !== null) {
                $excluded[$reason] = Decimal::add($excluded[$reason], $available);

                continue;
            }

            $compliant = Decimal::add($compliant, $available);
            $eligible[] = ['quant' => $quant, 'lot' => $lot, 'assessment' => $assessment, 'available' => $available];
        }

        usort($eligible, fn (array $a, array $b): int => $this->compare($a, $b, $strategy));

        return ['eligible' => $eligible, 'excluded' => $excluded, 'physical' => $physical, 'compliant' => $compliant];
    }

    private function exclusionReason(StockQuant $quant, ?StockLot $lot, ?ShelfLifeAssessment $assessment, ShelfLifeRequirement $requirement): ?string
    {
        if ((bool) $quant->getAttribute('engine_bin_locked')) {
            return 'bin_locked';
        }

        if (in_array((string) $quant->getAttribute('engine_zone_type'), StockAllocationPlanner::BLOCKED_ZONE_TYPES, true)) {
            return 'restricted_zone';
        }

        if ($lot === null || $assessment === null) {
            return null;
        }

        if ($lot->isRestricted()) {
            return $lot->effectiveComplianceStatus() === 'expired' ? 'expired' : 'lot_blocked';
        }

        if ($assessment->isExpired()) {
            return 'expired';
        }

        if (! $this->calculator->compliance($assessment, $requirement)['compliant']) {
            return 'below_min_shelf_life';
        }

        return null;
    }

    /**
     * @param  array{quant: StockQuant, lot: ?StockLot, assessment: ?ShelfLifeAssessment, available: string}  $a
     * @param  array{quant: StockQuant, lot: ?StockLot, assessment: ?ShelfLifeAssessment, available: string}  $b
     */
    private function compare(array $a, array $b, PickingStrategy $strategy): int
    {
        $received = fn (array $row): string => (string) ($row['lot']?->received_at?->toDateString() ?? $row['lot']?->created_at?->toDateString() ?? $row['quant']->created_at?->toDateString() ?? '');
        $nullsLast = static fn (?string $value): string => $value ?? '9999-12-31';

        $keyA = [];
        $keyB = [];

        if ($strategy === PickingStrategy::Fefo) {
            $keyA = [$nullsLast($a['lot']?->expiration_date?->toDateString()), $nullsLast($a['lot']?->best_before_date?->toDateString()), $received($a)];
            $keyB = [$nullsLast($b['lot']?->expiration_date?->toDateString()), $nullsLast($b['lot']?->best_before_date?->toDateString()), $received($b)];
        } elseif ($strategy === PickingStrategy::Fifo) {
            $keyA = [$received($a), $nullsLast($a['lot']?->production_date?->toDateString())];
            $keyB = [$received($b), $nullsLast($b['lot']?->production_date?->toDateString())];
        } else {
            $keyA = [$received($b), $nullsLast($b['lot']?->production_date?->toDateString())];
            $keyB = [$received($a), $nullsLast($a['lot']?->production_date?->toDateString())];
        }

        $keyA[] = (string) ($a['lot']->id ?? '');
        $keyA[] = (string) $a['quant']->id;
        $keyB[] = (string) ($b['lot']->id ?? '');
        $keyB[] = (string) $b['quant']->id;

        return $keyA <=> $keyB;
    }

    /**
     * @param  array{quant: StockQuant, lot: ?StockLot, assessment: ?ShelfLifeAssessment, available: string}  $row
     * @return array<string, mixed>
     */
    private function line(array $row, string $quantity): array
    {
        $quant = $row['quant'];
        $lot = $row['lot'];

        return [
            'quant_id' => (string) $quant->id,
            'warehouse_bin_id' => (string) $quant->warehouse_bin_id,
            'bin_code' => $quant->getAttribute('engine_bin_code'),
            'lot_id' => $lot?->id,
            'lot_number' => $lot?->lot_number,
            'quantity' => bcadd($quantity, '0', 4),
            'expiration_date' => $lot?->expiration_date?->toDateString(),
            'best_before_date' => $lot?->best_before_date?->toDateString(),
            ...($row['assessment']?->toArray() ?? ['governing_date' => null, 'remaining_days' => null, 'total_days' => null, 'residual_percent' => null, 'traffic_light' => null]),
        ];
    }
}
