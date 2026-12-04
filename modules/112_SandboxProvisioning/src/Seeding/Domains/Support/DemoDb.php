<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains\Support;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;

/**
 * Chunked, explicit-column inserts for the demo seeders. Rows of one call may carry different keys (the missing ones become null), array values are stored
 * as JSON, and created_at / updated_at are filled with the fixed instant of the context when the table has them and the row does not.
 */
final class DemoDb
{
    /** @var array<string, list<string>> */
    private static array $columns = [];

    /**
     * @param  list<array<string, mixed>>  $rows
     * @return int number of inserted rows
     */
    public static function insert(DemoSeedContext $context, string $table, array $rows): int
    {
        if ($rows === []) {
            return 0;
        }

        $columns = self::$columns[$table] ??= Schema::getColumnListing($table);
        $stamp = $context->now()->toDateTimeString();
        $stampColumns = array_values(array_intersect(['created_at', 'updated_at'], $columns));

        // Rows are grouped by their key set, so a column a row does not mention keeps its database default.
        $groups = [];
        foreach ($rows as $row) {
            foreach ($stampColumns as $stampColumn) {
                $row[$stampColumn] ??= $stamp;
            }
            foreach ($row as $key => $value) {
                if (is_array($value)) {
                    $row[$key] = json_encode($value, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES);
                } elseif (is_bool($value)) {
                    $row[$key] = $value ? 1 : 0;
                }
            }
            $keys = array_keys($row);
            sort($keys);
            $groups[implode(',', $keys)][] = $row;
        }

        foreach ($groups as $group) {
            $size = max(1, intdiv(6000, max(1, count($group[0]))));
            foreach (array_chunk($group, $size) as $chunk) {
                DB::table($table)->insert($chunk);
            }
        }

        return count($rows);
    }
}
