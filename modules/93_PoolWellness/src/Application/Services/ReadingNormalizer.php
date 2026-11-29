<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use Modules\PoolWellness\Domain\Enums\ReadingParameter;

/**
 * Normalises the readings of a request: only known parameters, as floats, and the combined chlorine computed as total minus free chlorine (never
 * negative, never taken from the client).
 */
final class ReadingNormalizer
{
    /**
     * @param  array<string, mixed>  $input
     * @return array<string, float|null> every parameter of the vertical, null when not measured
     */
    public function normalise(array $input): array
    {
        $readings = [];

        foreach (ReadingParameter::cases() as $parameter) {
            $value = $input[$parameter->value] ?? null;
            $readings[$parameter->value] = is_numeric($value) ? (float) $value : null;
        }

        $total = $readings['total_chlorine_mg_l'];
        $free = $readings['free_chlorine_mg_l'];
        $readings['combined_chlorine_mg_l'] = $total !== null && $free !== null ? round(max(0.0, $total - $free), 2) : null;

        return $readings;
    }
}
