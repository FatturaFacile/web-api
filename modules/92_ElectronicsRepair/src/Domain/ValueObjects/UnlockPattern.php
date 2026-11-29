<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\ValueObjects;

/**
 * The Android 3x3 unlock pattern as the ordered list of the visited dots (0 top left ... 8 bottom right). A pattern joins at least four
 * distinct dots, never visits a dot twice and never jumps over a dot that was not visited yet.
 */
final readonly class UnlockPattern
{
    /** Pairs of dots whose straight line passes through a third dot: the middle one must already be in the pattern. */
    private const array MIDPOINTS = [
        '0-2' => 1, '2-0' => 1, '3-5' => 4, '5-3' => 4, '6-8' => 7, '8-6' => 7,
        '0-6' => 3, '6-0' => 3, '1-7' => 4, '7-1' => 4, '2-8' => 5, '8-2' => 5,
        '0-8' => 4, '8-0' => 4, '2-6' => 4, '6-2' => 4,
    ];

    /**
     * @param  list<int>  $nodes
     */
    private function __construct(public array $nodes) {}

    /**
     * @param  array<mixed>  $nodes
     */
    public static function tryFrom(array $nodes): ?self
    {
        $list = array_values($nodes);

        if (count($list) < 4 || count($list) > 9) {
            return null;
        }

        $seen = [];

        foreach ($list as $index => $node) {
            if (! is_int($node) || $node < 0 || $node > 8 || in_array($node, $seen, true)) {
                return null;
            }

            if ($index > 0) {
                $middle = self::MIDPOINTS[$seen[$index - 1].'-'.$node] ?? null;

                if ($middle !== null && ! in_array($middle, $seen, true)) {
                    return null;
                }
            }

            $seen[] = $node;
        }

        return new self($list);
    }

    public function toJson(): string
    {
        return json_encode($this->nodes, JSON_THROW_ON_ERROR);
    }
}
