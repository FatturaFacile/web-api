<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Support;

/**
 * Optional request fields sent as null mean "not given" for columns that have a database default.
 */
final class Defaults
{
    /**
     * @param  array<string, mixed>  $data
     * @param  list<string>  $keys  columns that cannot be null
     * @return array<string, mixed>
     */
    public static function withoutNulls(array $data, array $keys): array
    {
        foreach ($keys as $key) {
            if (array_key_exists($key, $data) && $data[$key] === null) {
                unset($data[$key]);
            }
        }

        return $data;
    }
}
