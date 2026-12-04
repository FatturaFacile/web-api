<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

/**
 * Plans the pallets of a set of parcels that go to the same destination: first fit decreasing (the heavy parcels first, so they
 * end up at the bottom), in layers. A layer holds the parcels that fit its footprint (a share of the pallet area, parcels
 * may be turned by 90 degrees), is as high as its highest parcel, and a pallet stops growing at its weight and height limits.
 * A parcel that must not be stacked on goes in the top layer of a pallet, which then takes no further layer. Pure: no database.
 *
 * A parcel without dimensions cannot be placed and is reported, like a parcel that exceeds the pallet on its own.
 *
 * @phpstan-type Parcel array{id: string, order_id: string, weight_kg: string, length_cm: string|null, width_cm: string|null, height_cm: string|null, is_stackable: bool}
 * @phpstan-type Spec array{length_cm: string, width_cm: string, tare_kg: string, max_weight_kg: string, max_height_cm: string, layer_fill_percent: string}
 */
final class PalletPlanner
{
    private const int SCALE = 4;

    /**
     * @param  list<Parcel>  $parcels
     * @param  Spec  $spec
     * @return array{pallets: list<array<string, mixed>>, unplaced: list<array<string, string>>}
     */
    public function plan(array $parcels, array $spec): array
    {
        $layerArea = bcdiv(bcmul(bcmul($spec['length_cm'], $spec['width_cm'], self::SCALE), $spec['layer_fill_percent'], self::SCALE), '100', self::SCALE);
        $footprint = [$spec['length_cm'], $spec['width_cm']];
        sort($footprint, SORT_NUMERIC);
        $unplaced = [];
        $items = [];

        foreach ($parcels as $parcel) {
            $reason = $this->rejection($parcel, $spec, $footprint, $layerArea);

            if ($reason !== null) {
                $unplaced[] = ['shipment_parcel_id' => $parcel['id'], 'sales_order_id' => $parcel['order_id'], 'reason' => $reason];

                continue;
            }

            $items[] = [...$parcel, 'area' => bcmul((string) $parcel['length_cm'], (string) $parcel['width_cm'], self::SCALE)];
        }

        usort($items, static fn (array $a, array $b): int => [(int) ! $a['is_stackable'], bccomp($b['weight_kg'], $a['weight_kg'], self::SCALE), bccomp($b['area'], $a['area'], self::SCALE), $a['id']] <=> [(int) ! $b['is_stackable'], 0, 0, $b['id']]);

        $pallets = [];

        foreach ($items as $item) {
            $placed = false;

            foreach ($pallets as $index => $pallet) {
                if ($this->place($pallets[$index], $item, $spec, $layerArea)) {
                    $placed = true;
                    break;
                }
            }

            if (! $placed) {
                $pallet = ['weight' => '0', 'capped' => false, 'layers' => []];
                $this->place($pallet, $item, $spec, $layerArea);
                $pallets[] = $pallet;
            }
        }

        return ['pallets' => array_map(fn (array $pallet): array => $this->present($pallet, $spec), $pallets), 'unplaced' => $unplaced];
    }

    /**
     * Why a parcel can never go on a pallet of this specification, null when it can.
     *
     * @param  Parcel  $parcel
     * @param  Spec  $spec
     * @param  list<string>  $footprint
     */
    private function rejection(array $parcel, array $spec, array $footprint, string $layerArea): ?string
    {
        if ($parcel['length_cm'] === null || $parcel['width_cm'] === null || $parcel['height_cm'] === null) {
            return 'dimensions';
        }

        $base = [$parcel['length_cm'], $parcel['width_cm']];
        sort($base, SORT_NUMERIC);

        if (bccomp($base[0], $footprint[0], 2) > 0 || bccomp($base[1], $footprint[1], 2) > 0 || bccomp(bcmul($base[0], $base[1], self::SCALE), $layerArea, self::SCALE) > 0) {
            return 'footprint';
        }

        if (bccomp($parcel['height_cm'], $spec['max_height_cm'], 2) > 0) {
            return 'height';
        }

        return bccomp(bcadd($parcel['weight_kg'], $spec['tare_kg'], 3), $spec['max_weight_kg'], 3) > 0 ? 'weight' : null;
    }

