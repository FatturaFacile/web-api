<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Snapshot;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Throwable;

/**
 * Discovers the foreign keys that point at a table (through the schema builder, portable across SQLite and PostgreSQL) so the bulk engine can
 * tell whether a record is still referenced by business data (a rollback must not delete it) and repoint references when records are merged.
 */
final class ReferenceInspector
{
    /**
     * @var array<string, list<array{table: string, column: string}>>|null table => referencing columns
     */
    private static ?array $map = null;

    public static function flush(): void
    {
        self::$map = null;
    }

    /**
     * @return list<array{table: string, column: string}>
     */
    public function referencesTo(string $table): array
    {
        return $this->map()[$table] ?? [];
    }

    /**
     * The ids (among the given ones) that rows of other tables still reference.
     *
     * @param  list<string>  $ids
     * @return list<string>
     */
    public function referencedIds(string $table, array $ids): array
    {
        $blocked = [];

        foreach ($this->referencesTo($table) as $reference) {
            foreach (array_chunk($ids, 500) as $chunk) {
                $query = DB::table($reference['table'])->whereIn($reference['column'], $chunk);

                if ($reference['table'] === $table) {
                    // Rows removed together with the batch do not block each other (parent / child inside the same import)
                    $query->whereNotIn('id', $ids);
                }

                $blocked = array_merge($blocked, $query->pluck($reference['column'])->map(static fn (mixed $id): string => (string) $id)->all());
            }
        }

        return array_values(array_unique($blocked));
    }

    /**
     * Points every reference to one of $fromIds at $toId.
     *
     * @param  list<string>  $fromIds
     * @return array<string, int> "table.column" => updated rows
     */
    public function repoint(string $table, array $fromIds, string $toId): array
    {
        $updated = [];

        foreach ($this->referencesTo($table) as $reference) {
            $count = 0;

            foreach (array_chunk($fromIds, 500) as $chunk) {
                $count += DB::table($reference['table'])->whereIn($reference['column'], $chunk)->update([$reference['column'] => $toId]);
            }

            if ($count > 0) {
                $updated[$reference['table'].'.'.$reference['column']] = $count;
            }

            if ($reference['table'] === $table) {
                // A record can not reference itself after the merge
                DB::table($table)->where('id', $toId)->where($reference['column'], $toId)->update([$reference['column'] => null]);
            }
        }

        return $updated;
    }

    /**
     * @return array<string, list<array{table: string, column: string}>>
     */
    private function map(): array
    {
        if (self::$map !== null) {
            return self::$map;
        }

        $map = [];

        foreach (Schema::getTables() as $table) {
            $name = $table['name'];

            if ($name === '' || str_starts_with($name, 'sqlite_')) {
                continue;
            }

            try {
                $foreignKeys = Schema::getForeignKeys($name);
            } catch (Throwable) {
                continue;
            }

            foreach ($foreignKeys as $foreignKey) {
                if (count($foreignKey['columns']) !== 1 || ($foreignKey['foreign_columns'][0] ?? null) !== 'id') {
                    continue;
                }

                $map[(string) $foreignKey['foreign_table']][] = ['table' => $name, 'column' => (string) $foreignKey['columns'][0]];
            }
        }

        return self::$map = $map;
    }
}
