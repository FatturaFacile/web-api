<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding;

use InvalidArgumentException;

/**
 * A seeded pseudo random source (xorshift32 over a CRC of the seed): the same seed gives the same sequence on every machine and PHP version, which
 * makes the demo data, and the totals the evaluators see, reproducible.
 */
final class DeterministicRandom
{
    private int $state;

    public function __construct(string $seed)
    {
        $this->state = (crc32($seed) & 0x7FFFFFFF) ?: 0x1234567;
    }

    public function next(): int
    {
        $x = $this->state;
        $x ^= ($x << 13) & 0xFFFFFFFF;
        $x ^= $x >> 17;
        $x ^= ($x << 5) & 0xFFFFFFFF;
        $this->state = $x & 0xFFFFFFFF;

        return $this->state;
    }

    public function int(int $min, int $max): int
    {
        if ($max < $min) {
            throw new InvalidArgumentException('max must not be lower than min');
        }

        return $min + ($this->next() % ($max - $min + 1));
    }

    /**
     * A decimal with two digits.
     */
    public function money(float $min, float $max): float
    {
        return round($min + ($this->int(0, 1_000_000) / 1_000_000) * ($max - $min), 2);
    }

    public function chance(int $percent): bool
    {
        return $this->int(1, 100) <= $percent;
    }

    /**
     * @template T
     *
     * @param  list<T>  $items
     * @return T
     */
    public function pick(array $items): mixed
    {
        if ($items === []) {
            throw new InvalidArgumentException('cannot pick from an empty list');
        }

        return $items[$this->int(0, count($items) - 1)];
    }

    /**
     * @template T
     *
     * @param  list<T>  $items
     * @return list<T>
     */
    public function shuffle(array $items): array
    {
        for ($i = count($items) - 1; $i > 0; $i--) {
            $j = $this->int(0, $i);
            [$items[$i], $items[$j]] = [$items[$j], $items[$i]];
        }

        return $items;
    }
}
