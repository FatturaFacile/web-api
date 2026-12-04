<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Support;

/**
 * Best-fit-decreasing cartonization. The units of the order are sorted from the biggest to the smallest and each goes into the
 * open carton that it fills tightest (volume and weight permitting, dimensions fitting in some orientation); a new carton is
 * opened with the smallest type that takes everything still to pack, or else the biggest type that takes the unit. A last
 * pass moves every carton down to the smallest type that still holds its content. Pure: no database, no framework.
 *
 * An item without dimensions has no volume (only its weight counts) and is reported, so nobody trusts a proposal built on a guess.
 *
 * @phpstan-type Item array{key: string, sku: string, quantity: string, unit_weight_kg: string, length_cm: string|null, width_cm: string|null, height_cm: string|null}
 * @phpstan-type Carton array{code: string, name: string, length_cm: string, width_cm: string, height_cm: string, tare_kg: string, max_weight_kg: string|null, unit_cost: string|null}
 */
final class CartonPacker
{
    private const int SCALE = 6;

    public function __construct(private readonly string $fillFactorPercent = '85') {}

    /**
     * @param  list<Item>  $items
     * @param  list<Carton>  $cartons
     * @return array{parcels: list<array<string, mixed>>, unpackable: list<array<string, string>>, missing_dimensions: list<string>, summary: array<string, string|int>}
     */
    public function pack(array $items, array $cartons): array
    {
        $types = $this->types($cartons);
        $units = $this->units($items);
        $missing = array_values(array_unique(array_map(static fn (array $item): string => $item['sku'], array_filter($items, fn (array $item): bool => $this->dimensions($item) === null))));
        usort($units, fn (array $a, array $b): int => [bccomp($b['volume'], $a['volume'], self::SCALE), bccomp($b['weight'], $a['weight'], self::SCALE), $a['sku']] <=> [0, 0, $b['sku']]);

        $open = [];
        $unpackable = [];
        $remainingVolume = array_reduce($units, static fn (string $sum, array $unit): string => bcadd($sum, $unit['volume'], self::SCALE), '0');
        $remainingWeight = array_reduce($units, static fn (string $sum, array $unit): string => bcadd($sum, $unit['weight'], self::SCALE), '0');

        foreach ($units as $unit) {
            $target = $this->bestOpenCarton($open, $types, $unit);

            if ($target === null) {
                $typeIndex = $this->newCartonType($types, $unit, $remainingVolume, $remainingWeight);

                if ($typeIndex === null) {
                    $unpackable[] = ['key' => $unit['key'], 'sku' => $unit['sku'], 'quantity' => $unit['factor'], 'reason' => $this->reason($types, $unit)];
                    $remainingVolume = bcsub($remainingVolume, $unit['volume'], self::SCALE);
                    $remainingWeight = bcsub($remainingWeight, $unit['weight'], self::SCALE);

                    continue;
                }

                $open[] = ['type' => $typeIndex, 'volume' => '0', 'weight' => '0', 'units' => []];
                $target = array_key_last($open);
            }

            $open[$target]['volume'] = bcadd($open[$target]['volume'], $unit['volume'], self::SCALE);
            $open[$target]['weight'] = bcadd($open[$target]['weight'], $unit['weight'], self::SCALE);
            $open[$target]['units'][] = $unit;
            $remainingVolume = bcsub($remainingVolume, $unit['volume'], self::SCALE);
            $remainingWeight = bcsub($remainingWeight, $unit['weight'], self::SCALE);
        }

        $parcels = [];

        foreach ($open as $carton) {
            $carton['type'] = $this->rightSize($types, $carton);
            $parcels[] = $this->present($types[$carton['type']], $carton);
        }

        return [
            'parcels' => $parcels,
            'unpackable' => $this->mergeUnpackable($unpackable),
            'missing_dimensions' => $missing,
            'summary' => [
                'parcel_count' => count($parcels),
                'gross_weight_kg' => number_format((float) array_reduce($parcels, static fn (string $sum, array $parcel): string => bcadd($sum, (string) $parcel['gross_weight_kg'], 3), '0'), 3, '.', ''),
                'unpackable_count' => count($unpackable),
            ],
        ];
    }

