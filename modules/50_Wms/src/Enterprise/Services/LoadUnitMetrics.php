<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Modules\Inventory\Support\Quantity;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Models\WmsLoadUnitItem;

/**
 * Recursive roll-up of a load unit: the weight and the volume of its content and of the units nested in it.
 */
final class LoadUnitMetrics
{
    /**
     * Ids of the unit and of every unit nested below it, at any depth.
     *
     * @return list<string>
     */
    public function family(WmsLoadUnit $unit): array
    {
        $ids = [(string) $unit->id];
        $frontier = [(string) $unit->id];

        while ($frontier !== []) {
            $frontier = WmsLoadUnit::query()->whereIn('parent_load_unit_id', $frontier)->pluck('id')->map(static fn ($id): string => (string) $id)->all();
            $ids = [...$ids, ...$frontier];
        }

        return $ids;
    }

    /**
     * @return array{net_weight_kg: string, gross_weight_kg: string, volume_m3: string, item_lines: int, units: int, quantity: string}
     */
    public function rollup(WmsLoadUnit $unit): array
    {
        $family = $this->family($unit);
        $units = WmsLoadUnit::query()->whereIn('id', $family)->get();
        $lines = WmsLoadUnitItem::query()->with('item:id,weight_kg,net_weight_kg,volume_m3')->whereIn('load_unit_id', $family)->get();

        $net = '0';
        $itemVolume = '0';
        $quantity = '0';

        foreach ($lines as $line) {
            $item = $line->item;
            $unitWeight = (string) ($item->net_weight_kg ?? $item->weight_kg ?? 0);
            $net = Quantity::add($net, Quantity::mul((string) $line->quantity, $unitWeight, 3), 3);
            $itemVolume = Quantity::add($itemVolume, Quantity::mul((string) $line->quantity, (string) ($item->volume_m3 ?? 0), 5), 5);
            $quantity = Quantity::add($quantity, (string) $line->quantity);
        }

        $tare = '0';

        foreach ($units as $member) {
            $tare = Quantity::add($tare, (string) $member->tare_weight_kg, 3);
        }

        return [
            'net_weight_kg' => $net,
            'gross_weight_kg' => Quantity::add($net, $tare, 3),
            'volume_m3' => $this->envelopeVolume($unit) ?? $itemVolume,
            'item_lines' => $lines->count(),
            'units' => $units->count(),
            'quantity' => $quantity,
        ];
    }

    /**
     * Volume of the box a unit occupies (length x width x height), when its dimensions are known.
     */
    public function envelopeVolume(WmsLoadUnit $unit): ?string
    {
        if ($unit->length_cm === null || $unit->width_cm === null || $unit->height_cm === null) {
            return null;
        }

        $cubicCentimetres = Quantity::mul(Quantity::mul((string) $unit->length_cm, (string) $unit->width_cm, 4), (string) $unit->height_cm, 4);

        return Quantity::div($cubicCentimetres, '1000000', 5) ?? '0';
    }
}
