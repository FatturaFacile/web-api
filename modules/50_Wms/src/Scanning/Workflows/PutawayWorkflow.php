<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\PutawayService;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Services\LoadUnitPutawayService;
use Modules\Wms\Enterprise\Services\LoadUnitService;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Services\ScanDecoder;
use Modules\Wms\Scanning\Services\ScanResolver;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanRuleViolation;

/**
 * Putaway: scan the load unit (SSCC / LPN) or the item with its lot, read the bins the system suggests (velocity, capacity,
 * consolidation, FEFO / FIFO rules), then scan the destination bin. A bin the suggestion does not allow is refused at once;
 * a supervisor can allow an override.
 */
final class PutawayWorkflow extends AbstractWorkflow
{
    public function __construct(
        ScanDecoder $decoder,
        ScanResolver $resolver,
        private readonly PutawayService $putaway,
        private readonly LoadUnitPutawayService $unitPutaway,
        private readonly LoadUnitService $loadUnits,
    ) {
        parent::__construct($decoder, $resolver);
    }

    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        return $this->verified(function () use ($payload, $scan, $resolution): ScanOutcome {
            if ((string) ($payload['step'] ?? 'source') === 'destination') {
                $source = $this->source($payload);
                $bin = $this->bin($scan->attribute('location') ?? $scan->normalized);
                $this->assertDestination($payload, $source, $bin);

                return new ScanOutcome(ScanFeedback::success('destination_ok', null, ['code' => (string) $bin->code]), ['bin' => ['id' => (string) $bin->id, 'code' => $bin->code]]);
            }

            return $this->verifySource($payload, $scan, $resolution);
        });
    }

    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome
    {
        $source = $this->source($payload);
        $destination = $this->bin((string) ($payload['destination_bin_code'] ?? ''));
        $this->assertDestination($payload, $source, $destination);

        DB::transaction(function () use ($source, $destination, $userId): void {
            if ($source['unit'] !== null) {
                $this->loadUnits->move($source['unit'], $destination, $userId);

                return;
            }

            $this->putaway->putAway($source['bin'], $source['item'], $source['quantity'], $source['lot_id'], $destination, $userId);
        });

        return new ScanOutcome(ScanFeedback::success('putaway_done', null, ['code' => (string) $destination->code]), ['destination_bin_id' => (string) $destination->id]);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    private function verifySource(array $payload, DecodedScan $scan, array $resolution): ScanOutcome
    {
        if ($resolution['load_unit'] !== null) {
            $payload['load_unit_id'] = $resolution['load_unit']['id'];
        } else {
            $warnings = $this->assertItemUsable($resolution);
            $payload['stock_item_id'] = $resolution['item']['id'];
            $payload['lot_id'] ??= $resolution['lot']['id'] ?? null;
            $payload['quantity'] = $this->quantity($payload, $scan);

            if ($warnings !== [] && $warnings[0] === 'lot_quarantined') {
                throw ScanRuleViolation::because('lot_quarantined', [], ['expiry' => $resolution['expiry']]);
            }
        }

        $source = $this->source($payload);
        $suggestions = $this->suggestions($source);

        if ($suggestions === []) {
            throw ScanRuleViolation::because('no_putaway_location');
        }

        return new ScanOutcome(ScanFeedback::success('source_ok', 'destination', ['code' => (string) $suggestions[0]['code']]), [
            'source' => $source['summary'],
            'suggestions' => $suggestions,
            'expiry' => $resolution['expiry'],
        ]);
    }

    /**
     * The goods to put away: a load unit, or an item (with lot) lying in a bin.
     *
     * @param  array<string, mixed>  $payload
     * @return array{unit: ?WmsLoadUnit, item: ?StockItem, bin: ?WarehouseBin, lot_id: ?string, quantity: string, warehouse: Warehouse, summary: array<string, mixed>}
     *
     * @throws ScanRuleViolation
     */
    private function source(array $payload): array
    {
        if (! empty($payload['load_unit_id'])) {
            $unit = WmsLoadUnit::query()->find((string) $payload['load_unit_id']);

            if ($unit === null || $unit->bin_id === null) {
                throw ScanRuleViolation::because('unknown_load_unit');
            }

            return [
                'unit' => $unit, 'item' => null, 'bin' => null, 'lot_id' => null, 'quantity' => '0',
                'warehouse' => Warehouse::query()->findOrFail($unit->warehouse_id),
                'summary' => ['type' => 'load_unit', 'id' => (string) $unit->id, 'lpn' => $unit->lpn, 'sscc' => $unit->sscc, 'bin_id' => (string) $unit->bin_id],
            ];
        }

        $item = StockItem::query()->find((string) ($payload['stock_item_id'] ?? ''));
        $bin = isset($payload['source_bin_code']) ? $this->bin((string) $payload['source_bin_code']) : null;

        if ($item === null || $bin === null) {
            throw ScanRuleViolation::because('source_incomplete');
        }

        $quantity = Quantity::of((string) ($payload['quantity'] ?? '1'));
        $lotId = isset($payload['lot_id']) ? (string) $payload['lot_id'] : null;
        $onHand = (string) StockQuant::query()->where('warehouse_bin_id', $bin->id)->where('stock_item_id', $item->id)->when($lotId !== null, static fn ($query) => $query->where('lot_id', $lotId))->sum('quantity_on_hand');

        if (Quantity::compare($onHand, $quantity) < 0) {
            throw ScanRuleViolation::because('not_enough_stock', ['available' => Quantity::of($onHand), 'quantity' => $quantity]);
        }

        return [
            'unit' => null, 'item' => $item, 'bin' => $bin, 'lot_id' => $lotId, 'quantity' => $quantity,
            'warehouse' => Warehouse::query()->findOrFail($bin->rack?->aisle?->zone?->warehouse_id),
            'summary' => ['type' => 'item', 'stock_item_id' => (string) $item->id, 'sku' => $item->sku, 'lot_id' => $lotId, 'quantity' => $quantity, 'bin_id' => (string) $bin->id],
        ];
    }

    /**
     * @param  array{unit: ?WmsLoadUnit, item: ?StockItem, bin: ?WarehouseBin, lot_id: ?string, quantity: string, warehouse: Warehouse, summary: array<string, mixed>}  $source
     * @return list<array<string, mixed>>
     */
    private function suggestions(array $source): array
    {
        if ($source['unit'] !== null) {
            return $this->unitPutaway->suggest($source['unit'], 5);
        }

        return $this->putaway->suggest($source['warehouse'], $source['item'], $source['quantity'], 5, ['lot_id' => $source['lot_id']]);
    }

    /**
     * The destination must be one of the suggested bins, unless a supervisor allowed the override.
     *
     * @param  array<string, mixed>  $payload
     * @param  array{unit: ?WmsLoadUnit, item: ?StockItem, bin: ?WarehouseBin, lot_id: ?string, quantity: string, warehouse: Warehouse, summary: array<string, mixed>}  $source
     *
     * @throws ScanRuleViolation
     */
    private function assertDestination(array $payload, array $source, WarehouseBin $destination): void
    {
        if ((string) $destination->id === (string) ($source['unit']->bin_id ?? $source['bin']->id ?? null)) {
            throw ScanRuleViolation::because('same_bin');
        }

        if (! empty($payload['allow_override'])) {
            return;
        }

        $allowed = array_column($this->suggestions($source), 'bin_id');

        if (! in_array((string) $destination->id, array_map('strval', $allowed), true)) {
            throw ScanRuleViolation::because('wrong_bin', ['code' => (string) $destination->code], ['allowed_bin_ids' => $allowed], 'destination');
        }
    }
}