    /**
     * Cartons ordered from the smallest to the biggest usable volume, with the values the loop compares.
     *
     * @param  list<Carton>  $cartons
     * @return list<array{carton: Carton, dims: list<string>, inner: string, usable: string, payload: string|null}>
     */
    private function types(array $cartons): array
    {
        $types = [];

        foreach ($cartons as $carton) {
            $dims = [$carton['length_cm'], $carton['width_cm'], $carton['height_cm']];
            usort($dims, static fn (string $a, string $b): int => bccomp($a, $b, 2));
            $inner = bcmul(bcmul($dims[0], $dims[1], self::SCALE), $dims[2], self::SCALE);
            $types[] = [
                'carton' => $carton,
                'dims' => $dims,
                'inner' => $inner,
                'usable' => bcdiv(bcmul($inner, $this->fillFactorPercent, self::SCALE), '100', self::SCALE),
                'payload' => $carton['max_weight_kg'] === null ? null : bcsub($carton['max_weight_kg'], $carton['tare_kg'], self::SCALE),
            ];
        }

        usort($types, static fn (array $a, array $b): int => [bccomp($a['usable'], $b['usable'], self::SCALE), (float) ($a['carton']['unit_cost'] ?? 0)] <=> [0, (float) ($b['carton']['unit_cost'] ?? 0)]);

        return $types;
    }

    /**
     * One unit per piece (a fractional quantity leaves one partial unit), with its weight, volume and sorted dimensions.
     *
     * @param  list<Item>  $items
     * @return list<array{key: string, sku: string, factor: string, weight: string, volume: string, dims: list<string>|null}>
     */
    private function units(array $items): array
    {
        $units = [];

        foreach ($items as $item) {
            $dims = $this->dimensions($item);
            $unitVolume = $dims === null ? '0' : bcmul(bcmul($dims[0], $dims[1], self::SCALE), $dims[2], self::SCALE);
            $whole = (int) bcadd($item['quantity'], '0', 0);
            $fraction = bcsub($item['quantity'], (string) $whole, 4);
            $factors = array_fill(0, $whole, '1');

            if (bccomp($fraction, '0', 4) > 0) {
                $factors[] = $fraction;
            }

            foreach ($factors as $factor) {
                $units[] = [
                    'key' => $item['key'],
                    'sku' => $item['sku'],
                    'factor' => $factor,
                    'weight' => bcmul($item['unit_weight_kg'], $factor, self::SCALE),
                    'volume' => bcmul($unitVolume, $factor, self::SCALE),
                    'dims' => $dims,
                ];
            }
        }

        return $units;
    }

    /**
     * Sorted dimensions of the item, null when one is missing.
     *
     * @param  Item  $item
     * @return list<string>|null
     */
    private function dimensions(array $item): ?array
    {
        if ($item['length_cm'] === null || $item['width_cm'] === null || $item['height_cm'] === null) {
            return null;
        }

        $dims = [$item['length_cm'], $item['width_cm'], $item['height_cm']];
        usort($dims, static fn (string $a, string $b): int => bccomp($a, $b, 2));

        return $dims;
    }

    /**
     * @param  array{dims: list<string>, payload: string|null}  $type
     * @param  array{dims: list<string>|null, weight: string}  $unit
     */
    private function holds(array $type, array $unit): bool
    {
        if ($unit['dims'] !== null) {
            foreach ($unit['dims'] as $index => $dimension) {
                if (bccomp($dimension, $type['dims'][$index], 2) > 0) {
                    return false;
                }
            }
        }

        return $type['payload'] === null || bccomp($unit['weight'], $type['payload'], self::SCALE) <= 0;
    }

    /**
     * The open carton that the unit fills tightest, null when it fits none.
     *
     * @param  list<array{type: int, volume: string, weight: string, units: list<array<string, mixed>>}>  $open
     * @param  list<array<string, mixed>>  $types
     * @param  array<string, mixed>  $unit
     */
    private function bestOpenCarton(array $open, array $types, array $unit): ?int
    {
        $best = null;
        $bestLeft = null;

        foreach ($open as $index => $carton) {
            $type = $types[$carton['type']];
            $volume = bcadd($carton['volume'], $unit['volume'], self::SCALE);
            $weight = bcadd($carton['weight'], $unit['weight'], self::SCALE);

            if (! $this->holds($type, $unit) || bccomp($volume, $type['usable'], self::SCALE) > 0 || ($type['payload'] !== null && bccomp($weight, $type['payload'], self::SCALE) > 0)) {
                continue;
            }

            $left = bcsub($type['usable'], $volume, self::SCALE);

            if ($bestLeft === null || bccomp($left, $bestLeft, self::SCALE) < 0) {
                $best = $index;
                $bestLeft = $left;
            }
        }

        return $best;
    }