    /**
     * Puts the parcel in the top layer of the pallet when it fits there, else on a new layer; false when the pallet cannot take it.
     *
     * @param  array{weight: string, capped: bool, layers: list<array{area: string, height: string, parcels: list<array<string, mixed>>}>}  $pallet
     * @param  array<string, mixed>  $item
     * @param  Spec  $spec
     */
    private function place(array &$pallet, array $item, array $spec, string $layerArea): bool
    {
        if (bccomp(bcadd(bcadd($pallet['weight'], $item['weight_kg'], 3), $spec['tare_kg'], 3), $spec['max_weight_kg'], 3) > 0) {
            return false;
        }

        $top = array_key_last($pallet['layers']);

        if ($top !== null) {
            $layer = $pallet['layers'][$top];
            $height = bccomp($item['height_cm'], $layer['height'], 2) > 0 ? (string) $item['height_cm'] : $layer['height'];
            $total = bcadd(bcsub($this->height($pallet), $layer['height'], 2), $height, 2);

            if (bccomp(bcadd($layer['area'], $item['area'], self::SCALE), $layerArea, self::SCALE) <= 0 && bccomp($total, $spec['max_height_cm'], 2) <= 0) {
                $pallet['layers'][$top]['area'] = bcadd($layer['area'], $item['area'], self::SCALE);
                $pallet['layers'][$top]['height'] = $height;
                $pallet['layers'][$top]['parcels'][] = $item;
                $this->settle($pallet, $item);

                return true;
            }

            if ($pallet['capped']) {
                return false;
            }
        }

        if (bccomp(bcadd($this->height($pallet), $item['height_cm'], 2), $spec['max_height_cm'], 2) > 0) {
            return false;
        }

        $pallet['layers'][] = ['area' => (string) $item['area'], 'height' => bcadd($item['height_cm'], '0', 2), 'parcels' => [$item]];
        $this->settle($pallet, $item);

        return true;
    }

    /**
     * @param  array{weight: string, capped: bool, layers: list<array{area: string, height: string, parcels: list<array<string, mixed>>}>}  $pallet
     * @param  array<string, mixed>  $item
     */
    private function settle(array &$pallet, array $item): void
    {
        $pallet['weight'] = bcadd($pallet['weight'], $item['weight_kg'], 3);
        $pallet['capped'] = $pallet['capped'] || ! $item['is_stackable'];
    }

    /**
     * @param  array{layers: list<array{height: string}>}  $pallet
     */
    private function height(array $pallet): string
    {
        return array_reduce($pallet['layers'], static fn (string $sum, array $layer): string => bcadd($sum, $layer['height'], 2), '0.00');
    }

    /**
     * @param  array{weight: string, capped: bool, layers: list<array{area: string, height: string, parcels: list<array<string, mixed>>}>}  $pallet
     * @param  Spec  $spec
     * @return array<string, mixed>
     */
    private function present(array $pallet, array $spec): array
    {
        $parcels = [];
        $volume = '0';
        $orders = [];

        foreach ($pallet['layers'] as $layerIndex => $layer) {
            foreach ($layer['parcels'] as $position => $item) {
                $cubic = bcmul(bcmul((string) $item['length_cm'], (string) $item['width_cm'], self::SCALE), (string) $item['height_cm'], self::SCALE);
                $volume = bcadd($volume, $cubic, self::SCALE);
                $orders[$item['order_id']] = true;
                $parcels[] = [
                    'shipment_parcel_id' => $item['id'],
                    'sales_order_id' => $item['order_id'],
                    'layer_number' => $layerIndex + 1,
                    'position' => $position + 1,
                    'weight_kg' => bcadd($item['weight_kg'], '0', 3),
                    'volume_m3' => bcdiv($cubic, '1000000', 5),
                    'is_stackable' => $item['is_stackable'],
                ];
            }
        }

        $height = $this->height($pallet);
        $envelope = bcmul(bcmul($spec['length_cm'], $spec['width_cm'], self::SCALE), $height, self::SCALE);

        return [
            'parcels' => $parcels,
            'parcels_count' => count($parcels),
            'orders_count' => count($orders),
            'layers' => count($pallet['layers']),
            'parcels_weight_kg' => bcadd($pallet['weight'], '0', 3),
            'gross_weight_kg' => bcadd($pallet['weight'], $spec['tare_kg'], 3),
            'volume_m3' => bcdiv($volume, '1000000', 5),
            'stack_height_cm' => $height,
            'fill_percent' => bccomp($envelope, '0', self::SCALE) > 0 ? bcdiv(bcmul($volume, '100', self::SCALE), $envelope, 2) : '0.00',
            'is_capped' => $pallet['capped'],
        ];
    }
}
