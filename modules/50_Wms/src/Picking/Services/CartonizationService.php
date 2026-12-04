<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use App\Exceptions\BusinessRuleException;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Support\Quantity;
use Modules\Wms\Models\WmsItemLogisticsProfile;
use Modules\Wms\Picking\Support\CartonPacker;

/**
 * Proposes the parcels of a pack task: the units still to pack are spread over the carton types of the company (best fit
 * decreasing, see CartonPacker) from the dimensions and weights of the items. The dimensions come from the logistic profile of the
 * item; an item that has none but a catalogue volume is taken as a cube of that volume, and one with neither is reported
 * in `missing_dimensions` (its weight is still respected).
 */
final class CartonizationService
{
    public function __construct(private readonly PackagingCatalog $catalog) {}

    /**
     * @param  list<array{sales_order_line_id: string, stock_item_id: string, sku: string, remaining: string, unit_weight_kg: string}>  $lines
     * @param  list<string>|null  $cartonCodes  Restricts the proposal to these carton types.
     * @return array{parcels: list<array<string, mixed>>, unpackable: list<array<string, string>>, missing_dimensions: list<string>, summary: array<string, string|int>}
     */
    public function propose(string $tenantId, array $lines, ?array $cartonCodes = null): array
    {
        $open = array_values(array_filter($lines, static fn (array $line): bool => Quantity::isPositive($line['remaining'])));

        if ($open === []) {
            throw new BusinessRuleException(__('wms_picking.errors.cartonization_nothing_to_pack'));
        }

        $units = array_sum(array_map(static fn (array $line): int => (int) ceil((float) $line['remaining']), $open));

        if ($units > (int) config('wms_logistics.cartonization.max_units')) {
            throw new BusinessRuleException(__('wms_picking.errors.cartonization_too_large', ['max' => (string) config('wms_logistics.cartonization.max_units')]));
        }

        $cartons = array_values(array_map(
            static fn (array $type): array => [
                'code' => $type['code'], 'name' => $type['name'], 'length_cm' => $type['length_cm'], 'width_cm' => $type['width_cm'], 'height_cm' => $type['height_cm'],
                'tare_kg' => number_format($type['tare_kg'], 3, '.', ''), 'max_weight_kg' => $type['max_weight_kg'], 'unit_cost' => $type['unit_cost'],
            ],
            array_filter(
                $this->catalog->all($tenantId, true),
                static fn (array $type): bool => ($cartonCodes === null || in_array($type['code'], $cartonCodes, true)) && (float) $type['length_cm'] > 0 && (float) $type['width_cm'] > 0 && (float) $type['height_cm'] > 0,
            ),
        ));

        if ($cartons === []) {
            throw new BusinessRuleException(__('wms_picking.errors.cartonization_no_cartons'));
        }

        $dimensions = $this->dimensions($tenantId, array_column($open, 'stock_item_id'));
        $items = array_map(static fn (array $line): array => [
            'key' => $line['sales_order_line_id'],
            'sku' => $line['sku'],
            'quantity' => Quantity::of($line['remaining']),
            'unit_weight_kg' => Quantity::of($line['unit_weight_kg'], 3),
            'length_cm' => $dimensions[$line['stock_item_id']][0] ?? null,
            'width_cm' => $dimensions[$line['stock_item_id']][1] ?? null,
            'height_cm' => $dimensions[$line['stock_item_id']][2] ?? null,
        ], $open);

        return (new CartonPacker((string) config('wms_logistics.cartonization.fill_factor_percent')))->pack($items, $cartons);
    }

    /**
     * Length, width and height of the items: the logistic profile, else a cube of the catalogue volume.
     *
     * @param  list<string>  $stockItemIds
     * @return array<string, array{0: string, 1: string, 2: string}>
     */
    private function dimensions(string $tenantId, array $stockItemIds): array
    {
        $dimensions = [];

        foreach (WmsItemLogisticsProfile::query()->where('tenant_id', $tenantId)->whereIn('stock_item_id', $stockItemIds)->get() as $profile) {
            if ($profile->length_cm !== null && $profile->width_cm !== null && $profile->height_cm !== null) {
                $dimensions[(string) $profile->stock_item_id] = [(string) $profile->length_cm, (string) $profile->width_cm, (string) $profile->height_cm];
            }
        }

        foreach (StockItem::query()->where('tenant_id', $tenantId)->whereIn('id', array_diff($stockItemIds, array_keys($dimensions)))->whereNotNull('volume_m3')->where('volume_m3', '>', 0)->get(['id', 'volume_m3']) as $item) {
            $edge = number_format(((float) $item->volume_m3 * 1_000_000) ** (1 / 3), 2, '.', '');
            $dimensions[(string) $item->id] = [$edge, $edge, $edge];
        }

        return $dimensions;
    }
}