    /**
     * The type of a new carton: the smallest that takes everything still to pack, else the biggest one the unit fits.
     *
     * @param  list<array<string, mixed>>  $types
     * @param  array<string, mixed>  $unit
     */
    private function newCartonType(array $types, array $unit, string $remainingVolume, string $remainingWeight): ?int
    {
        $candidates = array_keys(array_filter($types, fn (array $type): bool => $this->holds($type, $unit) && bccomp($unit['volume'], $type['usable'], self::SCALE) <= 0));

        if ($candidates === []) {
            return null;
        }

        foreach ($candidates as $index) {
            $type = $types[$index];

            if (bccomp($remainingVolume, $type['usable'], self::SCALE) <= 0 && ($type['payload'] === null || bccomp($remainingWeight, $type['payload'], self::SCALE) <= 0)) {
                return $index;
            }
        }

        return $candidates[array_key_last($candidates)];
    }

    /**
     * The smallest type that still holds the whole content of the carton.
     *
     * @param  list<array<string, mixed>>  $types
     * @param  array{type: int, volume: string, weight: string, units: list<array<string, mixed>>}  $carton
     */
    private function rightSize(array $types, array $carton): int
    {
        foreach ($types as $index => $type) {
            if ($index >= $carton['type']) {
                break;
            }

            if (bccomp($carton['volume'], $type['usable'], self::SCALE) > 0 || ($type['payload'] !== null && bccomp($carton['weight'], $type['payload'], self::SCALE) > 0)) {
                continue;
            }

            if (array_filter($carton['units'], fn (array $unit): bool => ! $this->holds($type, $unit)) === []) {
                return $index;
            }
        }

        return $carton['type'];
    }

    /**
     * @param  array<string, mixed>  $type
     * @param  array{type: int, volume: string, weight: string, units: list<array<string, mixed>>}  $carton
     * @return array<string, mixed>
     */
    private function present(array $type, array $carton): array
    {
        $items = [];

        foreach ($carton['units'] as $unit) {
            $items[$unit['key']] ??= ['sales_order_line_id' => $unit['key'], 'sku' => $unit['sku'], 'quantity' => '0'];
            $items[$unit['key']]['quantity'] = bcadd($items[$unit['key']]['quantity'], $unit['factor'], 4);
        }

        $definition = $type['carton'];
        $content = bcadd($carton['weight'], '0', 3);

        return [
            'carton_code' => $definition['code'],
            'carton_name' => $definition['name'],
            'length_cm' => $definition['length_cm'],
            'width_cm' => $definition['width_cm'],
            'height_cm' => $definition['height_cm'],
            'tare_kg' => bcadd($definition['tare_kg'], '0', 3),
            'content_weight_kg' => $content,
            'gross_weight_kg' => bcadd($content, $definition['tare_kg'], 3),
            'content_volume_cm3' => bcadd($carton['volume'], '0', 2),
            'fill_percent' => bccomp($type['inner'], '0', self::SCALE) > 0 ? bcdiv(bcmul($carton['volume'], '100', self::SCALE), $type['inner'], 2) : '0.00',
            'items' => array_values($items),
        ];
    }

    /**
     * @param  list<array<string, mixed>>  $types
     * @param  array<string, mixed>  $unit
     */
    private function reason(array $types, array $unit): string
    {
        foreach ($types as $type) {
            if ($this->holds($type, $unit)) {
                return 'volume';
            }
        }

        $dimensionsFit = false;

        foreach ($types as $type) {
            $fits = true;

            foreach ($unit['dims'] ?? [] as $index => $dimension) {
                $fits = $fits && bccomp($dimension, $type['dims'][$index], 2) <= 0;
            }

            $dimensionsFit = $dimensionsFit || $fits;
        }

        return $dimensionsFit ? 'weight' : 'dimensions';
    }

    /**
     * @param  list<array<string, string>>  $unpackable
     * @return list<array<string, string>>
     */
    private function mergeUnpackable(array $unpackable): array
    {
        $merged = [];

        foreach ($unpackable as $row) {
            $merged[$row['key']] ??= ['sales_order_line_id' => $row['key'], 'sku' => $row['sku'], 'quantity' => '0', 'reason' => $row['reason']];
            $merged[$row['key']]['quantity'] = bcadd($merged[$row['key']]['quantity'], $row['quantity'], 4);
        }

        return array_values($merged);
    }
}
