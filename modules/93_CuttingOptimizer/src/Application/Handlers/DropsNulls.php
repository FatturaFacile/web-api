<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Handlers;

/**
 * An optional numeric field sent as null keeps the column default instead of violating a NOT NULL column.
 */
trait DropsNulls
{
    /**
     * @param  array<string, mixed>  $data
     * @param  list<string>  $nullable  keys that may really be stored as null
     * @return array<string, mixed>
     */
    private function dropNulls(array $data, array $nullable): array
    {
        return array_filter($data, static fn (mixed $value, string|int $key): bool => $value !== null || in_array($key, $nullable, true), ARRAY_FILTER_USE_BOTH);
    }
}
